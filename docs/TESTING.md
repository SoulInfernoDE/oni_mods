<p align="center"><a href="TESTING.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-en-active.svg" height="32" alt="English"></a> <a href="TESTING.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-de.svg" height="32" alt="Deutsch"></a></p>

# Test checklist

Use a copy of a save or a new colony. Sandbox mode (enable it in the game options, then press Shift+S) gives you research, materials and instant building.

The log helps when something goes wrong:

- Windows: `%USERPROFILE%\AppData\LocalLow\Klei\Oxygen Not Included\Player.log`
- Linux: `~/.config/unity3d/Klei/Oxygen Not Included/Player.log`

| # | Test | Expected |
| --- | --- | --- |
| 1 | Start the game with the mod enabled | No crash; the log has no error that mentions `SolidsInfiniteStorage` |
| 2 | **Build menu:** open Base → Storage | Infinite Storage next to the Storage Bin, with icon, name, description and cost |
| 3 | **Research:** open the research tree | The building is part of the technology that unlocks the Smart Storage Bin |
| 4 | Build it | Shows a basin with rocks in a liquid and an intake on top; Duplicants build it |
| 5 | **Filters:** select one material | Duplicants deliver only this material; unselecting it drops it |
| 6 | Look at the capacity field, then type a limit | It first shows `1000000000`, not `1E+09`; deliveries stop at the limit |
| 7 | Rename it, change its priority, copy settings to a regular bin and back | Filters and priority are copied in both directions; the Infinite Storage keeps its own capacity limit |
| 8 | **Auto-Sweeper:** place one with power within reach | It fills the bin; with a Conveyor Loader it also takes material out |
| 9 | **Large masses:** store more than 2,200 t of one material (sandbox) | The displayed mass is right and never negative; deliveries continue |
| 10 | **Save/load:** save, quit to desktop, load | Contents, mass, filters, limit, name and priority are unchanged |
| 11 | **Language:** switch the language and restart the game | Name, description and effect are translated; English for unsupported languages |
| 12 | **Demolish:** demolish a bin with more than 2,200 t | No crash; the dropped piles add up to the stored mass |
| 13 | Repeat 1, 2 and 10 with and without DLCs | Same results |
| 14 | Repeat 1, 2 and 10 with the mod **Mod Updater** (Steam Workshop 2018291283) enabled | Same results; both mods appear in the mod list. It only updates mods from the Steam Workshop and ignores this one in `mods/Dev` |
| 15 | **Parallel use:** see <a href="#parallel-deliveries-and-removals"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-below-en.svg" height="24" align="absmiddle" alt="below"></a> | Total mass is the same before and after; all errands keep running |
| 16 | **Food chamber:** build it from the Food menu, select some food | Duplicants and Auto-Sweepers fill it; hungry Duplicants eat from it; the freshness of the food does not drop |
| 17 | **Joining:** build Infinite Storages and chambers side by side, demolish one in the middle | Walls between equal neighbours disappear and come back, one wall stays between an Infinite Storage and a chamber; each building keeps its own contents and filters |
| 18 | **Protection:** store slime and ice in the Infinite Storage in a warm room | The slime loses no mass, the ice does not melt |
| 19 | **Goods display:** look at an empty storage, fill it, empty it, save and load | Rocks or food behind the glass only show while something is stored |
| 20 | **Intake:** sink an Infinite Storage and a chamber into the floor, place an Auto-Sweeper that only reaches the top tiles | Duplicants and the Auto-Sweeper fill and empty both through the intake |
| 21 | **Moving interior:** build three storages next to each other at different times, look elsewhere and back, pause the game | Liquid and fog move without deliveries, in step across the joints, and stand still while paused |
| 22 | **Bottles:** select a liquid and a gas in an Infinite Storage, put a bottle and a canister nearby, have a Pitcher Pump in reach; then demolish the Infinite Storage | Duplicants bring what is there and take nothing from the pump; bottles show behind the glass; after demolishing they lie closed on one tile |
| 23 | **Copy settings:** Infinite Storage with solids and bottles to a regular bin, regular bin to a food chamber | The bin takes over the solids only; the chamber cannot be chosen as a target and keeps its food |
| 24 | **Moving:** pack a filled storage, demolish it, build another one elsewhere and fetch the container; save and load in between | One container holds everything, nobody uses its contents, and after unpacking mass, temperature and freshness are unchanged (food is at −20 °C) |
| 25 | **Eggs:** store an egg in an Infinite Storage and one in a regular bin for some cycles, then take both out | Only the one in the regular bin loses viability; the other shows "Resting" and incubates again once it is out |
| 26 | **Hatch:** let Duplicants and an Auto-Sweeper bring and take a part and the whole of a pile, for both buildings; cancel an errand halfway | Everybody aims at the opening of the hatch; it is open while they work, goods fall in or fly out, and it closes afterwards |
| 27 | **Cooling:** store warm food in a chamber, take a part out, leave some of it outside; load a save of an older version | The window shows "Stored Temperature: -20 °C"; everything in there reaches it over time, large piles later, and keeps it, also in a hot room; the room keeps its temperature; outside, food is still cold and spoils more slowly at first |
| 28 | **Game changes:** load a colony with full storages with a copy of the mod from which something was removed (see Development) | The colony loads, everything is in its storage, a message appears, and after saving it loads with the intact mod again |

With 9 and 12, also look for `FindNextChore found an entry` in the log. The author of another mod with very large bins reports this error in connection with Auto-Sweepers.

## Parallel deliveries and removals

Several Duplicants and Auto-Sweepers fill and empty one Infinite Storage at the same time, and the filter changes meanwhile.

**Setup** (sandbox, a closed room, powered)

- One Infinite Storage, priority 5, only obsidian selected. Nothing else in the colony uses obsidian.
- Two regular Storage Bins, priority 7, only obsidian selected. They take material out of the Infinite Storage.
- A Conveyor Loader, priority 7, only obsidian selected. Its rail ends in a Conveyor Chute that drops the material back into the room.
- Two Auto-Sweepers. Each one reaches the Infinite Storage; one also reaches the Conveyor Loader, the other one the spot below the chute.
- At least four Duplicants with *Storing* set to very high.
- At least 300 t of obsidian: 250 t in the Infinite Storage, the rest on the floor.

**Steps**

1. Pause. Add up all obsidian: every bin, the loader, the rail and the floor. Save the game.
2. Let it run at triple speed for two cycles. Duplicants and both Auto-Sweepers must be seen storing and removing at the same time.
3. While deliveries are under way, unselect obsidian on the Infinite Storage. Wait ten seconds and select it again. Do this five times.
4. Save while deliveries are under way, quit to desktop, load, and let it run for another cycle.
5. Disconnect the power of the Auto-Sweepers, unselect obsidian everywhere and wait until nobody carries any. Pause and add up all obsidian again.

**Expected**

- Both totals match within 1 kg. The game itself rounds by a few grams when it splits or merges piles.
- No bin and no pile ever shows a negative amount.
- After every filter change, the material is dropped, carried obsidian is put down, and deliveries start again by themselves.
- No Duplicant and no Auto-Sweeper stays idle while there is obsidian to move.
- `Player.log` contains no new `[ERROR]` line, in particular none with `FetchOrder error`, `Attempting to store` or `FindNextChore found an entry`.
