<h1 align="center">Solids Infinite Storage</h1>

<p align="center"><img src="assets/logo.svg" width="128" alt="Logo: a storage bin full of rocks with an infinity sign"></p>

<p align="center"><b>English</b> · <a href="README.de.md">Deutsch</a></p>

A mod for [Oxygen Not Included](https://www.klei.com/games/oxygen-not-included) that adds a storage bin with practically unlimited room for solid materials.

> **Status:** passed automated tests in the running game (build 766861, Windows version under Proton). Not yet proven in a long-running colony, so please keep a copy of your save.

## What it does

- Adds a new building, the **Infinite Storage Bin**, to **Base → Storage**, next to the regular Storage Bin. It is unlocked together with the Smart Storage Bin.
- Holds 1,000,000 t (1,000,000,000 kg). The regular Storage Bin holds 20 t.
- Costs 400 kg of refined metal, needs no power and is 1 × 2 tiles in size.
- Uses the game's own storage components: filters, priorities, user capacity limit, naming, *Copy Settings* and Auto-Sweepers work as with the regular bin.
- Accepts the same materials as the regular Storage Bin. Food and critters are not accepted.
- Changes no existing building and needs no other mod.
- Runs with or without DLCs.
- Languages: English, German, Simplified Chinese, Russian, Korean, Japanese, French, Spanish and Brazilian Portuguese. The translations have not been checked by native speakers; corrections are welcome.

## Good to know

- **Demolishing** drops everything the bin holds, in piles of up to 100 t. In tests the game paused for less than a tenth of a second with 65,000 t, more than all solid tiles of a whole Spaced Out! cluster. Only a completely full bin (10,000 piles) freezes it for about a minute. Auto-Sweepers next to many loose piles slow the game down.
- **Capacity slider:** with this range, one step of the slider covers many tonnes. Type the value into the field next to it instead.
- **Copy Settings** never changes the capacity limit of an Infinite Storage Bin, so copying from a regular bin does not limit it to 20 t. In the other direction, the limit is copied as usual.
- **Removing the mod:** empty and demolish the bins first. Without the mod, the game does not know the building, and its contents are lost.
- **Changing the language** takes effect after restarting the game.

## Requirements

- Oxygen Not Included, build 763796 (November 2026) or newer
- To build it yourself: [.NET SDK](https://dotnet.microsoft.com/download) 8 or newer and an installed copy of the game

## Build

```bash
cd SolidsInfiniteStorage
dotnet build -c Release
```

The finished mod is in `dist/SolidsInfiniteStorage`. The build looks for the game in the usual Steam folders on Windows and Linux. If yours is elsewhere, copy `GamePath.props.example` to `GamePath.props` and set `OniManagedDir` to the folder that contains `Assembly-CSharp.dll`.

The game's DLLs are copyrighted. They are only read from your installation and do not belong in this repository.

## Install

Build and install in one step:

```bash
dotnet build -c Release -p:InstallMod=true
```

Or copy the folder `dist/SolidsInfiniteStorage` yourself to:

| System | Folder |
| --- | --- |
| Windows | `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Dev\` |
| Linux | `~/.config/unity3d/Klei/Oxygen Not Included/mods/Dev/` |

Create the `Dev` folder if it does not exist. Then start the game, enable **Solids Infinite Storage** under **Mods** and restart the game.

Then go through the [test checklist](docs/TESTING.md).

## Translations

The texts are in `SolidsInfiniteStorage/translations`. For a new language, copy `templates.pot` to `<language code>.po`, fill in the `msgstr` lines and check the file with `msgfmt --check`. Leave the `<link="…">` tags as they are and translate only the text between them.

## License

[MIT](LICENSE). Please don't reuse this mod in other mods without pointing to the [original repository](https://github.com/SoulInfernoDE/oni_mods).

This is an unofficial mod. Oxygen Not Included is a trademark of Klei Entertainment.
