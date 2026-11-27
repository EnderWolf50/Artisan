# Artisan Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/PunishXIV/Artisan> (remote `upstream`, default branch `main`). The fork is <https://github.com/EnderWolf50/Artisan> (remote `origin`).
- Base: `feff539be66dcd68c33ad139a9a44968d4de476d` ("Merge pull request #233 from aldros-ffxi/feat/sturdy-daring-touch-fix", 2025-12-18). No tag. At this commit `Artisan/Artisan.json` declares `DalamudApiLevel` 13, `Artisan/Artisan.csproj` targets `net9.0-windows` with `DalamudPackager` 13.1.0 and `Version` 4.0.4.8.
- Evidence: the next first-parent upstream commit, `9af5d3ae11e81e4468d25a6ddc49efd9a0e14c3f` ("7.4", 2025-12-18), is the move off API 13. It raises `DalamudApiLevel` in `Artisan/Artisan.json` from 13 to 14, adds `net10.0-windows7.0` as the target framework, moves ECommons from 3.0.1.22 to 3.1.0.2 and PunishLib to `4d1cd3d`, replaces `Artisan/raphael-cli.bin`, and renames API 14 members (`Svc.Objects.LocalPlayer`, `IStatus`, `EvaluatedString`). It leaves `DalamudPackager` at 13.1.0, which upstream kept through API 15, so the packager version does not mark the transition.
- Submodules at the base: `OtterGui` `995e6a180cc30c96c780c1c1b9e18aad1cf47624` (with `OtterGui/OtterGuiInternal` `49631aab5c267953f9d442546488ea3bfdf52fa7`), `PunishLib` `16a93f6cf81aa42ed8bbe88297a5e10d2fee6c3d`, `raphael-rs` `87bacc90e9273e0081546dc6a29c81fd42a98aca`. All are reachable on their upstream hosts.
- Other remotes compared: `reference`, <https://github.com/cycleapple/Artisan> branch `api13-tw`, a Traditional Chinese fork whose merge base with upstream is `e4a0ddaf297e2385339a41f941bee0ff90e13ff6` ("Oh Raphael my beloved", 2025-12-13). The base differs from it only by PR #233 (`Artisan/CraftingLogic/Solvers/ExpertSolver.cs`). The reference fork is a source of Taiwan fixes, not the base.

## Changes

- `Artisan/GameInterop/Crafting.cs`: `BuildStepState` sets `ExpedienceLeft` from whether the Expedience status is present instead of from its `Param`. The reference fork reports that the Taiwan client can show Expedience with `Param` 0, which kept the solver from recommending Daring Touch. Only `ExpedienceLeft > 0` is ever tested and the simulator itself sets it to 1 or 0, so other clients behave as before. Ported from the reference's `e432692`, that line only.

Reference fork changes not taken:

- Interface translation (`9711149`, `0adbbc1`, `4d94045`, `ca3445e`, `ebb413f`, `2840c78`), and `6d6abd5`, which only repairs list-editor lookups that the translated window titles broke.
- Version bumps in `Artisan/Artisan.csproj` and `Artisan/Artisan.json`, the README note, and the `Artisan/Extensions.cs` rewrite from C# extension blocks to classic extension methods in `9711149`. The base builds unchanged with the .NET SDK on this machine.
- `4c90707` (`BaseId` to `DataId` in `Artisan/Autocraft/RepairManager.cs` and `Artisan/QuestSync/QuestList.cs`): the Taiwan `Dalamud.dll` has `IGameObject.BaseId`, and its `DataId` is marked obsolete with "Renamed to BaseId", so the base compiles and binds as it is.
- Behaviour changes and features: `a5ba2e7` (null guard in hotbar glow), `0d05805` (crafting list enumeration snapshot), the rest of `e432692` (null guard on craft finish, skip stale recommendations), `c8dac53`, `a5e50bd` and `d020c08` (crafting list material totals and inventory hint), `6825eee` (Raphael auto-switch for cosmic recipes), `b59a040` (Raphael generation lifecycle and IPC), `348d3ab` (cosmic recipe selection and IPC), `13eaa83` (temporary per-recipe settings IPC), `fdf0e35` (nearby-player macro delay option), `68fc306` (cosmic collectable quality thresholds), `00cfbe6` (Raphael `--custom-recipe` instead of `--recipe-id`), and `5e15993` (cosmic selection gate and IPC).
- `00cfbe6` gives a region or version mismatch in Raphael's recipe database as its reason. The bundled `Artisan/raphael-cli.bin` reports `raphael-cli 0.2.2` and knows recipe 36766, which raphael-rs added with its patch 7.35 data (`9992fa2`), and not recipe 6298, added with 7.4 data. Every Taiwan `Recipe` row with a result (13074 rows) matched that 7.35 data field for field, with none missing. Of the 800 `RecipeLevelTable` rows, all matched except row 0, which Raphael stores as zeros and no recipe uses. The comparison read the Taiwan sqpack through the Taiwan `Lumina.dll`. The database therefore fits the Taiwan client, and the cosmic-scaling part of that change applies to every client.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`, which overrides the `$(appdata)\XIVLauncher\addon\Hooks\dev\` default in `Artisan/Artisan.csproj` and in the `OtterGui` and `PunishLib` projects.

Build command, run from the repository root after `git -c url.https://github.com/.insteadOf=git@github.com: submodule update --init --recursive`:

```bash
dotnet restore Artisan/Artisan.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build Artisan/Artisan.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `3ab2be4f95a2e0447c1b8b1504abc08dd1ca773a`. The commit that adds this record changes documentation only, so its source is identical to that commit.

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 4.0.4.8.
- Package: `Artisan/bin/Release/Artisan/latest.zip`.
- `latest.zip` SHA-256: `8a7c1d6994e0dcc03de2fc610f842d75b8d6a2cdbc40fffe4a2df010736cc588`.

The reference fork ships `Version` 4.0.4.28 at its `api13-tw` tip, so a client with that build installed sees 4.0.4.8 as older.

Signature scan against the Taiwan `ffxiv_dx11.exe` (`scripts/sigscan.py` in the home repo): 6 patterns, 5 match once each (`Artisan/GameInterop/Crafting.cs`, `Artisan/GameInterop/PreCrafting.cs` three, `Artisan/RawInformation/Character/CharacterInfo.cs`). The one without a match, `StaticRetainerContainer` in `Artisan/Tasks/TaskSelectRetainer.cs`, is never scanned: the `SeAddressBase` constructor returns before calling `GetStaticAddressFromSig`.

## Runtime verification

Confirmed in game: none.

Pending in the Taiwan client:

- The plugin loads and constructs its hooks.
- After Hasty Touch grants Expedience, the solver recommends Daring Touch.
- Plugin-defined offsets: `RecipeNoteIngredientEntry`, `RecipeNoteRecipeEntry`, `RecipeNoteRecipeData` and `CraftingEventHandler` in `Artisan/GameInterop/CSExt.cs`, and the `recipeNoteAgent + 0x398` item read in `Artisan/ContextMenus/CraftingListContextMenu.cs`. They are unchanged from the reference fork's base, which the reference fork runs on the Taiwan client, and the reference fork changed none of them.
- The FC workshop helper in `Artisan/UI/RecipeWindowUI.cs` splits the part-step text on an ASCII `:`. If the Taiwan client writes a full-width `：` there, the helper finds no part.
- `QuestList.GetSayQuestString` in `Artisan/QuestSync/QuestList.cs` has text for English, French, German and Japanese only, so the say-quest helper does nothing on the Taiwan client. It does not throw. A fix needs the exact Taiwan quest text.
- Raphael solutions, crafting lists, retainer restocking and repair.

## Rebase policy

Do not fast-forward `api13` across `9af5d3a` ("7.4"); the base is its first parent, so no newer first-parent upstream revision stays on API 13. Review and cherry-pick later upstream fixes individually, only once they build against the Taiwan Dalamud and their signatures match the Taiwan `ffxiv_dx11.exe`. Before cherry-picking, check `DalamudApiLevel` in `Artisan/Artisan.json`, not `DalamudPackager`. Keep the base above when rebuilding or distributing this branch.
