<p align="center"><b>English</b> · <a href="TESTING.de.md">Deutsch</a></p>

# Test checklist

Use a copy of a save or a new colony. Sandbox mode (enable it in the game options, then press Shift+S) gives you research, materials and instant building.

The log helps when something goes wrong:

- Windows: `%USERPROFILE%\AppData\LocalLow\Klei\Oxygen Not Included\Player.log`
- Linux: `~/.config/unity3d/Klei/Oxygen Not Included/Player.log`

| # | Test | Expected |
| --- | --- | --- |
| 1 | Start the game with the mod enabled | No crash; the log has no error that mentions `SolidsInfiniteStorage` |
| 2 | **Build menu:** open Base → Storage | Infinite Storage Bin next to the Storage Bin, with icon, name, description and cost |
| 3 | **Research:** open the research tree | The building is part of the technology that unlocks the Smart Storage Bin |
| 4 | Build it | Looks like the regular Storage Bin; Duplicants build it |
| 5 | **Filters:** select one material | Duplicants deliver only this material; unselecting it drops it |
| 6 | Look at the capacity field, then type a limit | It first shows `1000000000`, not `1E+09`; deliveries stop at the limit |
| 7 | Rename it, change its priority, copy settings to a regular bin and back | All of it works in both directions |
| 8 | **Auto-Sweeper:** place one with power within reach | It fills the bin; with a Conveyor Loader it also takes material out |
| 9 | **Large masses:** store more than 2,200 t of one material (sandbox) | The displayed mass is right and never negative; deliveries continue |
| 10 | **Save/load:** save, quit to desktop, load | Contents, mass, filters, limit, name and priority are unchanged |
| 11 | **Language:** switch the language and restart the game | Name, description and effect are translated; English for unsupported languages |
| 12 | **Demolish:** demolish a bin with more than 2,200 t | No crash; the dropped piles add up to the stored mass |
| 13 | Repeat 1, 2 and 10 with and without DLCs | Same results |
| 14 | Repeat 1, 2 and 10 with the mod **Mod Updater** (Steam Workshop 2018291283) enabled | Same results; both mods appear in the mod list. It only updates mods from the Steam Workshop and ignores this one in `mods/Dev` |

With 9 and 12, also look for `FindNextChore found an entry` in the log. The author of another mod with very large bins reports this error in connection with Auto-Sweepers.
