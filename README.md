<h1 align="center">SoundSwitch</h1>

<p align="center"><a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3758626493"><img src="assets/logo.svg" width="128" alt="Logo: a speaker with sound waves, a switch and a mouse pointer"></a></p>

<p align="center"><b>English</b> · <a href="README.de.md">Deutsch</a></p>

A mod for [Oxygen Not Included](https://www.klei.com/games/oxygen-not-included) that turns off the sound you hear whenever the mouse pointer moves over an object. In a large base, that sound plays almost constantly.

<p align="center"><a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3758626493"><img src="https://github.com/user-attachments/assets/f54cfb67-c145-4b59-bd80-2d7cc850dc7f" width="640" alt="Preview: hover sound off, click sound on"></a></p>

> **Status:** the mod is in the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3758626493). Every version passes automated tests in the game before it is released, with the Windows version under Proton and with the native Linux version.

## Options

While playing: press Escape and open **Options → Audio**. The three options are below the game's own. In the main menu, you also find them under **Mods**, with the **Options** button next to SoundSwitch. Both places show the same settings, and changes take effect at once.

| Option | Default | Effect |
| --- | --- | --- |
| Turn off hover sound | on | No sound when the mouse pointer moves over objects |
| Turn off click sound | off | No sound at all when you select an object |
| Replace click sound with hover sound | on | Plays the hover sound when you select an object; has no effect while the click sound is turned off |

## Good to know

- The starmap of Spaced Out! stays as it is: the game plays no hover sound there, and clicks keep their sound. Buttons and menus keep their sounds, too.
- The options are stored in `mods/config/SoundSwitch/config.json` and survive updates. If the file is missing or damaged, the defaults apply.
- Enable only one copy of the mod. If a local and a Steam Workshop version are active at the same time, the replacement sound is not played, and changed options may only take effect in part.
- Runs with or without DLCs.
- Languages: English, German, Simplified Chinese, Russian, Korean, Japanese, French, Spanish and Brazilian Portuguese. The translations have not been checked by native speakers; corrections are welcome.
- Changing the language takes effect after restarting the game.

## Requirements

- Oxygen Not Included, build 766861 (December 2026) or newer; works together with Mod Updater
- To build it yourself: [.NET SDK](https://dotnet.microsoft.com/download) 8 or newer and an installed copy of the game

## Install

The easiest way is to subscribe in the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3758626493). To install the mod by hand, copy the folder `SoundSwitch` to the game's folder for local mods. If you have an older version there, delete it first; your options are kept.

| System | Folder |
| --- | --- |
| Windows | `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Local\` |
| Linux, Proton | `~/.steam/debian-installation/steamapps/compatdata/457140/pfx/drive_c/users/steamuser/Documents/Klei/OxygenNotIncluded/mods/Local/` |
| Linux, native | `~/.config/unity3d/Klei/Oxygen Not Included/mods/Local/` |

The start of the Proton path depends on where Steam is installed. Then start the game, enable **SoundSwitch** under **Mods** and restart the game.

Then go through the [test checklist](docs/TESTING.md).

## Build

```bash
cd SoundSwitch
dotnet build -c Release
```

The finished mod is in `dist/SoundSwitch`. With `-p:InstallMod=true`, the build also copies it to the game's mod folder. The build looks for the game in the usual Steam folders on Windows and Linux. If yours is elsewhere, copy `GamePath.props.example` to `GamePath.props` and set `OniManagedDir` to the folder that contains `Assembly-CSharp.dll`.

The game's DLLs are copyrighted. They are only read from your installation and do not belong in this repository.

## Translations

The texts are in `SoundSwitch/translations`. For a new language, copy `templates.pot` to `<language code>.po`, fill in the `msgstr` lines and check the file with `msgfmt --check`.

## License

[MIT](LICENSE). Please don't reuse this mod in other mods without pointing to the [original repository](https://github.com/SoulInfernoDE/oni_mods).

SoundSwitch contains [PLib](https://github.com/peterhaneve/ONIMods) by Peter Han, also under the [MIT license](SoundSwitch/PLib-LICENSE.txt).

This is an unofficial mod. Oxygen Not Included is a trademark of Klei Entertainment.
