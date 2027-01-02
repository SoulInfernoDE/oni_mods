<h1 align="center">SoundSwitch: development</h1>

<p align="center"><b>English</b> · <a href="DEVELOPMENT.de.md">Deutsch</a></p>

For players, see the [README](../README.md).

## Requirements

[.NET SDK](https://dotnet.microsoft.com/download) 8 or newer and an installed copy of the game.

## Build

```bash
cd SoundSwitch
dotnet build -c Release
```

The finished mod is in `dist/SoundSwitch`. With `-p:InstallMod=true`, the build also copies it to the game's mod folder. The build looks for the game in the usual Steam folders on Windows and Linux. If yours is elsewhere, copy `GamePath.props.example` to `GamePath.props` and set `OniManagedDir` to the folder that contains `Assembly-CSharp.dll`.

The game's DLLs are copyrighted. They are only read from your installation and do not belong in this repository.

## Translations

The texts are in `SoundSwitch/translations`. For a new language, copy `templates.pot` to `<language code>.po`, fill in the `msgstr` lines and check the file with `msgfmt --check`.

## Options file

The options are stored in `mods/config/SoundSwitch/config.json`. If the file is missing or damaged, the defaults apply.

## Tests

Before a release, every version passes automated tests in the game, with the Windows version under Proton and with the native Linux version. To check a build by hand, go through the [test checklist](TESTING.md).

## PLib

SoundSwitch contains [PLib](https://github.com/peterhaneve/ONIMods) by Peter Han, also under the [MIT license](../SoundSwitch/PLib-LICENSE.txt).

The build merges it into `SoundSwitch.dll`, so players need no second mod.
