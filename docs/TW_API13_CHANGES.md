# Artisan Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/PunishXIV/Artisan> (remote `upstream`, default branch `main`). The fork is <https://github.com/EnderWolf50/Artisan> (remote `origin`).
- Base: `feff539be66dcd68c33ad139a9a44968d4de476d` ("Merge pull request #233 from aldros-ffxi/feat/sturdy-daring-touch-fix", 2025-12-18). No tag. At this commit `Artisan/Artisan.json` declares `DalamudApiLevel` 13, `Artisan/Artisan.csproj` targets `net9.0-windows` with `DalamudPackager` 13.1.0 and `Version` 4.0.4.8.
- Evidence: the next first-parent upstream commit, `9af5d3ae11e81e4468d25a6ddc49efd9a0e14c3f` ("7.4", 2025-12-18), is the move off API 13. It raises `DalamudApiLevel` in `Artisan/Artisan.json` from 13 to 14, adds `net10.0-windows7.0` as the target framework, moves ECommons from 3.0.1.22 to 3.1.0.2 and PunishLib to `4d1cd3d`, replaces `Artisan/raphael-cli.bin`, and renames API 14 members (`Svc.Objects.LocalPlayer`, `IStatus`, `EvaluatedString`). It leaves `DalamudPackager` at 13.1.0, which upstream kept through API 15, so the packager version does not mark the transition.
- Submodules at the base: `OtterGui` `995e6a180cc30c96c780c1c1b9e18aad1cf47624` (with `OtterGui/OtterGuiInternal` `49631aab5c267953f9d442546488ea3bfdf52fa7`), `PunishLib` `16a93f6cf81aa42ed8bbe88297a5e10d2fee6c3d`, `raphael-rs` `87bacc90e9273e0081546dc6a29c81fd42a98aca`. All are reachable on their upstream hosts.
- Other remotes compared: `reference`, <https://github.com/cycleapple/Artisan> branch `api13-tw`, a Traditional Chinese fork whose merge base with upstream is `e4a0ddaf297e2385339a41f941bee0ff90e13ff6` ("Oh Raphael my beloved", 2025-12-13). The base differs from it only by PR #233 (`Artisan/CraftingLogic/Solvers/ExpertSolver.cs`). The reference fork is a source of Taiwan fixes, not the base.

## Changes

- Localize simulator progress, quality and durability hover text and the Veyn simulator's manual-action control and status using the `tw` catalog and game sheets. The opening and drawing calls share the manual-action popup's ID.
- Translation breakage fix (2026-12-01, item 9): generated FC workshop part/phase lists (`FCWorkshops/FCWorkshopUI.cs`) and Grand Company supply lists (`UI/RecipeWindowUI.cs`) are saved and exported with their upstream English names; `CraftingListFunctions.DisplayName` translates matching generated names at draw sites (`UI/ListEditor.cs`, `UI/ProcessingWindow.cs`) under `tw`.
- Traditional Chinese kept-English decisions and World glossary (2026-12-01): replaced `Endurance` (`連續製作`), `Expert Recipe Solver` (`高難度配方求解器`), `Expert Solver` (`高難度求解器`), `Progress Only Solver` (`僅進度求解器`), `Raphael Recipe Solver` (`Raphael 配方求解器`), `Standard Recipe Solver` (`標準配方求解器`) and `World` (`伺服器`) in `Artisan/Localization/zh-TW.json`; wrapped the `Endurance` tab/heading (`PluginUI.cs`) and solver display names at draw sites (`RecipeConfig.cs`, `CraftingWindow.cs`, `SimulatorUI.cs`, `SimulatorUIVeynVersion.cs`) while keeping stored/compared solver `Desc.Name` values English.

- The Veyn simulator's Manual button uses `Loc.Label("Manual...")`, so its English label and ID are upstream's again; under `tw` each manual action menu item gets `###<Skill>` as its ID.

- `Artisan/GameInterop/Crafting.cs`: `BuildStepState` sets `ExpedienceLeft` from whether the Expedience status is present instead of from its `Param`. The reference fork reports that the Taiwan client can show Expedience with `Param` 0, which kept the solver from recommending Daring Touch. Only `ExpedienceLeft > 0` is ever tested and the simulator itself sets it to 1 or 0, so other clients behave as before. Ported from the reference's `e432692`, that line only.
- `Artisan/QuestSync/QuestList.cs` (`ab66714`): `GetSayQuestString` gains a `TraditionalChinese` case for each of its nine quests, so the say-quest helper offers a phrase on the Taiwan client instead of nothing. Each phrase is the one the quest's Taiwan text tells the player to type (`在「說話」頻道下輸入「…」`, row 24 or 25 of the quest sheet in `.local/tw_strings.tsv`): 2295 有咕波果哦, 3909 啦哩吼, 4700 夢想加倍, 1497 乘風而起, 3104 大鯰魚保佑, 1515 翱翔天際, 1507 展翅高飛, 1501 不屈之翼, 1568 追夢無限. Neither the reference fork nor the Simplified Chinese fork MeowZWR/Artisan (branch `cn`) has these.
- `Artisan/IPC/IPC.cs`, `Artisan/CraftingLogic/RecipeConfig.cs`, `Artisan/CraftingLogic/CraftingProcessor.cs`, `Artisan/GameInterop/Crafting.cs`, `Artisan/CraftingLogic/Solvers/RaphaelSolver.cs`: the `Artisan.ChangeSolver` and `Artisan.SetTempSolverBackToNormal` IPC from upstream `ec34db6` (2025-12-26, after the base). ICE 1.0.0.7 (the `api13-latest` branch of `Ices-Cosmic-Exploration`) sets each recipe's solver through them, and without them every cosmic recipe falls back to Artisan's own choice, which never picks Raphael. `RecipeConfig` gains the unsaved `TempSolverType` and `TempSolverFlavour`, and solver selection, Raphael generation at craft start and the Raphael dropdown read `CurrentSolverType`. Two later upstream fixes are included: `ChangeSolver` stores a newly created config, and solver selection reads `CurrentSolverFlavour`, as upstream main does. `SetTempSolverBackToNormal` is upstream main's. The expert and Material Miracle `Change*` IPC are left to the next entry.
- `Artisan/GameInterop/Crafting.cs`: `TransitionFromExiting` raises `CraftFinished` only while `CurRecipe` is set, from upstream `a66ca02` (2025-12-21, after the base), that line only. `TransitionFromWaitFinish` clears `CurRecipe` at once but clears `CurCraft` through a task 200 ms later on Artisan's task manager, so leaving the crafting log before that task runs, or after the queue was cleared, reached `CurRecipe!.Value` with a null recipe and threw `InvalidOperationException` on every frame of the exit, skipping the rest of the cleanup. Seen in game on 2026-11-30 two seconds after an Endurance run finished a cosmic recipe.
- `Artisan/IPC/IPC.cs`, `Artisan/CraftingLogic/RecipeConfig.cs`: the `Artisan.ChangeFood`, `ChangePotion`, `ChangeManual`, and `ChangeSquadronManual` IPC and their `SetTemp*BackToNormal` resets, from upstream `c95b319` (2026-02-23). `RecipeConfig` gains unsaved temporary consumables, and `RequiredFood`, `RequiredPotion`, `RequiredManual`, `RequiredSquadronManual`, their HQ flags, and the display names prefer them, as upstream main does. `ConsumableChecker` reads only those getters, so a temporary value is what Artisan uses. ICE 1.0.0.7 sets a mission's consumables through them; its `API13` build shows those settings once `Artisan.ChangeFood` is registered. The expert and Material Miracle IPC that ICE also calls are not taken: they need upstream's expert solver profiles, which the base lacks, and ICE sends only their resets unless a mission sets a count.
- Traditional Chinese (Taiwan) interface localization: added `Artisan/Loc.cs`, embedded `Artisan/Localization/zh-TW.json` (961 catalog entries) in `Artisan/Artisan.csproj`, recorded the string audit in `docs/zh-TW-inventory.tsv`, wired `Loc.Init`/`Loc.Dispose` in `Artisan/Artisan.cs`, and wrapped player-facing UI, context menu, command help, simulator, solver, notification, toast, and chat strings across 44 plugin source files with `Loc.T`/`Loc.F` (active only when Dalamud's `UiLanguage == "tw"`, falling back to English otherwise; `Simulator.ToOutputString` translates `[Description]` values via `Loc.T`, and `CraftingListContextMenu.cs` matches `ListEditor` by type and `###{ID}` suffix so list refreshes work across localized window titles). Kept solver names, macro raw-editor tokens, cache keys, addon/agent IDs, and submodules untouched; hard-coded `Punchline` and `Description` in `Artisan/Artisan.json`.
- `Artisan/Configuration.cs`: `Load` returns the default configuration at once when `Artisan.json` does not exist yet, instead of letting `File.ReadAllText` throw and logging `Failed to load config` as an error on the first start in a new Dalamud profile. The result is the same default configuration, saved on the first `Save`. Upstream main still reads the file unguarded; reported upstream.

Taiwan fixes taken back out:

- `96aa37f`, reverted by `34b22aa` on 2026-11-29 until the problem shows in game. The FC workshop helper in `Artisan/UI/RecipeWindowUI.cs` (`SubmarinePartsMenu`) takes the part type from the text after the last ASCII `:`, but Taiwan part type names contain a full-width colon themselves (`CompanyCraftType` row 3 is 飛空艇：船體). The commit matched the longest part type name the node text ends with, on the Taiwan client only. Neither Chinese fork changes this split.

Reference fork changes not taken:

- Interface translation (`9711149`, `0adbbc1`, `4d94045`, `ca3445e`, `ebb413f`, `2840c78`), and `6d6abd5`, which only repairs list-editor lookups that the translated window titles broke.
- Version bumps in `Artisan/Artisan.csproj` and `Artisan/Artisan.json`, the README note, and the `Artisan/Extensions.cs` rewrite from C# extension blocks to classic extension methods in `9711149`. The base builds unchanged with the .NET SDK on this machine.
- `4c90707` (`BaseId` to `DataId` in `Artisan/Autocraft/RepairManager.cs` and `Artisan/QuestSync/QuestList.cs`): the Taiwan `Dalamud.dll` has `IGameObject.BaseId`, and its `DataId` is marked obsolete with "Renamed to BaseId", so the base compiles and binds as it is.
- Behaviour changes and features: `a5ba2e7` (null guard in hotbar glow), `0d05805` (crafting list enumeration snapshot), the rest of `e432692` (skip stale recommendations; its null guard on craft finish matches upstream `a66ca02`, taken above), `c8dac53`, `a5e50bd` and `d020c08` (crafting list material totals and inventory hint), `6825eee` (Raphael auto-switch for cosmic recipes), `b59a040` (Raphael generation lifecycle and IPC), `348d3ab` (cosmic recipe selection and IPC), `13eaa83` (temporary per-recipe settings IPC), `fdf0e35` (nearby-player macro delay option), `68fc306` (cosmic collectable quality thresholds), `00cfbe6` (Raphael `--custom-recipe` instead of `--recipe-id`), and `5e15993` (cosmic selection gate and IPC).
- `00cfbe6` gives a region or version mismatch in Raphael's recipe database as its reason. The bundled `Artisan/raphael-cli.bin` reports `raphael-cli 0.2.2` and knows recipe 36766, which raphael-rs added with its patch 7.35 data (`9992fa2`), and not recipe 6298, added with 7.4 data. Every Taiwan `Recipe` row with a result (13074 rows) matched that 7.35 data field for field, with none missing. Of the 800 `RecipeLevelTable` rows, all matched except row 0, which Raphael stores as zeros and no recipe uses. The comparison read the Taiwan sqpack through the Taiwan `Lumina.dll`. The database therefore fits the Taiwan client, and the cosmic-scaling part of that change applies to every client.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`, which overrides the `$(appdata)\XIVLauncher\addon\Hooks\dev\` default in `Artisan/Artisan.csproj` and in the `OtterGui` and `PunishLib` projects.

Build command, run from the repository root after `git -c url.https://github.com/.insteadOf=git@github.com: submodule update --init --recursive`:

```bash
dotnet restore Artisan/Artisan.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build Artisan/Artisan.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-30, commit `3337d09`, through `scripts/build_plugins.py` in the home repo. The commit that updates this record changes documentation only, so its source is identical to that commit.

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 4.0.4.8 in the DLL. The published manifest says 4.0.4.802 (Taiwan patch 2; see the home repo's `AGENTS.md`, Registry).
- Package: `.local/packages/Artisan/latest.zip` in the home repo, the build's `Artisan/bin/Release/Artisan/latest.zip` with that manifest version.
- `latest.zip` SHA-256: `e7551ccda66347726fde9cd8866b63955a844dcc1f9e52e37e489fd2517c223f`.

The reference fork ships `Version` 4.0.4.28 at its `api13-tw` tip, so a client with that build installed sees 4.0.4.802 as newer.

Signature scan against the Taiwan `ffxiv_dx11.exe` (`scripts/sigscan.py` in the home repo): 6 patterns, 5 match once each (`Artisan/GameInterop/Crafting.cs`, `Artisan/GameInterop/PreCrafting.cs` three, `Artisan/RawInformation/Character/CharacterInfo.cs`). The one without a match, `StaticRetainerContainer` in `Artisan/Tasks/TaskSelectRetainer.cs`, is never scanned: the `SeAddressBase` constructor returns before calling `GetStaticAddressFromSig`.

## Runtime verification

- With Dalamud language `tw`, open Simulator and inspect a crafting step tooltip. Select the Veyn simulator, open Manual, and verify the action popup opens with Taiwan game names, that an available action can be selected, and that the status and condition use Chinese. Check the same controls after switching Dalamud to English.
- Kept-English decisions: with Dalamud language `tw`, check the Endurance tab (`連續製作`), solver dropdowns in Recipe Config and Simulator (`標準配方求解器`, `高難度配方求解器`, `僅進度求解器`, `Raphael 配方求解器`), Crafting Window `Using ...` readout, and Ingredient Table `伺服器` headers; verify solver selection/IPC still matches and English returns when switching language.
- Breakage fix: with Dalamud language `tw`, generate an FC workshop part/phase list and a GC supply list, verify they display Chinese names in the list selector, list editor header, copy combo and processing window, verify exported clipboard JSON carries the English list name, and switch to English to confirm the names show in English.

Confirmed in game: none.

Pending in the Taiwan client:

- The plugin loads and constructs its hooks.
- After Hasty Touch grants Expedience, the solver recommends Daring Touch.
- Plugin-defined offsets: `RecipeNoteIngredientEntry`, `RecipeNoteRecipeEntry`, `RecipeNoteRecipeData` and `CraftingEventHandler` in `Artisan/GameInterop/CSExt.cs`, and the `recipeNoteAgent + 0x398` item read in `Artisan/ContextMenus/CraftingListContextMenu.cs`. They are unchanged from the reference fork's base, which the reference fork runs on the Taiwan client, and the reference fork changed none of them.
- The FC workshop helper's "Create crafting list for this phase" button on a multi-part project (an airship or submersible). With the upstream split it may not find the part; if so, reapply `96aa37f`.
- The say-quest helper offers the Taiwan phrase, and saying it advances each of the nine quests.
- Raphael solutions, crafting lists, retainer restocking and repair.
- ICE 1.0.0.7's IPC probe shows `Artisan.ChangeSolver`, `Artisan.SetTempSolverBackToNormal`, and the eight consumable gates as `Ok`, a cosmic recipe ICE assigns to Raphael crafts with a Raphael solution, and the food and potion ICE sets for a mission are the ones Artisan uses.
- With Dalamud language set to `tw`, open `/artisan` and verify tabs (Overview, Settings, Endurance, Macros, Raphael Cache, Recipe Assigner, Crafting Lists, List Builder, FC Workshops, Simulator), List Editor / Ingredient Table, Macro Editor, Recipe Window mini-menu, context menus, Crafting Window, toasts, and `/artisan` chat output display in Traditional Chinese (and adding an item to an open List Editor via context menu still refreshes the list); then switch Dalamud to English and verify the interface reverts to English.

## Rebase policy

Do not fast-forward `api13` across `9af5d3a` ("7.4"); the base is its first parent, so no newer first-parent upstream revision stays on API 13. Review and cherry-pick later upstream fixes individually, only once they build against the Taiwan Dalamud and their signatures match the Taiwan `ffxiv_dx11.exe`. Before cherry-picking, check `DalamudApiLevel` in `Artisan/Artisan.json`, not `DalamudPackager`. Keep the base above when rebuilding or distributing this branch.
