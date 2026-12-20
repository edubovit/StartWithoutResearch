using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace StartWithoutResearch;

[HarmonyPatch]
public sealed class StartWithoutResearchMod : Mod
{
    private sealed class Choice
    {
        public bool Enabled;
    }

    // RimWorld keeps this object through Back/Next and discards it after map creation.
    private static readonly ConditionalWeakTable<GameInitData, Choice> Choices = new();

    public StartWithoutResearchMod(ModContentPack content) : base(content)
    {
        new Harmony(content.PackageId).PatchAll(typeof(StartWithoutResearchMod).Assembly);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Page_SelectStoryteller), nameof(Page_SelectStoryteller.DoWindowContents))]
    private static void DrawCheckbox(Rect rect)
    {
        var data = Find.GameInitData;
        if (data == null || TutorSystem.TutorialMode)
            return;

        var choice = Choices.GetOrCreateValue(data);
        var previousFont = Text.Font;
        Text.Font = GameFont.Small;
        string label = "SWR_StartWithoutResearch".Translate();
        float width = Mathf.Ceil(Text.CalcSize(label).x) + 12f + Widgets.CheckboxSize;
        var row = new Rect(rect.xMax - width, rect.y, width, 32f);
        Widgets.DrawHighlightIfMouseover(row);
        Widgets.CheckboxLabeled(row, label, ref choice.Enabled);
        TooltipHandler.TipRegionByKey(row, "SWR_StartWithoutResearchTip");
        Text.Font = previousFont;
    }

    // The Archonexus restart also calls ApplyPlayerStartingResearch, outside this setup.
    private static bool SkipGrants =>
        Find.GameInitData is { } data && Choices.TryGetValue(data, out var choice) && choice.Enabled;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(ResearchUtility), nameof(ResearchUtility.ApplyPlayerStartingResearch))]
    private static bool AllowFactionAndIdeologyGrants() => !SkipGrants;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(ScenPart_StartingResearch), nameof(ScenPart_StartingResearch.PostGameStart))]
    private static bool AllowScenarioGrant() => !SkipGrants;
}
