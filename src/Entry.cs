using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Runs;

namespace SuperAxebotAdvisor;

[ModInitializer(nameof(Init))]
public static class Entry
{
    public const string ModId = "SuperAxebotAdvisor";
    private static readonly MegaCrit.Sts2.Core.Logging.Logger Log = new(ModId, LogType.Generic);

    private static string _addonDir = "";
    private static Harmony? _harmony;

    // Cached reflection handles for SuperAxebot & SpireAdvisor (no hard compile-time refs)
    private static Type? _modifyOptionType;
    private static Type? _furnaceType;
    private static Type? _partCardType;
    private static Type? _partInstallerType;
    private static Type? _partSlotType;
    private static Type? _partDrawFlowType;
    private static Type? _advisorEntryType;
    private static Type? _advisorLoopType;
    private static FieldInfo? _advisorLoopField;
    private static FieldInfo? _loopAutoPlayField;
    private static FieldInfo? _loopLastHashField;
    private static PropertyInfo? _autoPlayEnabledProp;
    private static MethodInfo? _restOptionOwnerGetter;
    private static FieldInfo? _decisionActionsField;
    private static FieldInfo? _legalActionSourceField;
    private static FieldInfo? _gameRefObjectField;

    private sealed class ModifyVisitState
    {
        public int Uses;
        public bool Completed;
        public HashSet<string> DockedSlotsThisVisit { get; } = new(StringComparer.Ordinal);
    }

    private static readonly ConditionalWeakTable<RestSiteOption, ModifyVisitState> ModifyVisits = new();

    public static void Init()
    {
        try
        {
            _addonDir = Path.GetDirectoryName(typeof(Entry).Assembly.Location) ?? "";
            Log.Info($"Initializing {ModId} from {_addonDir}");

            SyncBundledModels();
            InstallPatches();
        }
        catch (Exception ex)
        {
            Log.Error($"Init failed: {ex}");
        }
    }

    /// <summary>
    /// Copies bundled SUPERAXEBOT-*.pt weights from this add-on's models/ folder into SpireAdvisor's
    /// local models/ directory so players only need to install this add-on.
    /// </summary>
    private static void SyncBundledModels()
    {
        string bundledModelsDir = Path.Combine(_addonDir, "models");
        if (!Directory.Exists(bundledModelsDir))
        {
            return;
        }

        string[] bundledPts = Directory.GetFiles(bundledModelsDir, "*.pt");
        if (bundledPts.Length == 0)
        {
            return;
        }

        string dataDir = System.Environment.GetEnvironmentVariable("SPIRE_ADVISOR_LOG_DIR") ?? "";
        if (string.IsNullOrWhiteSpace(dataDir))
        {
            dataDir = Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),
                "SpireAdvisor");
        }

        string targetModelsDir = Path.Combine(dataDir, "models");
        Directory.CreateDirectory(targetModelsDir);

        var bundledNames = new HashSet<string>(
            bundledPts.Select(p => Path.GetFileName(p)),
            StringComparer.OrdinalIgnoreCase);

        // Clean up superseded older bundled SuperAxebot weights (e.g. v0.2.0's SUPERAXEBOT-4m-ema.pt)
        // so upgrading via Steam Workshop immediately switches SpireAdvisor to the new 19M model.
        DateTime newestBundledUtc = bundledPts.Max(p => new FileInfo(p).LastWriteTimeUtc);
        foreach (string existing in Directory.GetFiles(targetModelsDir, "SUPERAXEBOT-*.pt"))
        {
            string existingName = Path.GetFileName(existing);
            if (bundledNames.Contains(existingName))
            {
                continue;
            }
            try
            {
                var exInfo = new FileInfo(existing);
                bool isLegacyBundled = string.Equals(existingName, "SUPERAXEBOT-4m-ema.pt", StringComparison.OrdinalIgnoreCase);
                if (isLegacyBundled || exInfo.LastWriteTimeUtc < newestBundledUtc)
                {
                    File.Delete(existing);
                    Log.Info($"Removed superseded SuperAxebot model {existingName}");
                }
            }
            catch (Exception ex)
            {
                Log.Warn($"Could not remove old model {existingName}: {ex.Message}");
            }
        }

        foreach (string src in bundledPts)
        {
            string fileName = Path.GetFileName(src);
            string dst = Path.Combine(targetModelsDir, fileName);
            try
            {
                var srcInfo = new FileInfo(src);
                var dstInfo = new FileInfo(dst);
                if (!dstInfo.Exists || dstInfo.Length != srcInfo.Length || dstInfo.LastWriteTimeUtc < srcInfo.LastWriteTimeUtc)
                {
                    File.Copy(src, dst, overwrite: true);
                    Log.Info($"Synced bundled model to {dst} ({srcInfo.Length:N0} bytes)");
                }
            }
            catch (Exception ex)
            {
                Log.Warn($"Could not sync model {fileName}: {ex.Message}");
            }
        }
    }

    private static void InstallPatches()
    {
        _modifyOptionType = AccessTools.TypeByName("SuperAxebot.SuperAxebotCode.RestSite.ModifyRestSiteOption");
        _furnaceType = AccessTools.TypeByName("SuperAxebot.SuperAxebotCode.Relics.SuperheatedFurnace");
        _partCardType = AccessTools.TypeByName("SuperAxebot.SuperAxebotCode.Cards.Parts.PartCard");
        _partInstallerType = AccessTools.TypeByName("SuperAxebot.SuperAxebotCode.Parts.PartInstaller");
        _partSlotType = AccessTools.TypeByName("SuperAxebot.SuperAxebotCode.Parts.PartSlot");
        _partDrawFlowType = AccessTools.TypeByName("SuperAxebot.SuperAxebotCode.PartDraw.PartDrawFlow");
        _advisorEntryType = AccessTools.TypeByName("SpireAdvisor.Entry");
        _advisorLoopType = AccessTools.TypeByName("SpireAdvisor.Advisor.AdvisorLoop");
        _restOptionOwnerGetter = AccessTools.PropertyGetter(typeof(RestSiteOption), "Owner");

        if (_modifyOptionType == null)
        {
            Log.Warn("SuperAxebot not detected; bridge patches skipped.");
            return;
        }

        if (_advisorEntryType == null)
        {
            Log.Warn("SpireAdvisor not detected; bridge patches skipped.");
            return;
        }

        _advisorLoopField = _advisorEntryType.GetField("Loop", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        _loopAutoPlayField = _advisorLoopType?.GetField("_autoPlay", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        _loopLastHashField = _advisorLoopType?.GetField("_lastHash", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        _harmony = new Harmony("nagis.superaxebot.advisor");
        int patched = 0;

        // 1. Redirect SpireAdvisor FrameSource vocabDir to this add-on's bundled merged vocab/ (append-only on vanilla).
        Type? frameSourceType = AccessTools.TypeByName("SpireAdvisor.Advisor.FrameSource");
        ConstructorInfo? frameSourceCtor = frameSourceType?.GetConstructor([typeof(string), typeof(string)]);
        if (frameSourceCtor != null)
        {
            _harmony.Patch(frameSourceCtor, prefix: new HarmonyMethod(typeof(Entry), nameof(FrameSourceCtorPrefix)));
            patched++;
        }

        // 2. Filter ModifyRestSiteOption out of SpireAdvisor's Rest decision once modification is done or unnecessary,
        //    so AI immediately recommends Heal / Smith next (while the player's UI Modify button stays usable!).
        Type? roomDecisionsType = AccessTools.TypeByName("SpireAdvisor.Decisions.RoomDecisions");
        MethodInfo? restMethod = roomDecisionsType?.GetMethod("Rest", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        if (restMethod != null)
        {
            _harmony.Patch(restMethod, postfix: new HarmonyMethod(typeof(Entry), nameof(RoomDecisionsRestPostfix)));
            patched++;
        }

        // 3. Hook ModifyRestSiteOption.OnSelect:
        //    - AutoPlay ON : opens vanilla CardSelectCmd.FromSimpleGrid so SpireAdvisor picks & docks arms hands-free.
        //    - AutoPlay OFF: lets custom Workshop open normally, then signals "Modify complete" to AI upon closing.
        MethodInfo? onSelect = _modifyOptionType.GetMethod("OnSelect", BindingFlags.Instance | BindingFlags.Public);
        if (onSelect != null)
        {
            _harmony.Patch(
                onSelect,
                prefix: new HarmonyMethod(typeof(Entry), nameof(ModifyOnSelectPrefix)),
                postfix: new HarmonyMethod(typeof(Entry), nameof(ModifyOnSelectPostfix)));
            patched++;
        }

        // 4. Skip blocking 3-card PartDrawFlow overlay ONLY while SpireAdvisor AutoPlay (F10) is enabled.
        if (_partDrawFlowType != null)
        {
            foreach (MethodInfo showMethod in _partDrawFlowType.GetMethods(BindingFlags.Static | BindingFlags.Public).Where(m => m.Name == "Show"))
            {
                _harmony.Patch(showMethod, prefix: new HarmonyMethod(typeof(Entry), nameof(PartDrawShowPrefix)));
                patched++;
            }
        }

        // 5. Pause SpireAdvisor AutoPlay while "Weapon Get!" (AxebotWeaponGet) staging is playing,
        //    so AI waits for the boss-disc reveal animation to finish (or be skipped) before clicking onward.
        Type? autoPlayType = AccessTools.TypeByName("SpireAdvisor.Game.AutoPlay");
        MethodInfo? autoPlayTick = autoPlayType?.GetMethod("Tick", BindingFlags.Instance | BindingFlags.Public);
        if (autoPlayTick != null)
        {
            _harmony.Patch(autoPlayTick, prefix: new HarmonyMethod(typeof(Entry), nameof(AutoPlayTickPrefix)));
            patched++;
        }

        // 6. Zero-config SpireAdvisor ManagedServer bridge:
        //    Mirrors SpireAdvisor's server/ into %LOCALAPPDATA%/SpireAdvisor/axebot_server with an in-memory
        //    axebot_patch.py shim (never touches SpireAdvisor's Steam Workshop files & auto-syncs on updates!)
        //    and redirects server VocabDir to our bundled append-only Axebot + vanilla vocab.
        Type? managedServerType = AccessTools.TypeByName("SpireAdvisor.Net.ManagedServer");
        if (managedServerType != null)
        {
            MethodInfo? findServerDir = managedServerType.GetMethod("FindBundledServerDir", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (findServerDir != null)
            {
                _harmony.Patch(findServerDir, postfix: new HarmonyMethod(typeof(Entry), nameof(FindBundledServerDirPostfix)));
                patched++;
            }

            MethodInfo? findVocabDir = managedServerType.GetMethod("FindVocabDir", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (findVocabDir != null)
            {
                _harmony.Patch(findVocabDir, postfix: new HarmonyMethod(typeof(Entry), nameof(FindVocabDirPostfix)));
                patched++;
            }
        }

        Log.Info($"Installed {patched} SuperAxebot <-> SpireAdvisor bridge patch(es).");
    }

    private static bool IsAutoPlayEnabled()
    {
        try
        {
            object? loop = _advisorLoopField?.GetValue(null);
            if (loop == null || _loopAutoPlayField == null) return false;
            object? autoPlay = _loopAutoPlayField.GetValue(loop);
            if (autoPlay == null) return false;
            _autoPlayEnabledProp ??= autoPlay.GetType().GetProperty("Enabled", BindingFlags.Instance | BindingFlags.Public);
            return _autoPlayEnabledProp?.GetValue(autoPlay) is true;
        }
        catch
        {
            return false;
        }
    }

    private static void ForceAdvisorRescan()
    {
        try
        {
            object? loop = _advisorLoopField?.GetValue(null);
            if (loop != null && _loopLastHashField != null)
            {
                _loopLastHashField.SetValue(loop, 0UL);
            }
        }
        catch
        {
            // Non-critical; next decision hash change will also trigger a rescan.
        }
    }

    private static Player? GetRestOptionOwner(RestSiteOption option) =>
        _restOptionOwnerGetter?.Invoke(option, null) as Player;

    private static object? GetFurnace(Player? player)
    {
        if (player == null || _furnaceType == null) return null;
        return player.Relics.FirstOrDefault(r => _furnaceType.IsInstanceOfType(r));
    }

    private static List<object> GetUndockedOwnedParts(Player player, object furnace, HashSet<string>? excludeSlots = null)
    {
        var result = new List<object>();
        if (_partInstallerType == null || _partSlotType == null) return result;

        MethodInfo? dockedMethod = _partInstallerType.GetMethod("Docked", BindingFlags.Static | BindingFlags.Public);
        PropertyInfo? ownedPartsProp = furnace.GetType().GetProperty("OwnedParts", BindingFlags.Instance | BindingFlags.Public);
        if (dockedMethod == null || ownedPartsProp?.GetValue(furnace) is not IEnumerable ownedParts) return result;

        object strikeSlot = Enum.Parse(_partSlotType, "Strike");
        object defendSlot = Enum.Parse(_partSlotType, "Defend");
        object? dockedStrike = dockedMethod.Invoke(null, [player, strikeSlot]);
        object? dockedDefend = dockedMethod.Invoke(null, [player, defendSlot]);
        ModelId? dockedStrikeId = (dockedStrike as AbstractModel)?.Id;
        ModelId? dockedDefendId = (dockedDefend as AbstractModel)?.Id;

        foreach (object part in ownedParts)
        {
            if (part is not AbstractModel am) continue;
            if (am.Id == dockedStrikeId || am.Id == dockedDefendId) continue;

            if (excludeSlots is { Count: > 0 })
            {
                PropertyInfo? slotProp = part.GetType().GetProperty("Slot", BindingFlags.Instance | BindingFlags.Public);
                string? slotName = slotProp?.GetValue(part)?.ToString();
                if (slotName != null && excludeSlots.Contains(slotName)) continue;
            }

            result.Add(part);
        }

        return result;
    }

    // ---- Patch 1: FrameSource vocabDir redirect ----
    private static void FrameSourceCtorPrefix(ref string vocabDir)
    {
        try
        {
            string bundledVocabDir = Path.Combine(_addonDir, "vocab");
            if (File.Exists(Path.Combine(bundledVocabDir, "vocab.json"))
                && File.Exists(Path.Combine(bundledVocabDir, "catalog.json")))
            {
                Log.Info($"Redirecting SpireAdvisor FrameSource vocabDir -> {bundledVocabDir}");
                vocabDir = bundledVocabDir;
            }
        }
        catch (Exception ex)
        {
            Log.Warn($"FrameSourceCtorPrefix failed: {ex.Message}");
        }
    }

    // ---- Patch 2: Hide Modify from SpireAdvisor once done or when 0 undocked arms exist ----
    private static void RoomDecisionsRestPostfix(Player player, object d, ref bool __result)
    {
        try
        {
            if (!__result || d == null || _modifyOptionType == null) return;

            _decisionActionsField ??= d.GetType().GetField("Actions", BindingFlags.Instance | BindingFlags.Public);
            if (_decisionActionsField?.GetValue(d) is not IList actions || actions.Count == 0) return;

            object? furnace = GetFurnace(player);

            for (int i = actions.Count - 1; i >= 0; i--)
            {
                object? action = actions[i];
                if (action == null) continue;

                _legalActionSourceField ??= action.GetType().GetField("Source", BindingFlags.Instance | BindingFlags.Public);
                object? source = _legalActionSourceField?.GetValue(action);
                if (source == null) continue;

                _gameRefObjectField ??= source.GetType().GetField("Object", BindingFlags.Instance | BindingFlags.Public);
                object? refObj = _gameRefObjectField?.GetValue(source);
                if (refObj is not RestSiteOption opt || !_modifyOptionType.IsInstanceOfType(opt)) continue;

                ModifyVisitState visit = ModifyVisits.GetOrCreateValue(opt);
                bool shouldHideFromAi = visit.Completed
                    || visit.Uses >= 2
                    || furnace == null
                    || GetUndockedOwnedParts(player, furnace, visit.DockedSlotsThisVisit).Count == 0;

                if (shouldHideFromAi)
                {
                    actions.RemoveAt(i);
                }
            }

            __result = actions.Count > 0;
        }
        catch (Exception ex)
        {
            Log.Warn($"RoomDecisionsRestPostfix failed: {ex.Message}");
        }
    }

    // ---- Patch 3: ModifyRestSiteOption.OnSelect ----
    private static bool ModifyOnSelectPrefix(RestSiteOption __instance, ref Task<bool> __result)
    {
        if (!IsAutoPlayEnabled())
        {
            // Manual play: let the real Godot Workshop UI open normally.
            return true;
        }

        __result = RunAutoPlayModifyAsync(__instance);
        return false;
    }

    private static void ModifyOnSelectPostfix(RestSiteOption __instance, ref Task<bool> __result)
    {
        if (IsAutoPlayEnabled())
        {
            // Already handled by RunAutoPlayModifyAsync.
            return;
        }

        __result = WrapManualModifyAsync(__instance, __result);
    }

    private static async Task<bool> WrapManualModifyAsync(RestSiteOption option, Task<bool> originalTask)
    {
        bool res = await originalTask;
        ModifyVisitState visit = ModifyVisits.GetOrCreateValue(option);
        visit.Completed = true;
        ForceAdvisorRescan();
        ShowStatusToast(IsKoreanUi()
            ? "개조 완료 — AI가 다음 행동(회복/강화)을 추천합니다"
            : "Modify complete — AI ready for Heal / Smith");
        return res;
    }

    private static async Task<bool> RunAutoPlayModifyAsync(RestSiteOption option)
    {
        ModifyVisitState visit = ModifyVisits.GetOrCreateValue(option);
        Player? player = GetRestOptionOwner(option);
        object? furnace = GetFurnace(player);
        if (player == null || furnace == null || _partCardType == null || _partInstallerType == null)
        {
            visit.Completed = true;
            ForceAdvisorRescan();
            return false;
        }

        List<object> undocked = GetUndockedOwnedParts(player, furnace, visit.DockedSlotsThisVisit);
        if (undocked.Count == 0)
        {
            visit.Completed = true;
            ForceAdvisorRescan();
            return false;
        }

        PropertyInfo? allPartCardsProp = _partCardType.GetProperty("All", BindingFlags.Static | BindingFlags.Public);
        PropertyInfo? cardPartProp = _partCardType.GetProperty("Part", BindingFlags.Instance | BindingFlags.Public);
        if (allPartCardsProp?.GetValue(null) is not IEnumerable allPartCards || cardPartProp == null)
        {
            visit.Completed = true;
            ForceAdvisorRescan();
            return false;
        }

        var canonicalByPartId = new Dictionary<ModelId, CardModel>();
        foreach (object pc in allPartCards)
        {
            if (pc is CardModel cm && cardPartProp.GetValue(pc) is AbstractModel partModel)
            {
                canonicalByPartId[partModel.Id] = cm;
            }
        }

        var candidates = new List<CardModel>();
        foreach (object part in undocked)
        {
            if (part is AbstractModel pm && canonicalByPartId.TryGetValue(pm.Id, out CardModel? canonical))
            {
                candidates.Add(player.RunState.CreateCard(canonical, player));
            }
        }

        if (candidates.Count == 0)
        {
            visit.Completed = true;
            ForceAdvisorRescan();
            return false;
        }

        var prefs = new CardSelectorPrefs(new LocString("rest_site_ui", "SUPERAXEBOT_WORKSHOP.title"), 1)
        {
            Cancelable = true,
            RequireManualConfirmation = false,
        };

        IEnumerable<CardModel> picked = await CardSelectCmd.FromSimpleGrid(
            new BlockingPlayerChoiceContext(), candidates, player, prefs);
        CardModel? chosenCard = picked.FirstOrDefault();

        if (chosenCard == null)
        {
            visit.Completed = true;
            ForceAdvisorRescan();
            return false;
        }

        object? chosenPart = cardPartProp.GetValue(chosenCard);
        PropertyInfo? slotProp = chosenPart?.GetType().GetProperty("Slot", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo? dockMethod = _partInstallerType.GetMethod("Dock", BindingFlags.Static | BindingFlags.Public);
        if (chosenPart != null && slotProp != null && dockMethod != null)
        {
            object slot = slotProp.GetValue(chosenPart)!;
            dockMethod.Invoke(null, [player, slot, chosenPart]);
            visit.Uses++;
            string? slotName = slot.ToString();
            if (slotName != null)
            {
                visit.DockedSlotsThisVisit.Add(slotName);
            }

            if (visit.Uses >= 2 || GetUndockedOwnedParts(player, furnace, visit.DockedSlotsThisVisit).Count == 0)
            {
                visit.Completed = true;
            }

            string partTitle = chosenCard.Title;
            ShowStatusToast(IsKoreanUi()
                ? $"AI 개조 완료: {partTitle} 장착"
                : $"AI Modify complete: {partTitle} docked");
        }
        else
        {
            visit.Completed = true;
        }

        ForceAdvisorRescan();
        // Never consumes the Rest Site action (same as Super Axebot's ModifyRestSiteOption).
        return false;
    }

    // ---- Patch 4: Skip PartDrawFlow click-to-continue overlay during AutoPlay ----
    private static bool PartDrawShowPrefix()
    {
        if (IsAutoPlayEnabled())
        {
            return false;
        }

        return true;
    }

    // ---- Patch 5: Pause SpireAdvisor AutoPlay while "Weapon Get!" staging is active ----
    private static void AutoPlayTickPrefix(ref bool paused)
    {
        if (!paused && IsWeaponGetShowActive())
        {
            paused = true;
        }
    }

    private static string GetSpireAdvisorDataDir()
    {
        string dataDir = System.Environment.GetEnvironmentVariable("SPIRE_ADVISOR_LOG_DIR") ?? "";
        if (string.IsNullOrWhiteSpace(dataDir))
        {
            dataDir = Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),
                "SpireAdvisor");
        }

        return dataDir;
    }

    // ---- Patch 6: Zero-touch ManagedServer proxy + VocabDir redirect ----
    private static void FindVocabDirPostfix(ref string? __result)
    {
        try
        {
            string bundledVocabDir = Path.Combine(_addonDir, "vocab");
            if (File.Exists(Path.Combine(bundledVocabDir, "vocab.json"))
                && File.Exists(Path.Combine(bundledVocabDir, "catalog.json")))
            {
                __result = bundledVocabDir;
            }
        }
        catch (Exception ex)
        {
            Log.Warn($"FindVocabDirPostfix failed: {ex.Message}");
        }
    }

    private static void FindBundledServerDirPostfix(ref string? __result)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(__result) || !Directory.Exists(__result))
            {
                return;
            }

            string patchSrc = Path.Combine(_addonDir, "server", "axebot_patch.py");
            if (!File.Exists(patchSrc))
            {
                return;
            }

            string origServerDir = Path.GetFullPath(__result);
            string origInfer = Path.Combine(origServerDir, "infer.py");
            string origAdvisor = Path.Combine(origServerDir, "advisor_server.py");
            if (!File.Exists(origInfer) || !File.Exists(origAdvisor))
            {
                return;
            }

            string proxyDir = Path.Combine(GetSpireAdvisorDataDir(), "axebot_server");
            string origParent = Directory.GetParent(origServerDir)?.FullName ?? origServerDir;
            string origVocabDir = Path.Combine(origParent, "vocab");
            string addonVocabDir = Path.Combine(_addonDir, "vocab");

            var inferInfo = new FileInfo(origInfer);
            var patchInfo = new FileInfo(patchSrc);
            string stamp = $"{origServerDir}|{inferInfo.Length}|{inferInfo.LastWriteTimeUtc.Ticks}|{patchInfo.Length}|{patchInfo.LastWriteTimeUtc.Ticks}|{addonVocabDir}";
            string stampPath = Path.Combine(proxyDir, "_axebot_sync_stamp.txt");
            string shimPath = Path.Combine(proxyDir, "advisor_server.py");
            string origCopyPath = Path.Combine(proxyDir, "_orig_advisor_server.py");

            bool upToDate = File.Exists(stampPath)
                && File.Exists(shimPath)
                && File.Exists(origCopyPath)
                && File.Exists(Path.Combine(proxyDir, "axebot_patch.py"))
                && string.Equals(File.ReadAllText(stampPath), stamp, StringComparison.Ordinal);

            if (!upToDate)
            {
                Directory.CreateDirectory(proxyDir);
                MirrorServerDirectory(origServerDir, proxyDir);
                File.Copy(origAdvisor, origCopyPath, overwrite: true);
                File.Copy(patchSrc, Path.Combine(proxyDir, "axebot_patch.py"), overwrite: true);

                string escAddon = addonVocabDir.Replace("\\", "\\\\").Replace("\"", "\\\"");
                string escOrig = origVocabDir.Replace("\\", "\\\\").Replace("\"", "\\\"");
                string shimSource =
                    "\"\"\"Auto-generated Super Axebot SpireAdvisor shim (never modifies Workshop files).\"\"\"\n" +
                    "from __future__ import annotations\n" +
                    "import os, sys\n" +
                    "from pathlib import Path\n\n" +
                    "_DIR = Path(__file__).resolve().parent\n" +
                    "if str(_DIR) not in sys.path:\n" +
                    "    sys.path.insert(0, str(_DIR))\n\n" +
                    $"os.environ.setdefault(\"AXEBOT_ADDON_VOCAB_DIR\", \"{escAddon}\")\n" +
                    $"os.environ.setdefault(\"AXEBOT_ORIG_VOCAB_DIR\", \"{escOrig}\")\n\n" +
                    "import infer\n" +
                    "import axebot_patch\n" +
                    $"axebot_patch.apply(infer, \"{escAddon}\", \"{escOrig}\")\n\n" +
                    "import _orig_advisor_server\n\n" +
                    "if __name__ == \"__main__\":\n" +
                    "    raise SystemExit(_orig_advisor_server.main())\n";
                File.WriteAllText(shimPath, shimSource, new System.Text.UTF8Encoding(false));
                File.WriteAllText(stampPath, stamp, new System.Text.UTF8Encoding(false));
                Log.Info($"Synced SpireAdvisor server shim -> {proxyDir}");
            }

            __result = proxyDir;
        }
        catch (Exception ex)
        {
            Log.Warn($"FindBundledServerDirPostfix failed (falling back to stock server): {ex.Message}");
        }
    }

    private static void MirrorServerDirectory(string srcDir, string dstDir)
    {
        Directory.CreateDirectory(dstDir);
        foreach (string file in Directory.GetFiles(srcDir))
        {
            string name = Path.GetFileName(file);
            if (name.EndsWith(".bak", StringComparison.OrdinalIgnoreCase)) continue;
            if (string.Equals(name, "advisor_server.py", StringComparison.OrdinalIgnoreCase)) continue;
            File.Copy(file, Path.Combine(dstDir, name), overwrite: true);
        }

        foreach (string sub in Directory.GetDirectories(srcDir))
        {
            string name = Path.GetFileName(sub);
            if (string.Equals(name, "__pycache__", StringComparison.OrdinalIgnoreCase)) continue;
            MirrorServerDirectory(sub, Path.Combine(dstDir, name));
        }
    }

    private static bool IsWeaponGetShowActive()
    {
        try
        {
            if (NGame.Instance is not { } game || !GodotObject.IsInstanceValid(game))
            {
                return false;
            }

            Node? wg = game.GetNodeOrNull("AxebotWeaponGet");
            return wg != null && GodotObject.IsInstanceValid(wg) && !wg.IsQueuedForDeletion();
        }
        catch
        {
            return false;
        }
    }

    private static bool IsKoreanUi()
    {
        string lang = LocManager.Instance?.Language ?? "";
        return lang.StartsWith("kor", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Shows a brief non-blocking status toast at the top-center of the screen.</summary>
    private static void ShowStatusToast(string message)
    {
        try
        {
            if (NGame.Instance is not { } game) return;
            Callable.From(() => SpawnToast(game, message)).CallDeferred();
        }
        catch
        {
            // Purely cosmetic.
        }
    }

    private static void SpawnToast(Node parent, string message)
    {
        try
        {
            const string layerName = "SuperAxebotAdvisorToast";
            if (parent.GetNodeOrNull<CanvasLayer>(layerName) is { } existing && GodotObject.IsInstanceValid(existing))
            {
                existing.QueueFree();
            }

            var layer = new CanvasLayer { Layer = 88, Name = layerName };
            var center = new CenterContainer
            {
                MouseFilter = Control.MouseFilterEnum.Ignore,
                AnchorLeft = 0f,
                AnchorRight = 1f,
                AnchorTop = 0f,
                AnchorBottom = 0f,
                OffsetTop = 76f,
                OffsetBottom = 128f,
            };

            var panel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
            var style = new StyleBoxFlat
            {
                BgColor = new Color(0.08f, 0.11f, 0.16f, 0.92f),
                BorderColor = new Color(0.95f, 0.72f, 0.22f, 0.95f),
            };
            style.SetBorderWidthAll(2);
            style.SetCornerRadiusAll(8);
            style.SetContentMarginAll(10f);
            panel.AddThemeStyleboxOverride("panel", style);

            var label = new Label
            {
                Text = message,
                MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            if (ResolveToastFont() is { } font)
            {
                label.AddThemeFontOverride("font", font);
            }
            label.AddThemeColorOverride("font_color", new Color(1f, 0.96f, 0.86f, 1f));
            label.AddThemeFontSizeOverride("font_size", 18);

            panel.AddChild(label);
            center.AddChild(panel);
            layer.AddChild(center);
            parent.AddChild(layer);

            Tween tween = layer.CreateTween();
            tween.TweenInterval(2.4);
            tween.TweenProperty(panel, "modulate:a", 0.0f, 0.45);
            tween.TweenCallback(Callable.From(() =>
            {
                if (GodotObject.IsInstanceValid(layer))
                {
                    layer.QueueFree();
                }
            }));
        }
        catch (Exception ex)
        {
            Log.Warn($"Toast failed: {ex.Message}");
        }
    }

    private static Font? ResolveToastFont()
    {
        try
        {
            Type? wf = AccessTools.TypeByName("SuperAxebot.SuperAxebotCode.Workshop.WorkshopFlow");
            MethodInfo? fontMethod = wf?.GetMethod("Font", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (fontMethod?.Invoke(null, null) is Font wfFont)
            {
                return wfFont;
            }

            Type? hud = AccessTools.TypeByName("SpireAdvisor.Ui.Hud");
            FieldInfo? bodyField = hud?.GetField("BodyFont", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (bodyField?.GetValue(null) is Font hudFont)
            {
                return hudFont;
            }
        }
        catch
        {
            // Fallback to default theme font.
        }

        return null;
    }
}
