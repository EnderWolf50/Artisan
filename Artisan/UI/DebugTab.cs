using Artisan.Autocraft;
using Artisan.CraftingLists;
using Artisan.CraftingLogic;
using Artisan.CraftingLogic.Solvers;
using Artisan.GameInterop;
using Artisan.GameInterop.CSExt;
using Artisan.IPC;
using Artisan.RawInformation;
using Artisan.RawInformation.Character;
using Dalamud.Interface.Utility.Raii;
using ECommons;
using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.GameHelpers;
using ECommons.ImGuiMethods;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.Game.InstanceContent;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using FFXIVClientStructs.FFXIV.Client.Game.WKS;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Dalamud.Bindings.ImGui;
using Lumina;
using Lumina.Excel.Sheets;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using static ECommons.GenericHelpers;
using RepairManager = Artisan.Autocraft.RepairManager;

namespace Artisan.UI
{
    internal unsafe class DebugTab
    {
        internal static int offset = 0;
        internal static int SelRecId = 0;
        internal static bool Debug = false;
        public static int DebugValue = 1;
        static int NQMats, HQMats = 0;

        internal static void Draw()
        {
            try
            {
                ImGui.Checkbox(Loc.T("Debug logging"), ref Debug);
                if (ImGui.CollapsingHeader(Loc.T("Crafter's food")))
                {
                    foreach (var x in ConsumableChecker.GetFood())
                    {
                        ImGuiEx.Text($"{x.Id}: {x.Name}");
                    }
                }
                if (ImGui.CollapsingHeader(Loc.T("Crafter's food in inventory")))
                {
                    foreach (var x in ConsumableChecker.GetFood(true))
                    {
                        if (ImGui.Selectable($"{x.Id}: {x.Name}"))
                        {
                            ConsumableChecker.UseItem(x.Id);
                        }
                    }
                }
                if (ImGui.CollapsingHeader(Loc.T("Crafter's HQ food in inventory")))
                {
                    foreach (var x in ConsumableChecker.GetFood(true, true))
                    {
                        if (ImGui.Selectable($"{x.Id}: {x.Name}"))
                        {
                            ConsumableChecker.UseItem(x.Id, true);
                        }
                    }
                }
                if (ImGui.CollapsingHeader(Loc.T("Crafter's pots")))
                {
                    foreach (var x in ConsumableChecker.GetPots())
                    {
                        ImGuiEx.Text($"{x.Id}: {x.Name}");
                    }
                }
                if (ImGui.CollapsingHeader(Loc.T("Crafter's pots in inventory")))
                {
                    foreach (var x in ConsumableChecker.GetPots(true))
                    {
                        if (ImGui.Selectable($"{x.Id}: {x.Name}"))
                        {
                            ConsumableChecker.UseItem(x.Id);
                        }
                    }
                }
                if (ImGui.CollapsingHeader(Loc.T("Crafter's HQ pots in inventory")))
                {
                    foreach (var x in ConsumableChecker.GetPots(true, true))
                    {
                        if (ImGui.Selectable($"{x.Id}: {x.Name}"))
                        {
                            ConsumableChecker.UseItem(x.Id, true);
                        }
                    }
                }
                if (ImGui.CollapsingHeader(Loc.T("Manuals")))
                {
                    foreach (var x in ConsumableChecker.GetManuals())
                    {
                        ImGuiEx.Text($"{x.Id}: {x.Name}");
                    }
                }
                if (ImGui.CollapsingHeader(Loc.T("Manuals in inventory")))
                {
                    foreach (var x in ConsumableChecker.GetManuals(true))
                    {
                        if (ImGui.Selectable($"{x.Id}: {x.Name}"))
                        {
                            ConsumableChecker.UseItem(x.Id);
                        }
                    }
                }
                if (ImGui.CollapsingHeader(Loc.T("Squadron Manuals")))
                {
                    foreach (var x in ConsumableChecker.GetSquadronManuals())
                    {
                        ImGuiEx.Text($"{x.Id}: {x.Name}");
                    }
                }
                if (ImGui.CollapsingHeader(Loc.T("SquadronManuals in inventory")))
                {
                    foreach (var x in ConsumableChecker.GetSquadronManuals(true))
                    {
                        if (ImGui.Selectable($"{x.Id}: {x.Name}"))
                        {
                            ConsumableChecker.UseItem(x.Id);
                        }
                    }
                }
                if (ImGui.CollapsingHeader(Loc.T("Recipe Configs")))
                {
                    if (ImGui.Button(Loc.T("Clear (Hold Ctrl)")) && ImGui.GetIO().KeyCtrl)
                    {
                        P.Config.RecipeConfigs.Clear();
                        P.Config.Save();
                    }
                    ImGui.BeginTable("DebugeRcipeConfigs", 9);
                    ImGui.TableHeader("DebugRecipeConfigs");
                    ImGui.TableNextColumn();
                    ImGui.Text(Loc.T("Item"));
                    ImGui.TableNextColumn();
                    ImGui.Text("requiredFood");
                    ImGui.TableNextColumn();
                    ImGui.Text(Loc.T("HQ?"));
                    ImGui.TableNextColumn();
                    ImGui.Text("requiredPotion");
                    ImGui.TableNextColumn();
                    ImGui.Text(Loc.T("HQ?"));
                    ImGui.TableNextColumn();
                    ImGui.Text("requiredManual");
                    ImGui.TableNextColumn();
                    ImGui.Text("requiredSquadronManual");
                    ImGui.TableNextColumn();
                    ImGui.Text("SolverType");
                    ImGui.TableNextColumn();
                    ImGui.Text("SolverFlavour");

                    foreach (var (k, v) in P.Config.RecipeConfigs)
                    {
                        ImGui.TableNextRow();
                        var recipe = LuminaSheets.RecipeSheet[k];
                        ImGui.TableNextColumn();
                        ImGui.Text(recipe.ItemResult.Value.Name.ToDalamudString().ToString());
                        ImGui.TableNextColumn();
                        ImGui.Text($"{v.requiredFood}");
                        ImGui.TableNextColumn();
                        ImGui.Text($"{v.requiredFoodHQ}");
                        ImGui.TableNextColumn();
                        ImGui.Text($"{v.requiredPotion}");
                        ImGui.TableNextColumn();
                        ImGui.Text($"{v.requiredPotionHQ}");
                        ImGui.TableNextColumn();
                        ImGui.Text($"{v.requiredManual}");
                        ImGui.TableNextColumn();
                        ImGui.Text($"{v.requiredSquadronManual}");
                        ImGui.TableNextColumn();
                        ImGui.Text($"{v.SolverType.Split('.').Last()}");
                        ImGui.TableNextColumn();
                        ImGui.Text($"{v.SolverFlavour}");
                    }
                    ImGui.EndTable();
                }
                if (ImGui.CollapsingHeader(Loc.T("Base Stats")))
                {
                    ImGui.Text($"{CharacterStats.GetCurrentStats()}");
                }

                if (ImGui.CollapsingHeader(Loc.T("Crafting Stats")) && Crafting.CurCraft != null && Crafting.CurStep != null)
                {
                    ImGui.Text(Loc.F("Control: {0}", Crafting.CurCraft.StatControl));
                    ImGui.Text(Loc.F("Craftsmanship: {0}", Crafting.CurCraft.StatCraftsmanship));
                    ImGui.Text(Loc.F("Current Durability: {0}", Crafting.CurStep.Durability));
                    ImGui.Text(Loc.F("Max Durability: {0}", Crafting.CurCraft.CraftDurability));
                    ImGui.Text(Loc.F("Current Progress: {0}", Crafting.CurStep.Progress));
                    ImGui.Text(Loc.F("Max Progress: {0}", Crafting.CurCraft.CraftProgress));
                    ImGui.Text(Loc.F("Current Quality: {0}", Crafting.CurStep.Quality));
                    ImGui.Text(Loc.F("Max Quality: {0}", Crafting.CurCraft.CraftQualityMax));
                    ImGui.Text(Loc.F("Quality Percent: {0}", Calculations.GetHQChance(Crafting.CurStep.Quality * 100.0 / Crafting.CurCraft.CraftQualityMax)));
                    ImGui.Text(Loc.F("Item name: {0}", Crafting.CurRecipe?.ItemResult.Value.Name.ToDalamudString()));
                    ImGui.Text(Loc.F("Current Condition: {0}", Crafting.CurStep.Condition));
                    ImGui.Text(Loc.F("Current Step: {0}", Crafting.CurStep.Index));
                    ImGui.Text(Loc.F("Quick Synth: {0} / {1}", Crafting.QuickSynthState.Cur, Crafting.QuickSynthState.Max));
                    ImGui.Text(Loc.F("GS+ByregotCombo: {0}", StandardSolver.GreatStridesByregotCombo(Crafting.CurCraft, Crafting.CurStep)));
                    ImGui.Text(Loc.F("Base Quality: {0}", Simulator.BaseQuality(Crafting.CurCraft)));
                    ImGui.Text(Loc.F("Base Progress: {0}", Simulator.BaseProgress(Crafting.CurCraft)));
                    ImGui.Text(Loc.F("Predicted Quality: {0}", StandardSolver.CalculateNewQuality(Crafting.CurCraft, Crafting.CurStep, CraftingProcessor.NextRec.Action)));
                    ImGui.Text(Loc.F("Predicted Progress: {0}", StandardSolver.CalculateNewProgress(Crafting.CurCraft, Crafting.CurStep, CraftingProcessor.NextRec.Action)));
                    ImGui.Text(Loc.F("Collectibility Low: {0}", Crafting.CurCraft.CraftQualityMin1));
                    ImGui.Text(Loc.F("Collectibility Mid: {0}", Crafting.CurCraft.CraftQualityMin2));
                    ImGui.Text(Loc.F("Collectibility High: {0}", Crafting.CurCraft.CraftQualityMin3));
                    ImGui.Text(Loc.F("Crafting State: {0}", Crafting.CurState));
                    ImGui.Text(Loc.F("Can Finish: {0}", StandardSolver.CanFinishCraft(Crafting.CurCraft, Crafting.CurStep, CraftingProcessor.NextRec.Action)));
                    ImGui.Text(Loc.F("Current Rec: {0}", CraftingProcessor.NextRec.Action.NameOfAction()));
                    ImGui.Text(Loc.F("Previous Action: {0}", Crafting.CurStep.PrevComboAction.NameOfAction()));
                    ImGui.Text(Loc.F("Can insta delicate: {0}", Crafting.CurStep.Index == 1 && StandardSolver.CanFinishCraft(Crafting.CurCraft, Crafting.CurStep, Skills.DelicateSynthesis) && StandardSolver.CalculateNewQuality(Crafting.CurCraft, Crafting.CurStep, Skills.DelicateSynthesis) >= Crafting.CurCraft.CraftQualityMin3));
                    ImGui.Text(Loc.F("Flags: {0}", Crafting.CurCraft.ConditionFlags));
                    ImGui.Text(Loc.F("Material Miracle Charges: {0}", Crafting.CurStep.MaterialMiracleCharges));
                }

                if (ImGui.CollapsingHeader(Loc.T("Spiritbonds")))
                {
                    ImGui.Text(Loc.F("Weapon Spiritbond: {0}", Spiritbond.Weapon));
                    ImGui.Text(Loc.F("Off-hand Spiritbond: {0}", Spiritbond.Offhand));
                    ImGui.Text(Loc.F("Helm Spiritbond: {0}", Spiritbond.Helm));
                    ImGui.Text(Loc.F("Body Spiritbond: {0}", Spiritbond.Body));
                    ImGui.Text(Loc.F("Hands Spiritbond: {0}", Spiritbond.Hands));
                    ImGui.Text(Loc.F("Legs Spiritbond: {0}", Spiritbond.Legs));
                    ImGui.Text(Loc.F("Feet Spiritbond: {0}", Spiritbond.Feet));
                    ImGui.Text(Loc.F("Earring Spiritbond: {0}", Spiritbond.Earring));
                    ImGui.Text(Loc.F("Neck Spiritbond: {0}", Spiritbond.Neck));
                    ImGui.Text(Loc.F("Wrist Spiritbond: {0}", Spiritbond.Wrist));
                    ImGui.Text(Loc.F("Ring 1 Spiritbond: {0}", Spiritbond.Ring1));
                    ImGui.Text(Loc.F("Ring 2 Spiritbond: {0}", Spiritbond.Ring2));

                    ImGui.Text(Loc.F("Spiritbond Ready Any: {0}", Spiritbond.IsSpiritbondReadyAny()));

                }

                if (ImGui.CollapsingHeader(Loc.T("Quests")))
                {
                    QuestManager* qm = QuestManager.Instance();
                    foreach (var quest in qm->DailyQuests)
                    {
                        ImGui.TextWrapped(Loc.F("Quest ID: {0}, Sequence: {1}, Name: {2}, Flags: {3}", quest.QuestId, QuestManager.GetQuestSequence(quest.QuestId), quest.QuestId.NameOfQuest(), quest.Flags));
                    }

                }

                if (ImGui.CollapsingHeader("IPC"))
                {
                    ImGui.Text(Loc.F("AutoRetainer: {0}", AutoRetainerIPC.IsEnabled()));
                    if (ImGui.Button(Loc.T("Suppress")))
                    {
                        AutoRetainerIPC.Suppress();
                    }
                    if (ImGui.Button(Loc.T("Unsuppress")))
                    {
                        AutoRetainerIPC.Unsuppress();
                    }

                    ImGui.Text(Loc.F("Endurance IPC: {0}", Svc.PluginInterface.GetIpcSubscriber<bool>("Artisan.GetEnduranceStatus").InvokeFunc()));
                    ImGui.Text(Loc.F("List IPC: {0}", Svc.PluginInterface.GetIpcSubscriber<bool>("Artisan.IsListRunning").InvokeFunc()));
                    if (ImGui.Button(Loc.T("Enable")))
                    {
                        Svc.PluginInterface.GetIpcSubscriber<bool, object>("Artisan.SetEnduranceStatus").InvokeAction(true);
                    }
                    if (ImGui.Button(Loc.T("Disable")))
                    {
                        Svc.PluginInterface.GetIpcSubscriber<bool, object>("Artisan.SetEnduranceStatus").InvokeAction(false);
                    }

                    if (ImGui.Button(Loc.T("Send Stop Request (true)")))
                    {
                        Svc.PluginInterface.GetIpcSubscriber<bool, object>("Artisan.SetStopRequest").InvokeAction(true);
                    }

                    if (ImGui.Button(Loc.T("Send Stop Request (false)")))
                    {
                        Svc.PluginInterface.GetIpcSubscriber<bool, object>("Artisan.SetStopRequest").InvokeAction(false);
                    }

                    if (ImGui.Button(Loc.T("Stop Navmesh")))
                    {
                        Svc.PluginInterface.GetIpcSubscriber<object>("vnavmesh.Stop").InvokeAction();
                    }

                    ImGui.Text(Loc.F("ATools Installed: {0}", RetainerInfo.AToolsInstalled));
                    ImGui.Text(Loc.F("ATools Enabled: {0}", RetainerInfo.AToolsEnabled));
                    ImGui.Text(Loc.F("ATools Allowed: {0}", RetainerInfo.ATools));

                    if (ImGui.Button(Loc.T("Artisan Craft X")))
                    {
                        IPC.IPC.CraftX(Endurance.RecipeID, 1);
                    }
                    ImGui.Text(Loc.F("IPC Override: {0}", Endurance.IPCOverride));
                }

                if (ImGui.CollapsingHeader(Loc.T("Collectables")))
                {
                    foreach (var item in LuminaSheets.ItemSheet.Values.Where(x => x.IsCollectable).OrderBy(x => x.LevelItem.RowId))
                    {
                        if (Svc.Data.GetSubrowExcelSheet<CollectablesShopItem>().SelectMany(x => x).TryGetFirst(x => x.Item.RowId == item.RowId, out var collectibleSheetItem))
                        {
                            ImGui.Text($"{item.Name} - {collectibleSheetItem.CollectablesShopRewardScrip.Value.LowReward}");
                        }
                    }
                }

                if (ImGui.CollapsingHeader("RecipeNote"))
                {
                    var recipes = RecipeNoteRecipeData.Ptr();
                    if (recipes != null && recipes->Recipes != null)
                    {
                        if (recipes->SelectedIndex < recipes->RecipesCount)
                            DrawRecipeEntry(Loc.T("Selected"), recipes->Recipes + recipes->SelectedIndex);
                        for (int i = 0; i < recipes->RecipesCount; ++i)
                            DrawRecipeEntry(i.ToString(), recipes->Recipes + i);
                    }
                    else
                    {
                        ImGui.TextUnformatted(Loc.F("Null: {0:X}", (nint)recipes));
                    }
                }

                if (ImGui.CollapsingHeader(Loc.T("Gear")))
                {
                    ImGui.TextUnformatted(Loc.F("In-game stats: {0}/{1}/{2}/{3}", CharacterInfo.Craftsmanship, CharacterInfo.Control, CharacterInfo.MaxCP, CharacterInfo.FCCraftsmanshipbuff));
                    DrawEquippedGear();
                    foreach (ref var gs in RaptureGearsetModule.Instance()->Entries)
                        DrawGearset(ref gs);
                }

                if (ImGui.CollapsingHeader(Loc.T("Repairs")))
                {
                    if (ImGui.Button(Loc.T("Repair all")))
                    {
                        RepairManager.ProcessRepair();
                    }
                    ImGuiEx.Text(Loc.F("Gear condition: {0}", RepairManager.GetMinEquippedPercent()));

                    ImGui.Text(Loc.F("Can Repair: {0} {1}", (LuminaSheets.ItemSheet.ContainsKey((uint)DebugValue) ? LuminaSheets.ItemSheet[(uint)DebugValue].Name : ""), RepairManager.CanRepairItem((uint)DebugValue)));
                    ImGui.Text(Loc.F("Can Repair Any: {0}", RepairManager.CanRepairAny()));
                    ImGui.Text(Loc.F("Repair NPC Nearby: {0}", RepairManager.RepairNPCNearby(out _)));

                    if (ImGui.Button(Loc.T("Interact with RepairNPC")))
                    {
                        P.TM.Enqueue(() => RepairManager.InteractWithRepairNPC(), "RepairManagerDebug");
                    }

                    ImGui.Text(Loc.F("Repair Price: {0}", RepairManager.GetNPCRepairPrice()));

                }

                ImGui.Separator();

                ImGui.Text(Loc.F("Endurance Item: {0} {1}", Endurance.RecipeID, Endurance.RecipeName));
                if (ImGui.Button(Loc.T("Open Endurance Item")))
                {
                    CraftingListFunctions.OpenRecipeByID(Endurance.RecipeID);
                }
                if (ImGui.Button(Loc.T("Craft X IPC")))
                {
                    IPC.IPC.CraftX((ushort)DebugValue, 1);
                }

                ImGui.InputInt(Loc.T("Debug Value"), ref DebugValue);
                if (ImGui.Button(Loc.T("Open Recipe")))
                {
                    PreCrafting.TaskSelectRecipe(Svc.Data.GetExcelSheet<Recipe>().GetRow((uint)DebugValue));
                }

                ImGui.Text(Loc.F("Item Count? {0}", CraftingListUI.NumberOfIngredient((uint)DebugValue)));

                ImGui.Text(Loc.F("Completed Recipe? {0} {1}", ((uint)DebugValue).NameOfRecipe(), P.ri.HasRecipeCrafted((uint)DebugValue)));

                if (ImGui.Button(Loc.T("Open And Quick Synth")))
                {
                    Operations.QuickSynthItem(DebugValue);
                }
                if (ImGui.Button(Loc.T("Close Quick Synth Window")))
                {
                    Operations.CloseQuickSynthWindow();
                }
                if (ImGui.Button(Loc.T("Open Materia Window")))
                {
                    Spiritbond.OpenMateriaMenu();
                }
                if (ImGui.Button(Loc.T("Extract First Materia")))
                {
                    Spiritbond.ExtractFirstMateria();
                }

                if (ImGui.Button($"Pandora IPC"))
                {
                    var state = Svc.PluginInterface.GetIpcSubscriber<string, bool?>($"PandorasBox.GetFeatureEnabled").InvokeFunc("Auto-Fill Numeric Dialogs");
                    Svc.Log.Debug($"State of Auto-Fill Numeric Dialogs: {state}");
                    Svc.PluginInterface.GetIpcSubscriber<string, bool, object>($"PandorasBox.SetFeatureEnabled").InvokeAction("Auto-Fill Numeric Dialogs", !(state ?? false));
                    state = Svc.PluginInterface.GetIpcSubscriber<string, bool?>($"PandorasBox.GetFeatureEnabled").InvokeFunc("Auto-Fill Numeric Dialogs");
                    Svc.Log.Debug($"State of Auto-Fill Numeric Dialogs after setting: {state}");
                }

                ref var debugOverrideValue = ref Ref<int>.Get("dov", -1);
                ImGui.InputInt("dov", ref debugOverrideValue);
                if (ImGui.Button(Loc.T("Set Ingredients")))
                {
                    CraftingListFunctions.SetIngredients(debugOverride: debugOverrideValue == -1?null: (uint)debugOverrideValue);
                }

                if (TryGetAddonByName<AtkUnitBase>("RetainerHistory", out var addon))
                {
                    var list = addon->UldManager.SearchNodeById(10)->GetAsAtkComponentList();
                    ImGui.Text($"{list->ListLength}");
                }

            }
            catch (Exception e)
            {
                e.Log();
            }

            ImGui.Text($"{Crafting.CurState}");
            ImGui.Text($"{PreCrafting.Tasks.Count()}");
            ImGui.Text($"{P.TM.IsBusy}");
            ImGui.Text($"{CraftingListFunctions.CLTM.IsBusy}");
            if (ImGui.Button($"TeleportToGC"))
            {
                TeleportToGCTown();
            }

            Util.ShowStruct(WKSManager.Instance());
        }

        public unsafe static void TeleportToGCTown()
        {
            var gc = UIState.Instance()->PlayerState.GrandCompany;
            var aetheryte = gc switch
            {
                0 => 0u,
                1 => 8u,
                2 => 2u,
                3 => 9u,
                _ => 0u
            };
            var ticket = gc switch
            {
                0 => 0u,
                1 => 21069u,
                2 => 21070u,
                3 => 21071u,
                _ => 0u
            };
            if (InventoryManager.Instance()->GetInventoryItemCount(ticket) > 0)
                AgentInventoryContext.Instance()->UseItem(ticket);
            else
                Telepo.Instance()->Teleport(aetheryte, 0);
        }

        private static void DrawRecipeEntry(string tag, RecipeNoteRecipeEntry* e)
        {
            var recipe = Svc.Data.GetExcelSheet<Recipe>()?.GetRow(e->RecipeId);
            using var n = ImRaii.TreeNode($"{tag}: {e->RecipeId} '{recipe?.ItemResult.Value.Name.ToDalamudString()}'###{tag}");
            if (!n)
                return;

            int i = 0;
            foreach (ref var ing in e->IngredientsSpan)
            {
                if (ing.NumTotal != 0)
                {
                    var item = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Item>()?.GetRow(ing.ItemId);
                    using var n1 = ImRaii.TreeNode(Loc.F("Ingredient {0}: {1} '{2}' (ilvl={3}, hq={4}), max={5}, nq={6}/{7}, hq={8}/{9}###ingy{10}", i, ing.ItemId, item?.Name, item?.LevelItem.RowId, item?.CanBeHq, ing.NumTotal, ing.NumAssignedNQ, ing.NumAvailableNQ, ing.NumAssignedHQ, ing.NumAvailableHQ, ing.ItemId));
                    if (n1)
                    {
                        ImGui.InputInt(Loc.T("NQ Mats"), ref NQMats);
                        ImGui.InputInt(Loc.T("HQ Mats"), ref HQMats);

                        if (ImGui.Button(Loc.T("Set Specific")))
                        {
                            ing.SetSpecific(NQMats, HQMats);
                        }

                        if (ImGui.Button(Loc.T("Set Max HQ")))
                        {
                            ing.SetMaxHQ();
                        }
                        ImGui.SameLine();
                        if (ImGui.Button(Loc.T("Set Max NQ")))
                        {
                            ing.SetMaxNQ();
                        }
                    }
                }
                i++;
            }

            if (recipe != null)
            {
                var startingQuality = Calculations.GetStartingQuality(recipe.Value, e->GetAssignedHQIngredients());
                using var n2 = ImRaii.TreeNode(Loc.F("Starting quality: {0}/{1}", startingQuality, Calculations.RecipeMaxQuality(recipe.Value)), ImGuiTreeNodeFlags.Leaf);
            }

            Util.ShowObject(recipe.Value.RecipeLevelTable.Value);
        }

        private static void DrawEquippedGear()
        {
            using var nodeEquipped = ImRaii.TreeNode(Loc.T("Equipped gear"));
            if (!nodeEquipped)
                return;

            var stats = CharacterStats.GetBaseStatsEquipped();
            ImGui.TextUnformatted(Loc.F("Total stats: {0}/{1}/{2}/{3}/{4}", stats.Craftsmanship, stats.Control, stats.CP, stats.SplendorCosmic, stats.Specialist));

            var inventory = InventoryManager.Instance()->GetInventoryContainer(InventoryType.EquippedItems);
            if (inventory == null)
                return;

            for (int i = 0; i < inventory->Size; ++i)
            {
                var item = inventory->Items + i;
                var details = new ItemStats(item);
                if (details.Data == null)
                    continue;

                using var n = ImRaii.TreeNode(Loc.F("{0}: {1} '{2}' ({3}): crs={4}+{5}/{6}, ctrl={7}+{8}/{9}, cp={10}+{11}/{12}", i, item->ItemId, details.Data.Value.Name, item->Flags, details.Stats[0].Base, details.Stats[0].Melded, details.Stats[0].Max, details.Stats[1].Base, details.Stats[1].Melded, details.Stats[1].Max, details.Stats[2].Base, details.Stats[2].Melded, details.Stats[2].Max));
                if (n)
                {
                    ImGui.Text($"{details.Data.Value.LevelEquip} {details.Data.Value.Rarity}");
                    for (int j = 0; j < 5; ++j)
                    {
                        using var m = ImRaii.TreeNode(Loc.F("Materia {0}: {1} {2}", j, item->Materia[j], item->MateriaGrades[j]), ImGuiTreeNodeFlags.Leaf);
                    }
                }
            }
        }

        private static void DrawGearset(ref RaptureGearsetModule.GearsetEntry gs)
        {
            if (!gs.Flags.HasFlag(RaptureGearsetModule.GearsetFlag.Exists))
                return;

            fixed (byte* name = gs.Name)
            {
                using var nodeGearset = ImRaii.TreeNode(Loc.F("Gearset {0} '{1}' {2} ({3})", gs.Id, Dalamud.Memory.MemoryHelper.ReadString((nint)name, 48), (Job)gs.ClassJob, gs.Flags));
                if (!nodeGearset)
                    return;

                var stats = CharacterStats.GetBaseStatsGearset(ref gs);
                ImGui.TextUnformatted(Loc.F("Total stats: {0}/{1}/{2}/{3}/{4}", stats.Craftsmanship, stats.Control, stats.CP, stats.SplendorCosmic, stats.Specialist));

                for (int i = 0; i < gs.Items.Length; ++i)
                {
                    ref var item = ref gs.Items[i];
                    var details = new ItemStats((RaptureGearsetModule.GearsetItem*)Unsafe.AsPointer(ref item));
                    if (details.Data == null)
                        continue;

                    using var n = ImRaii.TreeNode(Loc.F("{0}: {1} '{2}' ({3}): crs={4}+{5}/{6}, ctrl={7}+{8}/{9}, cp={10}+{11}/{12}", i, item.ItemId, details.Data.Value.Name, item.Flags, details.Stats[0].Base, details.Stats[0].Melded, details.Stats[0].Max, details.Stats[1].Base, details.Stats[1].Melded, details.Stats[1].Max, details.Stats[2].Base, details.Stats[2].Melded, details.Stats[2].Max));
                    if (n)
                    {
                        for (int j = 0; j < 5; ++j)
                        {
                            using var m = ImRaii.TreeNode(Loc.F("Materia {0}: {1} {2}", j, item.Materia[j], item.MateriaGrades[j]), ImGuiTreeNodeFlags.Leaf);
                        }
                    }
                }
            }
        }

        public class Item
        {
            public uint Key { get; set; }
            public string Name { get; set; } = "";
            public ushort CraftingTime { get; set; }
            public uint UIIndex { get; set; }
        }
    }
}
