<h1 align="center">SoundSwitch: Entwicklung</h1>

<p align="center"><a href="DEVELOPMENT.md">English</a> · <b>Deutsch</b></p>

Für Spieler gibt es die [README](../README.de.md).

## Voraussetzungen

[.NET SDK](https://dotnet.microsoft.com/download) ab Version 8 und ein installiertes Spiel.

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

Jede Version durchläuft vor der Veröffentlichung automatische Tests im Spiel, mit der Windows-Fassung unter Proton und mit der nativen Linux-Fassung. Wer einen Build von Hand prüfen will, geht die [Prüfliste](TESTING.de.md) durch.

## PLib

SoundSwitch enthält [PLib](https://github.com/peterhaneve/ONIMods) von Peter Han, ebenfalls unter der [MIT-Lizenz](../SoundSwitch/PLib-LICENSE.txt).

Der Build baut es in `SoundSwitch.dll` ein, Spieler brauchen also keinen zweiten Mod.
