<h1 align="center">SoundSwitch: Entwicklung</h1>

<p align="center"><a href="DEVELOPMENT.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-en.svg" height="32" alt="English"></a> <a href="DEVELOPMENT.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-de-active.svg" height="32" alt="Deutsch"></a></p>

Hier geht es um das Bauen und Übersetzen des Mods. Alles für Spieler steht in der Anleitung:

<a href="../README.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/guide-de.svg" height="36" alt="Anleitung"></a>

## Voraussetzungen

<a href="https://dotnet.microsoft.com/download"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-dotnet.svg" height="24" align="absmiddle" alt=".NET SDK"></a> ab Version 8 und ein installiertes Spiel.

## Bauen

```bash
cd SoundSwitch
dotnet build -c Release
```

Der fertige Mod liegt danach in `dist/SoundSwitch`. Mit `-p:InstallMod=true` kopiert der Build ihn auch in den Mod-Ordner des Spiels. Der Build sucht das Spiel unter Windows und Linux in den üblichen Steam-Ordnern. Liegt es woanders, `GamePath.props.example` nach `GamePath.props` kopieren und dort `OniManagedDir` auf den Ordner setzen, in dem `Assembly-CSharp.dll` liegt.

Die DLLs des Spiels sind urheberrechtlich geschützt. Sie werden nur aus der eigenen Installation gelesen und gehören nicht in dieses Repository.

## Übersetzungen

Die Texte liegen in `SoundSwitch/translations`. Für eine neue Sprache `templates.pot` nach `<Sprachcode>.po` kopieren, die `msgstr`-Zeilen ausfüllen und die Datei mit `msgfmt --check` prüfen.

## Optionsdatei

Die Optionen liegen in `mods/config/SoundSwitch/config.json`. Fehlt die Datei oder ist sie beschädigt, gelten die Standardwerte.

## Tests

Jede Version durchläuft vor der Veröffentlichung automatische Tests im Spiel, mit der Windows-Fassung unter Proton und mit der nativen Linux-Fassung. Wer einen Build von Hand prüfen will, geht die Prüfliste durch:

<a href="TESTING.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/testing-de.svg" height="36" alt="Prüfliste"></a>

## PLib

SoundSwitch enthält <a href="https://github.com/peterhaneve/ONIMods"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-plib.svg" height="24" align="absmiddle" alt="PLib"></a> von Peter Han, ebenfalls unter der <a href="../SoundSwitch/PLib-LICENSE.txt"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-license-de.svg" height="24" align="absmiddle" alt="MIT-Lizenz"></a>.

Der Build baut es in `SoundSwitch.dll` ein, Spieler brauchen also keinen zweiten Mod.
