using Artisan.CraftingLogic.CraftData;
using Artisan.RawInformation;
using Artisan.RawInformation.Character;
using Dalamud.Interface.Components;
using Dalamud.Interface.Textures.TextureWraps;
using ECommons.DalamudServices;
using ECommons.ImGuiMethods;
using Dalamud.Bindings.ImGui;
using System;
using static Artisan.RawInformation.AddonExtensions;
using System.Numerics;

namespace Artisan.CraftingLogic.Solvers;

public class ExpertSolverSettings
{
    public bool MaxIshgardRecipes;
    public bool UseReflectOpener;
    public bool MuMeIntensiveGood = true; // if true, we allow spending mume on intensive (400p) rather than rapid (500p) if good condition procs
    public bool MuMeIntensiveMalleable = false; // if true and we have malleable during mume, use intensive rather than hoping for rapid
    public bool MuMeIntensiveLastResort = true; // if true and we're on last step of mume, use intensive (forcing via H&S if needed) rather than hoping for rapid (unless we have centered)
    public bool MuMePrimedManip = false; // if true, allow using primed manipulation after veneration is up on mume
    public bool MuMeAllowObserve = false; // if true, observe rather than use actions during unfavourable conditions to conserve durability
    public int MuMeMinStepsForManip = 2; // if this or less rounds are remaining on mume, don't use manipulation under favourable conditions
    public int MuMeMinStepsForVene = 1; // if this or less rounds are remaining on mume, don't use veneration
    public int MidMinIQForHSPrecise = 10; // min iq stacks where we use h&s+precise; 10 to disable
    public bool MidBaitPliantWithObservePreQuality = true; // if true, when very low on durability and without manip active during pre-quality phase, we use observe rather than normal manip
    public bool MidBaitPliantWithObserveAfterIQ = true; // if true, when very low on durability and without manip active after iq has 10 stacks, we use observe rather than normal manip or inno+finnesse
    public bool MidPrimedManipPreQuality = true; // if true, allow using primed manipulation during pre-quality phase
    public bool MidPrimedManipAfterIQ = true; // if true, allow using primed manipulation during after iq has 10 stacks
    public bool MidKeepHighDuraUnbuffed = true; // if true, observe rather than use actions during unfavourable conditions to conserve durability when no buffs are active
    public bool MidKeepHighDuraVeneration = false; // if true, observe rather than use actions during unfavourable conditions to conserve durability when veneration is active
    public bool MidAllowVenerationGoodOmen = true; // if true, we allow using veneration during iq phase if we lack a lot of progress on good omen
    public bool MidAllowVenerationAfterIQ = true; // if true, we allow using veneration after iq is fully stacked if we still lack a lot of progress
    public bool MidAllowIntensiveUnbuffed = false; // if true, we allow spending good condition on intensive if we still need progress when no buffs are active
    public bool MidAllowIntensiveVeneration = false; // if true, we allow spending good condition on intensive if we still need progress when veneration is active
    public bool MidAllowPrecise = true; // if true, we allow spending good condition on precise touch if we still need iq
    public bool MidAllowSturdyPreсise = false; // if true,we consider sturdy+h&s+precise touch a good move for building iq
    public bool MidAllowCenteredHasty = true; // if true, we consider centered hasty touch a good move for building iq (85% reliability)
    public bool MidAllowSturdyHasty = true; // if true, we consider sturdy hasty touch a good move for building iq (50% reliability), otherwise we use combo
    public bool MidAllowGoodPrep = true; // if true, we consider prep touch a good move for finisher under good+inno+gs
    public bool MidAllowSturdyPrep = true; // if true, we consider prep touch a good move for finisher under sturdy+inno
    public bool MidGSBeforeInno = true; // if true, we start quality combos with gs+inno rather than just inno
    public bool MidFinishProgressBeforeQuality = false; // if true, at 10 iq we first finish progress before starting on quality
    public bool MidObserveGoodOmenForTricks = false; // if true, we'll observe on good omen where otherwise we'd use tricks on good
    public bool FinisherBaitGoodByregot = true; // if true, use careful observations to try baiting good byregot
    public bool EmergencyCPBaitGood = false; // if true, we allow spending careful observations to try baiting good for tricks when we really lack cp
	public bool RapidSynthYoloAllowed = true; // if false, expert crafting may lock up midway, so not good for AFK crafting. This yolo however is likely to fail the craft, so disabling gives opportunity for intervention
    public bool UseMaterialMiracle = false;
	public int MinimumStepsBeforeMiracle = 10;

    [NonSerialized]
    public IDalamudTextureWrap? expertIcon;

    public ExpertSolverSettings()
    {
        var tex = Svc.PluginInterface.UiBuilder.LoadUld("ui/uld/RecipeNoteBook.uld");
        expertIcon = tex?.LoadTexturePart("ui/uld/RecipeNoteBook_hr1.tex", 14);
    }

    public bool Draw()
    {
        ImGui.TextWrapped(Loc.T("The expert recipe solver is not an alternative to the standard solver. This is used exclusively with expert recipes."));
        if (expertIcon != null)
        {
            ImGui.TextWrapped(Loc.T("This solver only applies to recipes with the"));
            ImGui.SameLine();
            ImGui.Image(expertIcon.Handle, expertIcon.Size, new Vector2(0, 0), new Vector2(1, 1), new Vector4(0.94f, 0.57f, 0f, 1f));
            ImGui.SameLine();
            ImGui.TextWrapped(Loc.T("icon in the crafting log."));
        }
        bool changed = false;
        ImGui.Indent();
        if (ImGui.CollapsingHeader(Loc.T("Opener Settings")))
        {
            changed |= ImGui.Checkbox(Loc.F("Use {0} instead of {1} for the opener", Skills.Reflect.NameOfAction(), Skills.MuscleMemory.NameOfAction()), ref UseReflectOpener);
            changed |= ImGui.Checkbox(Loc.F("Allow spending {0} on {1} (400%) rather than {2} (500%) if {3} {4}", Skills.MuscleMemory.NameOfAction(), Skills.IntensiveSynthesis.NameOfAction(), Skills.RapidSynthesis.NameOfAction(), Condition.Good.ToLocalizedString(), ConditionString), ref MuMeIntensiveGood);
            changed |= ImGui.Checkbox(Loc.F("If {0} {1} during {2}, use {3} + {4}", Condition.Malleable.ToLocalizedString(), ConditionString, Skills.MuscleMemory.NameOfAction(), Skills.HeartAndSoul.NameOfAction(), Skills.IntensiveSynthesis.NameOfAction()), ref MuMeIntensiveMalleable);
            changed |= ImGui.Checkbox(Loc.F("If at last step of {0} and not {1} {2}, use {3} (forcing via {4} if necessary)", Skills.MuscleMemory.NameOfAction(), Condition.Centered.ToLocalizedString(), ConditionString, Skills.IntensiveSynthesis.NameOfAction(), Skills.HeartAndSoul.NameOfAction()), ref MuMeIntensiveLastResort);
            changed |= ImGui.Checkbox(Loc.F("Use {0} on {1} {2}, if {3} is already active", Skills.Manipulation.NameOfAction(), Condition.Primed.ToLocalizedString(), ConditionString, Skills.Veneration.NameOfAction()), ref MuMePrimedManip);
            changed |= ImGui.Checkbox(Loc.F("{0} during unfavourable {1} instead of spending {2} on {3}", Skills.Observe.NameOfAction(), ConditionString, DurabilityString, Skills.RapidSynthesis.NameOfAction()), ref MuMeAllowObserve);
            ImGui.Text(Loc.F("Allow {0} only if more than this amount of steps remain on {1}", Skills.Manipulation.NameOfAction(), Skills.MuscleMemory.NameOfAction()));
            ImGui.PushItemWidth(250);
            changed |= ImGui.SliderInt("###MumeMinStepsForManip", ref MuMeMinStepsForManip, 0, 5);
            ImGui.Text(Loc.F("Allow {0} only if more than this amount of steps remain on {1}", Skills.Veneration.NameOfAction(), Skills.MuscleMemory.NameOfAction()));
            ImGui.PushItemWidth(250);
            changed |= ImGui.SliderInt("###MuMeMinStepsForVene", ref MuMeMinStepsForVene, 0, 5);
        }
        if (ImGui.CollapsingHeader(Loc.T("Main Rotation Settings")))
        {
            ImGui.Text(Loc.F("Minimum {0} stacks to spend {1} on {2} (10 to disable)", Buffs.InnerQuiet.NameOfBuff(), Skills.HeartAndSoul.NameOfAction(), Skills.PreciseTouch.NameOfAction()));
            ImGui.PushItemWidth(250);
            changed |= ImGui.SliderInt($"###MidMinIQForHSPrecise", ref MidMinIQForHSPrecise, 0, 10);
            changed |= ImGui.Checkbox(Loc.F("On low {0}, prefer {1} over non-{2} {3} before {4} has 10 stacks", DurabilityString, Skills.Observe.NameOfAction(), Condition.Pliant.ToLocalizedString(), Skills.Manipulation.NameOfAction(), Buffs.InnerQuiet.NameOfBuff()), ref MidBaitPliantWithObservePreQuality);
            changed |= ImGui.Checkbox(Loc.F("On low {0}, prefer {1} over non-{2} {3} / {4}+{5} after {6} has 10 stacks", DurabilityString, Skills.Observe.NameOfAction(), Condition.Pliant.ToLocalizedString(), Skills.Manipulation.NameOfAction(), Skills.Innovation.NameOfAction(), Skills.TrainedFinesse.NameOfAction(), Buffs.InnerQuiet.NameOfBuff()), ref MidBaitPliantWithObserveAfterIQ);
            changed |= ImGui.Checkbox(Loc.F("Use {0} on {1} {2} before {3} has 10 stacks", Skills.Manipulation.NameOfAction(), Condition.Primed.ToLocalizedString(), ConditionString, Buffs.InnerQuiet.NameOfBuff()), ref MidPrimedManipPreQuality);
            changed |= ImGui.Checkbox(Loc.F("Use {0} on {1} {2} after {3} has 10 stacks, if enough CP is available to utilize {4} well", Skills.Manipulation.NameOfAction(), Condition.Primed.ToLocalizedString(), ConditionString, Buffs.InnerQuiet.NameOfBuff(), DurabilityString), ref MidPrimedManipAfterIQ);
            changed |= ImGui.Checkbox(Loc.F("Allow {0} during unfavourable {1} without buffs", Skills.Observe.NameOfAction(), ConditionString), ref MidKeepHighDuraUnbuffed);
            changed |= ImGui.Checkbox(Loc.F("Allow {0} during unfavourable {1} under {2}", Skills.Observe.NameOfAction(), ConditionString, Buffs.Veneration.NameOfBuff()), ref MidKeepHighDuraVeneration);
            changed |= ImGui.Checkbox(Loc.F("Allow {0} if we still have large {1} deficit (more than {2} can complete) on {3}", Skills.Veneration.NameOfAction(), ProgressString, Skills.IntensiveSynthesis.NameOfAction(), Condition.GoodOmen.ToLocalizedString()), ref MidAllowVenerationGoodOmen);
            changed |= ImGui.Checkbox(Loc.F("Allow {0} if we still have large {1} deficit (more than {2} can complete) after {3} has 10 stacks", Skills.Veneration.NameOfAction(), ProgressString, Skills.RapidSynthesis.NameOfAction(), Buffs.InnerQuiet.NameOfBuff()), ref MidAllowVenerationAfterIQ);
            changed |= ImGui.Checkbox(Loc.F("Spend {0} {1} on {2} if we need more {3} without buffs", Condition.Good.ToLocalizedString(), ConditionString, Skills.IntensiveSynthesis.NameOfAction(), ProgressString), ref MidAllowIntensiveUnbuffed);
            changed |= ImGui.Checkbox(Loc.F("Spend {0} {1} on {2} if we need more {3} under {4}", Condition.Good.ToLocalizedString(), ConditionString, Skills.IntensiveSynthesis.NameOfAction(), ProgressString, Skills.Veneration.NameOfAction()), ref MidAllowIntensiveVeneration);
            changed |= ImGui.Checkbox(Loc.F("Spend {0} {1} on {2} if we need more {3} stacks", Condition.Good.ToLocalizedString(), ConditionString, Skills.PreciseTouch.NameOfAction(), Buffs.InnerQuiet.NameOfBuff()), ref MidAllowPrecise);
            changed |= ImGui.Checkbox(Loc.F("Consider {0} {1} {2} + {3} a good move for building {4} stacks", Condition.Sturdy.ToLocalizedString(), ConditionString, Skills.HeartAndSoul.NameOfAction(), Skills.PreciseTouch.NameOfAction(), Buffs.InnerQuiet.NameOfBuff()), ref MidAllowSturdyPreсise);
            changed |= ImGui.Checkbox(Loc.F("Consider {0} {1} {2} a good move for building {3} stacks (85% success, 10 {4})", Condition.Centered.ToLocalizedString(), ConditionString, Skills.HastyTouch.NameOfAction(), Buffs.InnerQuiet.NameOfBuff(), DurabilityString), ref MidAllowCenteredHasty);
            changed |= ImGui.Checkbox(Loc.F("Consider {0} {1} {2} a good move for building {3} stacks (50% success, 5 {4})", Condition.Sturdy.ToLocalizedString(), ConditionString, Skills.HastyTouch.NameOfAction(), Buffs.InnerQuiet.NameOfBuff(), DurabilityString), ref MidAllowSturdyHasty);
            changed |= ImGui.Checkbox(Loc.F("Consider {0} a good move under {1} {2} + {3} + {4}, assuming we have enough {5}", Skills.PreparatoryTouch.NameOfAction(), Condition.Good.ToLocalizedString(), ConditionString, Buffs.Innovation.NameOfBuff(), Buffs.GreatStrides.NameOfBuff(), DurabilityString), ref MidAllowGoodPrep);
            changed |= ImGui.Checkbox(Loc.F("Consider {0} a good move under {1} {2} + {3}, assuming we have enough {4}", Skills.PreparatoryTouch.NameOfAction(), Condition.Sturdy.ToLocalizedString(), ConditionString, Buffs.Innovation.NameOfBuff(), DurabilityString), ref MidAllowSturdyPrep);
            changed |= ImGui.Checkbox(Loc.F("Use {0} before {1} + {2} combos", Skills.GreatStrides.NameOfAction(), Skills.Innovation.NameOfAction(), QualityString), ref MidGSBeforeInno);
            changed |= ImGui.Checkbox(Loc.F("Finish {0} before starting {1} phase", ProgressString, QualityString), ref MidFinishProgressBeforeQuality);
            changed |= ImGui.Checkbox(Loc.F("{0} on {1} {2} if we would otherwise use {3} on {4} {5}", Skills.Observe.NameOfAction(), Condition.GoodOmen.ToLocalizedString(), ConditionString, Skills.TricksOfTrade.NameOfAction(), Condition.Good.ToLocalizedString(), ConditionString), ref MidObserveGoodOmenForTricks);
			changed |= ImGui.Checkbox(Loc.F("Allow {0} to be used if expert solver is stuck. Disabling may interrupt AFK crafting, but is safer for semi-afk", Skills.RapidSynthesis.NameOfAction()), ref RapidSynthYoloAllowed);
        }
        ImGui.Unindent();
        changed |= ImGui.Checkbox(Loc.T("Max out Ishgard Restoration recipes instead of just hitting max breakpoint"), ref MaxIshgardRecipes);
        ImGuiComponents.HelpMarker(Loc.T("This will try to maximise quality to earn more Skyward points."));
        changed |= ImGui.Checkbox(Loc.F("Finisher: use {0} to try baiting {1} {2} for {3}", Skills.CarefulObservation.NameOfAction(), Condition.Good.ToLocalizedString(), ConditionString, Skills.ByregotsBlessing.NameOfAction()), ref FinisherBaitGoodByregot);
        changed |= ImGui.Checkbox(Loc.F("Emergency: use {0} to try baiting {1} {2} for {3} if really low on CP", Skills.CarefulObservation.NameOfAction(), Condition.Good.ToLocalizedString(), ConditionString, Skills.TricksOfTrade.NameOfAction()), ref EmergencyCPBaitGood);
        changed |= ImGui.Checkbox(Loc.F("Use {0} in Cosmic Exploration", Skills.MaterialMiracle.NameOfAction()), ref UseMaterialMiracle);
		ImGui.PushItemWidth(250);
		changed |= ImGui.SliderInt(Loc.F("Minimum steps to execute before trying {0}###MinimumStepsBeforeMiracle", Skills.MaterialMiracle.NameOfAction()), ref MinimumStepsBeforeMiracle, 0, 20);
        if (ImGuiEx.ButtonCtrl(Loc.T("Reset Expert Solver Settings To Default")))
        {
            P.Config.ExpertSolverConfig = new();
            changed |= true;
        }
        return changed;
    }
}
