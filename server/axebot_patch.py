"""In-memory Super Axebot support shim for SpireAdvisor's infer.py.

Never modifies SpireAdvisor's Steam Workshop files on disk; survives SpireAdvisor updates
by patching module attributes and wrapping lookup helpers dynamically at server startup.
"""
from __future__ import annotations

import json
import os
import re
from pathlib import Path
from typing import Any

VOCAB_HASH_AXEBOT = -1744196757   # 0x9809AB6B (append-only Super Axebot on STS2 v0.114.0/v0.115.0)
CATALOG_HASH_AXEBOT = -478666927  # 0xE3781F51
AXEBOT_CHAR = "SUPERAXEBOT-AXEBOT_CHARACTER"


def _extra_vocab_dirs(addon_vocab: Path | None, orig_vocab: Path | None) -> list[Path]:
    dirs: list[Path] = []
    for base in (addon_vocab, orig_vocab):
        if base is None:
            continue
        dirs.append(base)
        dirs.append(base / "v01140_vanilla")
        dirs.append(base / "v01131")
    return dirs


def apply(infer_mod: Any, addon_vocab_dir: str | Path | None = None, orig_vocab_dir: str | Path | None = None) -> None:
    """Apply Super Axebot support cleanly on top of any SpireAdvisor v1.8+ / v1.9+ infer module."""
    if getattr(infer_mod, "_SUPERAXEBOT_PATCHED", False):
        return

    addon_v = Path(addon_vocab_dir) if addon_vocab_dir else (
        Path(os.environ["AXEBOT_ADDON_VOCAB_DIR"]) if os.environ.get("AXEBOT_ADDON_VOCAB_DIR") else None
    )
    orig_v = Path(orig_vocab_dir) if orig_vocab_dir else (
        Path(os.environ["AXEBOT_ORIG_VOCAB_DIR"]) if os.environ.get("AXEBOT_ORIG_VOCAB_DIR") else None
    )
    extra_dirs = _extra_vocab_dirs(addon_v, orig_v)

    # 1. Compatible vocab hashes + display labels
    if hasattr(infer_mod, "COMPATIBLE_VOCAB_HASHES"):
        infer_mod.COMPATIBLE_VOCAB_HASHES = frozenset(infer_mod.COMPATIBLE_VOCAB_HASHES) | {VOCAB_HASH_AXEBOT}
    if hasattr(infer_mod, "_KNOWN_VOCAB_VERSIONS") and isinstance(infer_mod._KNOWN_VOCAB_VERSIONS, dict):
        infer_mod._KNOWN_VOCAB_VERSIONS[VOCAB_HASH_AXEBOT] = "STS2 v0.114.0/v0.115.0 + Super Axebot"

    # 2. Known character registration + explicit filename pattern
    if hasattr(infer_mod, "_KNOWN_CHARACTERS"):
        infer_mod._KNOWN_CHARACTERS = frozenset(infer_mod._KNOWN_CHARACTERS) | {AXEBOT_CHAR}
    if hasattr(infer_mod, "_CHAR_DISPLAY_ORDER") and isinstance(infer_mod._CHAR_DISPLAY_ORDER, dict):
        infer_mod._CHAR_DISPLAY_ORDER.setdefault(AXEBOT_CHAR, len(infer_mod._CHAR_DISPLAY_ORDER))
    if hasattr(infer_mod, "_EXPLICIT_CHAR_PATTERNS"):
        ax_pat = (AXEBOT_CHAR, re.compile(r"(?<![a-z])(?:superaxebot|axebot)(?![a-z])|잘라봇|巨斧机器人|アックスボット"))
        infer_mod._EXPLICIT_CHAR_PATTERNS = (ax_pat, *tuple(infer_mod._EXPLICIT_CHAR_PATTERNS))

    # 3. Character name normalization wrapper
    orig_norm = getattr(infer_mod, "_normalize_character_name", None)
    if callable(orig_norm):
        def _wrapped_norm(val: Any) -> str | None:
            res = orig_norm(val)
            if res is not None:
                return res
            if isinstance(val, str):
                up = val.strip().upper()
                if up in ("SUPERAXEBOT", "AXEBOT", "AXEBOT_CHARACTER", AXEBOT_CHAR):
                    return AXEBOT_CHAR
            return None
        infer_mod._normalize_character_name = _wrapped_norm

    # 4. Candidate vocab dirs wrapper (ensures BOTH Axebot merged vocab & vanilla vocab are discoverable)
    orig_cand_vocab = getattr(infer_mod, "candidate_vocab_dirs", None)
    if callable(orig_cand_vocab):
        def _wrapped_cand_vocab(ckpt_path: Path, extra: Any, vocab_dir: Path | None = None) -> list[Path]:
            base_dirs = list(orig_cand_vocab(ckpt_path, extra, vocab_dir))
            seen = {str(d) for d in base_dirs}
            for d in extra_dirs:
                sd = str(d)
                if sd not in seen:
                    seen.add(sd)
                    base_dirs.append(d)
            if hasattr(infer_mod, "_unique_dirs"):
                return infer_mod._unique_dirs(base_dirs)
            return base_dirs
        infer_mod.candidate_vocab_dirs = _wrapped_cand_vocab

    # 5. Removal ratings wrapper (includes v01140_vanilla + addon vocab + original SpireAdvisor vocab)
    orig_rem = getattr(infer_mod, "resolve_removal_ratings", None)
    if callable(orig_rem):
        def _wrapped_rem(ckpt_path: Path, vocab: Any, extra_ratings: str, vocab_dir: Path | None = None) -> Path:
            try:
                return orig_rem(ckpt_path, vocab, extra_ratings, vocab_dir)
            except FileNotFoundError:
                rem_ver = getattr(infer_mod, "REMOVAL_TABLE_VERSION", None)
                for d in extra_dirs:
                    p = d / "removal-ratings.json"
                    if not p.is_file():
                        continue
                    try:
                        table = json.loads(p.read_text(encoding="utf-8"))
                        vh = int(table.get("vocab_hash", 0))
                        ver = table.get("version")
                        if vh == vocab.hash and (rem_ver is None or ver == rem_ver):
                            return p.resolve()
                    except Exception:
                        continue
                raise
        infer_mod.resolve_removal_ratings = _wrapped_rem

    # 6. Frame character extraction fallback when a vanilla model is loaded while user plays Super Axebot
    engine_cls = getattr(infer_mod, "AdvisorEngine", None)
    orig_extract = getattr(engine_cls, "_extract_frame_character", None) if engine_cls is not None else None
    if engine_cls is not None and callable(orig_extract):
        merged_vocab_cache: list[Any] = [None]

        def _wrapped_extract(frame: Any, vocab: Any) -> str | None:
            res = orig_extract(frame, vocab)
            if res is not None:
                return res
            if addon_v is None:
                return None
            try:
                mv = merged_vocab_cache[0]
                if mv is None:
                    mp = addon_v / "vocab.json"
                    if mp.is_file():
                        mv = infer_mod.Vocab.load(mp)
                        merged_vocab_cache[0] = mv
                if mv is not None:
                    return orig_extract(frame, mv)
            except Exception:
                return None
            return None

        engine_cls._extract_frame_character = staticmethod(_wrapped_extract)

    infer_mod._SUPERAXEBOT_PATCHED = True
