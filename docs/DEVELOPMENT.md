<p align="center"><a href="DEVELOPMENT.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-en-active.svg" height="32" alt="English"></a> <a href="DEVELOPMENT.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-de.svg" height="32" alt="Deutsch"></a></p>

# Development

<a href="../README.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/guide-en.svg" height="36" alt="Guide"></a>

## Build

You need the <a href="https://dotnet.microsoft.com/download"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-dotnet.svg" height="24" align="absmiddle" alt=".NET SDK"></a> 8 or newer and an installed copy of the game, build 766861 or newer.

```bash
cd SolidsInfiniteStorage
dotnet build -c Release
```

The finished mod is in `dist/SolidsInfiniteStorage`. The build looks for the game in the usual Steam folders on Windows and Linux. If yours is elsewhere, copy `GamePath.props.example` to `GamePath.props` and set `OniManagedDir` to the folder that contains `Assembly-CSharp.dll`.

The game's DLLs are copyrighted. They are only read from your installation and do not belong in this repository.

## Install your own build

Build and install it in one step:

```bash
dotnet build -c Release -p:InstallMod=true
```

Or copy the folder `dist/SolidsInfiniteStorage` yourself to:

| System | Folder |
| --- | --- |
| Windows | `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Dev\` |
| Linux | `~/.config/unity3d/Klei/Oxygen Not Included/mods/Dev/` |

Create the `Dev` folder if it does not exist. Then start the game, enable **Infinite Storage &amp; Food Chamber** under **Mods** and restart the game.

## Where things are

Everything is in `SolidsInfiniteStorage`:

| File | What it does |
| --- | --- |
| `Mod.cs`, `Patches.cs` | Start of the mod and the changes to the game |
| `Compatibility.cs`, `LimitedNotice.cs`, `LostNotice.cs` | What happens after a change of the game, see below |
| `InfiniteBuilding.cs`, `InfiniteStorageConfig.cs`, `InfiniteFoodStorageConfig.cs` | The two buildings |
| `Intake.cs`, `Hatch.cs`, `Interior.cs` | Intake on the top tile, hatch, moving interior |
| `Bottles.cs`, `RestingEggs.cs`, `Cooling.cs` | Bottles and canisters, eggs, cooling of the food |
| `PackContents.cs`, `FetchContainer.cs`, `TransportContainer.cs` | Moving a storage with its contents |
| `PileDropper.cs`, `CapacityLimitKeeper.cs`, `FormerName.cs` | Demolishing, copied settings, storages of older versions |

## When the game changes

The game switches off a mod as soon as one of its patches fails, and a storage without its mod is lost with the next save. So every part of this mod is tried on its own when the game starts: `Compatibility.cs` reads the code of each class and looks up everything it uses, which fails if something is gone, and then applies the patches one by one. It deliberately does not compile the code in advance: with something missing, that can crash the whole game. A part that does not fit stays off, `Player.log` says why in a line beginning with `[SolidsInfiniteStorage]`, and the player gets a message. Every building and every entry in a save stays as it is.

| Part | If it does not fit |
| --- | --- |
| Building definition, transport container | Created a second way, by the names of the parameters. If that fails too, a missing container leads to a different message, which warns against saving (`LostNotice.cs`). With a missing building, the game shows its own error window and quits. |
| Removal | Nobody can take anything out until an update. Everything stays safe, and demolishing still drops it. |
| Filters | Everything stays in the storage, even what is not selected |
| Protection of the contents, capacity and other settings | Only that setting stays at the game's default. Without the protection, goods spoil, melt and give off gas as in a regular bin. |
| Texts | English instead of the selected language |
| Build menu, research | The buildings cannot be built there or need no research. Existing ones work. |
| Stored mass | Above 2,147 t the shown mass is wrong. Nothing is lost. |
| Capacity field | Shows `1E+09` instead of the plain number |
| Intake | Goods are brought to and taken from the bottom tile. Storages sunk into the floor cannot be reached until an update. |
| Deliveries and search of Auto-Sweepers | They only reach storages whose bottom tile they reach |
| Hatch | The game's own control: it moves once everything is over |
| Interior | Nothing to be seen behind the glass |
| Bottles | "All" also selects bottles, new ones are selected on their own, or a regular bin takes them over when settings are copied |
| Resting eggs | A second way takes over. Only if that fails too do eggs lose viability as in a regular bin. |
| Cooling | Food keeps its temperature but does not spoil |
| Demolishing | The game drops the contents itself: slower with thousands of piles, and gas leaves its canisters |
| Packing, fetching | The buttons are missing. A container that already exists keeps its contents. |
| Capacity limit, former name | Copying settings also copies the limit; storages of older versions keep their former name |

The limit is a type of the game that a class of this mod is derived from or keeps in a field: if it disappears altogether, the game cannot load the mod, and the storages are missing. Then do not save.

## Test

<a href="TESTING.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/testing-en.svg" height="36" alt="Test checklist"></a>

## Graphics

Both buildings are drawn by `assets/kanim/build_kanim.py`, which also writes the animation files. It needs Python and `rsvg-convert`:

```bash
python3 assets/kanim/build_kanim.py SolidsInfiniteStorage/anim/assets
```

`assets/kanim/build_preview.py` draws a still preview image from the same parts. The animated one is filmed in the game with the scripts in `assets/preview`. The texts and screenshots for the Workshop page are in `workshop`.

## Translations

The texts are in `SolidsInfiniteStorage/translations`. For a new language, copy `templates.pot` to `<language code>.po`, fill in the `msgstr` lines and check the file with `msgfmt --check`. Leave the `<link="…">` tags as they are and translate only the text between them.
