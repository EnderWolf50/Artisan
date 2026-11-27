# Artisan Taiwan API 13 branch

`api13` keeps PunishXIV/Artisan at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- Keep `Artisan/raphael-cli.bin` at the base's build. Its embedded recipe database was checked against the Taiwan game data (see the record), and the solver passes it `--recipe-id`, so a different binary changes which recipes Raphael can solve.
- Artisan's API level comes from `Artisan/Artisan.json` and the Dalamud it builds against, not from `DalamudPackager`, which upstream kept at 13.1.0 after moving to API 14. Check `DalamudApiLevel` in `Artisan/Artisan.json` before taking any upstream commit.
