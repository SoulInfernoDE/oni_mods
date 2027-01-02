<h1 align="center">Infinite Storage &amp; Food Chamber</h1>

<p align="center"><a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3866888575"><img src="assets/logo.svg" width="128" alt="Logo: an infinity sign above a basin with rocks and a cold chamber with food"></a></p>

<p align="center"><a href="README.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-en-active.svg" height="32" alt="English"></a> <a href="README.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-de.svg" height="32" alt="Deutsch"></a></p>

<p align="center">A mod for <a href="https://www.klei.com/games/oxygen-not-included"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-game.svg" height="24" align="absmiddle" alt="Oxygen Not Included"></a></p>

<p align="center">Adds two storages with practically unlimited room: one for solid materials, one for food.</p>

> **Status:** passed automated tests in the running game (build 766861, native Linux version and Windows version under Proton). Not yet proven in a long-running colony, so please keep a copy of your save.

<p align="center"><a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3866888575"><img src="workshop/preview.gif" width="480" alt="Animated preview: a Duplicant fills the Infinite Storage and the food chamber with the goods lying next to them and empties them again"></a></p>

<p align="center"><a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3866888575"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/workshop-en.svg" height="36" alt="Steam Workshop"></a> <a href="https://github.com/SoulInfernoDE/oni_mods/releases?q=%22Food+Chamber%22&amp;expanded=true"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/release-en.svg" height="36" alt="Latest release"></a> <a href="https://github.com/SoulInfernoDE/oni_mods/issues"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/issue-en.svg" height="36" alt="Bugs and ideas"></a> <a href="https://github.com/SoulInfernoDE/oni_mods"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/mods-en.svg" height="36" alt="All my mods"></a></p>

## What it does

<p align="center"><img src="assets/buildings.png" width="720" alt="Infinite Storage and food chamber, each empty and filled, and two of them joined with two chambers"></p>

| | Infinite Storage | Infinite Food Chamber |
| --- | --- | --- |
| Stores | everything the regular Storage Bin takes, plus bottled liquids and gases | everything the Refrigerator takes |
| Protection | nothing gives off gas or melts in the liquid | cools down to −20 °C, nothing spoils |
| Size | 1 × 2 tiles | 1 × 3 tiles |
| Build menu | **Base**, next to the Storage Bin | **Food**, next to the Refrigerator |
| Unlocked with | the Smart Storage Bin | the Refrigerator |

- Each building works on its own. Placed side by side, they join into one block, in any order and number. Each one keeps its own contents, filters and limit.
- Each holds 1,000,000 t (1,000,000,000 kg), costs 400 kg of refined metal and needs no power. The liquid and the carbon dioxide are part of the building.
- Duplicants and Auto-Sweepers deliver and pick up at the intake on the top tile. A storage can therefore be sunk into the floor so that only its intake sticks out. The intake stays open while something is brought or taken. The goods behind the glass only show while something is stored.
- The liquid and the carbon dioxide move all the time, and the surface runs on through joined storages.
- **Bottles and canisters** are listed under *Non-Standard* in the filter. *All Standard* does not select them, and they are never selected on their own. Duplicants only bring existing bottles and never fill new ones at a pump for it. Nothing evaporates, freezes or leaks. As with the game's own storages, Auto-Sweepers do not carry bottles.
- **Eggs** rest in the Infinite Storage and in a transport container, as if buried: they lose no viability and do not hatch. As soon as you take them out, they simply keep incubating. In the game's own storages they die within ten cycles.
- Uses the game's own storage components: filters, priorities, user capacity limit, naming and *Copy Settings* work as with the regular bin.
- **The food chamber cools** everything down to −20 °C over time, without power and without changing the temperature around it. As in the refrigerator, up to 100 kg take a few seconds and 1 t about 20 seconds; 100 t take about one cycle. Nothing spoils in the meantime. Food that is taken out is still cold and spoils more slowly at first: in a test at 20 °C, 5 kg lost about half as much freshness in half a cycle as warm food. The Infinite Storage leaves temperatures as they are.
- The food chamber counts as the refrigerator that a Kitchen needs and has the same decor, +10.
- Changes no existing building and needs no other mod.
- Runs in the base game and with Spaced Out!.
- Languages: English, German, Simplified Chinese, Russian, Korean, Japanese, French, Spanish and Brazilian Portuguese. The translations have not been checked by native speakers; corrections are welcome.

## Pictures

<p align="center"><a href="workshop/screenshots/2-many-storages.jpg"><img src="workshop/screenshots/2-many-storages.jpg" width="720" alt="Storages and chambers sunk into the floor: Duplicants and Auto-Sweepers only need the intake on top."></a><br>Storages and chambers sunk into the floor: Duplicants and Auto-Sweepers only need the intake on top.</p>

<table>
  <tr>
    <td width="50%" align="center"><a href="workshop/screenshots/3-filter-and-capacity.jpg"><img src="workshop/screenshots/3-filter-and-capacity.jpg" alt="Filter and limit, as in the regular Storage Bin"></a><br>Filter and limit, as in the regular Storage Bin</td>
    <td width="50%" align="center"><a href="workshop/screenshots/4-build-menu.jpg"><img src="workshop/screenshots/4-build-menu.jpg" alt="In the build menu, next to the Storage Bin"></a><br>In the build menu, next to the Storage Bin</td>
  </tr>
</table>

## Moving a storage with its contents

<p align="center"><img src="assets/containers.png" width="280" alt="Two transport containers, orange for solid materials and blue for food"></p>

1. Select the storage and click **Pack Contents**. A Duplicant packs everything into one transport container.
2. Demolish the empty storage or keep using it.
3. Build or select another storage of the same kind and click **Fetch Container**. Duplicants bring the container, and it is unpacked right away.

- Until then, nobody can take, eat or build with what is inside. It stays protected as in the storage.
- A container always weighs 100 kg, however much it holds. Infinite Storages and food chambers have their own kind.
- It does not move on its own: without an order it stays where it is, or where you have it relocated to.
- Unpacking selects the goods in the filter of the new storage. It does not start if they do not fit.
- Duplicants carry it, Auto-Sweepers do not.

## Good to know

- **Demolishing** drops everything the storage holds onto one tile, in piles of up to 100 t. Bottles and canisters stay closed. In tests the game paused for about a tenth of a second with 65,000 t, more than all solid tiles of a whole Spaced Out! cluster. With a completely full storage (1,000,000 t in 10,000 piles) it paused for about two seconds. Auto-Sweepers next to many loose piles slow the game down.
- **Capacity slider:** with this range, one step of the slider covers many tonnes. Type the value into the field next to it instead.
- **Copy Settings** works between Infinite Storages and regular bins, and between food chambers. A regular bin does not take over bottles. It never changes the capacity limit of an infinite storage, so copying from a regular bin does not limit it to 20 t. In the other direction, the limit is copied as usual.
- **Removing the mod:** empty and demolish these storages first and unpack all transport containers. Without the mod, buildings and containers disappear together with everything in them. Once you save in that state, they stay lost, even if you enable the mod again.
- **Changing the language** takes effect after restarting the game.

## Requirements

- Oxygen Not Included, build 766861 or newer
- To build it yourself: <a href="https://dotnet.microsoft.com/download"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-dotnet.svg" height="24" align="absmiddle" alt=".NET SDK"></a> 8 or newer and an installed copy of the game

## Build

```bash
cd SolidsInfiniteStorage
dotnet build -c Release
```

The finished mod is in `dist/SolidsInfiniteStorage`. The build looks for the game in the usual Steam folders on Windows and Linux. If yours is elsewhere, copy `GamePath.props.example` to `GamePath.props` and set `OniManagedDir` to the folder that contains `Assembly-CSharp.dll`.

The game's DLLs are copyrighted. They are only read from your installation and do not belong in this repository.

## Install

Subscribe to the mod in the <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3866888575"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-workshop.svg" height="24" align="absmiddle" alt="Steam Workshop"></a>, enable it under **Mods** and restart the game. Enable only one copy: remove a local one first.

Or build and install it yourself in one step:

```bash
dotnet build -c Release -p:InstallMod=true
```

Or copy the folder `dist/SolidsInfiniteStorage` yourself to:

| System | Folder |
| --- | --- |
| Windows | `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Dev\` |
| Linux | `~/.config/unity3d/Klei/Oxygen Not Included/mods/Dev/` |

Create the `Dev` folder if it does not exist. Then start the game, enable **Infinite Storage &amp; Food Chamber** under **Mods** and restart the game.

Then go through the test checklist.

<a href="docs/TESTING.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/testing-en.svg" height="36" alt="Test checklist"></a>

## Where the idea comes from

Infinite storage is not new: players have long been building it from the game's own parts, with a drop of liquid or a cold gas around the goods. <a href="https://www.youtube.com/@ethanplays-lag"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-ethan-plays.svg" height="24" align="absmiddle" alt="Ethan Plays"></a> shows this on YouTube, for example in <a href="https://www.youtube.com/watch?v=jzGKBcs20PQ"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-video-storage-en.svg" height="24" align="absmiddle" alt="Infinite solid, liquid, gas storage"></a> and <a href="https://www.youtube.com/watch?v=M-wGsI1-mFg"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-video-food-en.svg" height="24" align="absmiddle" alt="Infinite food storage"></a>. This mod turns that idea into two finished buildings. It is not affiliated with the channel.

## Graphics

Both buildings are drawn by `assets/kanim/build_kanim.py`, which also writes the animation files. It needs Python and `rsvg-convert`:

```bash
python3 assets/kanim/build_kanim.py SolidsInfiniteStorage/anim/assets
```

`assets/kanim/build_preview.py` draws a still preview image from the same parts. The animated one is filmed in the game with the scripts in `assets/preview`. The texts and screenshots for the Workshop page are in `workshop`.

## Translations

The texts are in `SolidsInfiniteStorage/translations`. For a new language, copy `templates.pot` to `<language code>.po`, fill in the `msgstr` lines and check the file with `msgfmt --check`. Leave the `<link="…">` tags as they are and translate only the text between them.

## License

Please don't reuse this mod in other mods without pointing to the <a href="https://github.com/SoulInfernoDE/oni_mods"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-repository-en.svg" height="24" align="absmiddle" alt="original repository"></a>.

<a href="LICENSE"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/license-en.svg" height="36" alt="MIT License"></a>

This is an unofficial mod. Oxygen Not Included is a trademark of Klei Entertainment.
