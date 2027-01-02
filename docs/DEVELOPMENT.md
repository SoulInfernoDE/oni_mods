<h1 align="center">SoundSwitch: development</h1>

<p align="center"><a href="DEVELOPMENT.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-en-active.svg" height="32" alt="English"></a> <a href="DEVELOPMENT.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-de.svg" height="32" alt="Deutsch"></a></p>

This page is for building and translating the mod. Everything for players is in the guide:

<a href="../README.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/guide-en.svg" height="36" alt="Guide"></a>

## Requirements

<a href="https://dotnet.microsoft.com/download"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-dotnet.svg" height="24" align="absmiddle" alt=".NET SDK"></a> 8 or newer and an installed copy of the game.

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

Before a release, every version passes automated tests in the game, with the Windows version under Proton and with the native Linux version. To check a build by hand, go through the checklist:

<a href="TESTING.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/testing-en.svg" height="36" alt="Test checklist"></a>

## PLib

SoundSwitch contains <a href="https://github.com/peterhaneve/ONIMods"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-plib.svg" height="24" align="absmiddle" alt="PLib"></a> by Peter Han, also under the <a href="../SoundSwitch/PLib-LICENSE.txt"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-license-en.svg" height="24" align="absmiddle" alt="MIT license"></a>.

The build merges it into `SoundSwitch.dll`, so players need no second mod.
