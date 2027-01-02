<h1 align="center">SoundSwitch</h1>

<p align="center"><a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3758626493"><img src="assets/logo.svg" width="128" alt="Logo: ein Lautsprecher mit Schallwellen, ein Schalter und ein Mauszeiger"></a></p>

<p align="center"><a href="README.md">English</a> · <b>Deutsch</b></p>

Ein Mod für [Oxygen Not Included](https://www.klei.com/games/oxygen-not-included), der das Geräusch ausschaltet, das immer dann ertönt, wenn der Mauszeiger über ein Objekt fährt. In einer großen Basis ist es fast ununterbrochen zu hören.

<p align="center"><a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3758626493"><img src="https://github.com/user-attachments/assets/f54cfb67-c145-4b59-bd80-2d7cc850dc7f" width="640" alt="Vorschau: Hover-Geräusch aus, Klick-Geräusch an"></a></p>

> **Stand:** Der Mod ist im [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3758626493). Jede Version durchläuft vor der Veröffentlichung automatische Tests im Spiel, mit der Windows-Fassung unter Proton und mit der nativen Linux-Fassung.

## Optionen

Im laufenden Spiel: Escape drücken und **Optionen → Audio** öffnen. Die drei Optionen stehen unter denen des Spiels. Im Hauptmenü gibt es sie auch unter **Mods**, mit dem Knopf **Optionen** neben SoundSwitch. Beide Stellen zeigen dieselben Einstellungen, und Änderungen wirken sofort.

| Option | Standard | Wirkung |
| --- | --- | --- |
| Hover-Geräusch ausschalten | an | Kein Geräusch, wenn der Mauszeiger über Objekte fährt |
| Klick-Geräusch ausschalten | aus | Beim Auswählen eines Objekts ist nichts zu hören |
| Klick-Geräusch durch Hover-Geräusch ersetzen | an | Spielt beim Auswählen eines Objekts das Hover-Geräusch ab; ohne Wirkung, solange das Klick-Geräusch ausgeschaltet ist |

## Gut zu wissen

- Die Sternenkarte von Spaced Out! bleibt, wie sie ist: Das Spiel spielt dort kein Hover-Geräusch, und Klicks behalten ihr Geräusch. Auch Schaltflächen und Menüs behalten ihre Geräusche.
- Die Optionen liegen in `mods/config/SoundSwitch/config.json` und bleiben bei Updates erhalten. Fehlt die Datei oder ist sie beschädigt, gelten die Standardwerte.
- Immer nur eine Fassung des Mods einschalten. Sind eine lokale und eine Workshop-Fassung gleichzeitig aktiv, bleibt das Ersatzgeräusch aus, und geänderte Optionen wirken womöglich nur teilweise.
- Läuft mit und ohne DLCs.
- Sprachen: Englisch, Deutsch, vereinfachtes Chinesisch, Russisch, Koreanisch, Japanisch, Französisch, Spanisch und brasilianisches Portugiesisch. Die Übersetzungen sind noch nicht von Muttersprachlern geprüft; Verbesserungen sind willkommen.
- Ein Sprachwechsel wirkt nach einem Neustart des Spiels.

## Voraussetzungen

- Oxygen Not Included ab Build 766861 (Dezember 2026); funktioniert zusammen mit dem Mod Updater
- Zum Selberbauen: [.NET SDK](https://dotnet.microsoft.com/download) ab Version 8 und ein installiertes Spiel

## Installieren

Am einfachsten im [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3758626493) abonnieren. Für eine Installation von Hand den Ordner `SoundSwitch` in den Ordner des Spiels für lokale Mods kopieren. Liegt dort noch eine ältere Version, diese vorher löschen; die Optionen bleiben erhalten.

| System | Ordner |
| --- | --- |
| Windows | `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Local\` |
| Linux, Proton | `~/.steam/debian-installation/steamapps/compatdata/457140/pfx/drive_c/users/steamuser/Documents/Klei/OxygenNotIncluded/mods/Local/` |
| Linux, nativ | `~/.config/unity3d/Klei/Oxygen Not Included/mods/Local/` |

Der Anfang des Proton-Pfads hängt davon ab, wo Steam installiert ist. Danach das Spiel starten, **SoundSwitch** unter **Mods** einschalten und das Spiel neu starten.

Anschließend die [Prüfliste](docs/TESTING.de.md) durchgehen.

## Bauen

```bash
cd SoundSwitch
dotnet build -c Release
```

Der fertige Mod liegt danach in `dist/SoundSwitch`. Mit `-p:InstallMod=true` kopiert der Build ihn auch in den Mod-Ordner des Spiels. Der Build sucht das Spiel unter Windows und Linux in den üblichen Steam-Ordnern. Liegt es woanders, `GamePath.props.example` nach `GamePath.props` kopieren und dort `OniManagedDir` auf den Ordner setzen, in dem `Assembly-CSharp.dll` liegt.

Die DLLs des Spiels sind urheberrechtlich geschützt. Sie werden nur aus der eigenen Installation gelesen und gehören nicht in dieses Repository.

## Übersetzungen

Die Texte liegen in `SoundSwitch/translations`. Für eine neue Sprache `templates.pot` nach `<Sprachcode>.po` kopieren, die `msgstr`-Zeilen ausfüllen und die Datei mit `msgfmt --check` prüfen.

## Lizenz

[MIT](LICENSE). Bitte diesen Mod nicht in anderen Mods weiterverwenden, ohne auf das [ursprüngliche Repository](https://github.com/SoulInfernoDE/oni_mods) hinzuweisen.

SoundSwitch enthält [PLib](https://github.com/peterhaneve/ONIMods) von Peter Han, ebenfalls unter der [MIT-Lizenz](SoundSwitch/PLib-LICENSE.txt).

Dies ist ein inoffizieller Mod. Oxygen Not Included ist eine Marke von Klei Entertainment.
