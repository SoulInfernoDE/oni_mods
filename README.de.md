<h1 align="center">Solids Infinite Storage</h1>

<p align="center"><img src="assets/logo.svg" width="128" alt="Logo: ein Lagerbehälter voller Gestein mit einem Unendlichzeichen"></p>

<p align="center"><a href="README.md">English</a> · <b>Deutsch</b></p>

Ein Mod für [Oxygen Not Included](https://www.klei.com/games/oxygen-not-included), der einen Lagerbehälter mit praktisch unbegrenztem Platz für feste Materialien hinzufügt.

> **Stand:** automatische Tests im laufenden Spiel bestanden (Build 766861, Windows-Fassung unter Proton). In einer lange laufenden Kolonie noch nicht erprobt, deshalb bitte eine Kopie des Spielstands behalten.

## Was der Mod macht

- Fügt ein neues Gebäude hinzu, den **Unendlichen Lagerbehälter**. Es steht im Baumenü unter „Basis“ bei den Lagern, neben dem normalen Lagerbehälter, und wird zusammen mit dem intelligenten Lagerbehälter erforscht.
- Fasst 1.000.000 t (1.000.000.000 kg). Der normale Lagerbehälter fasst 20 t.
- Kostet 400 kg veredeltes Metall, braucht keinen Strom und ist 1 × 2 Felder groß.
- Nutzt die Lagerkomponenten des Spiels: Filter, Prioritäten, eigene Kapazitätsgrenze, Umbenennen, „Einstellungen kopieren“ und Auto-Sweeper funktionieren wie beim normalen Behälter.
- Nimmt dieselben Materialien auf wie der normale Lagerbehälter. Nahrung und Tiere nimmt er nicht auf.
- Verändert kein vorhandenes Gebäude und braucht keinen anderen Mod.
- Läuft mit und ohne DLCs.
- Sprachen: Englisch, Deutsch, vereinfachtes Chinesisch, Russisch, Koreanisch, Japanisch, Französisch, Spanisch und brasilianisches Portugiesisch. Die Übersetzungen sind noch nicht von Muttersprachlern geprüft; Verbesserungen sind willkommen.

## Gut zu wissen

- **Abriss:** Dabei fällt der gesamte Inhalt heraus, in Haufen von bis zu 100 t. Im Test stockte das Spiel bei 65.000 t weniger als eine Zehntelsekunde. Das ist mehr, als alle festen Kacheln einer ganzen Spaced-Out!-Sternengruppe wiegen. Nur ein komplett voller Behälter (10.000 Haufen) hält es etwa eine Minute an. Auto-Sweeper neben vielen losen Haufen bremsen das Spiel.
- **Kapazitätsregler:** Bei diesem Bereich umfasst ein Schritt des Reglers viele Tonnen. Besser den Wert in das Feld daneben eintippen.
- **Einstellungen kopieren** ändert nie die Kapazitätsgrenze eines Unendlichen Lagerbehälters. Beim Kopieren von einem normalen Behälter wird er also nicht auf 20 t begrenzt. In der Gegenrichtung wird die Grenze wie üblich übernommen.
- **Mod entfernen:** Die Behälter vorher leeren und abreißen. Ohne den Mod kennt das Spiel das Gebäude nicht, und der Inhalt geht verloren.
- **Sprachwechsel:** Er wirkt nach einem Neustart des Spiels.

## Voraussetzungen

- Oxygen Not Included ab Build 763796 (November 2026)
- Zum Selberbauen: [.NET SDK](https://dotnet.microsoft.com/download) ab Version 8 und ein installiertes Spiel

## Bauen

```bash
cd SolidsInfiniteStorage
dotnet build -c Release
```

Der fertige Mod liegt danach in `dist/SolidsInfiniteStorage`. Der Build sucht das Spiel unter Windows und Linux in den üblichen Steam-Ordnern. Liegt es woanders, `GamePath.props.example` nach `GamePath.props` kopieren und dort `OniManagedDir` auf den Ordner setzen, in dem `Assembly-CSharp.dll` liegt.

Die DLLs des Spiels sind urheberrechtlich geschützt. Sie werden nur aus der eigenen Installation gelesen und gehören nicht in dieses Repository.

## Installieren

Bauen und installieren in einem Schritt:

```bash
dotnet build -c Release -p:InstallMod=true
```

Oder den Ordner `dist/SolidsInfiniteStorage` selbst hierhin kopieren:

| System | Ordner |
| --- | --- |
| Windows | `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Dev\` |
| Linux | `~/.config/unity3d/Klei/Oxygen Not Included/mods/Dev/` |

Fehlt der Ordner `Dev`, einfach anlegen. Danach das Spiel starten, **Solids Infinite Storage** unter **Mods** einschalten und das Spiel neu starten.

Anschließend die [Prüfliste](docs/TESTING.de.md) durchgehen.

## Übersetzungen

Die Texte liegen in `SolidsInfiniteStorage/translations`. Für eine neue Sprache `templates.pot` nach `<Sprachcode>.po` kopieren, die `msgstr`-Zeilen ausfüllen und die Datei mit `msgfmt --check` prüfen. Die `<link="…">`-Marken unverändert lassen und nur den Text dazwischen übersetzen.

## Lizenz

[MIT](LICENSE). Bitte diesen Mod nicht in anderen Mods weiterverwenden, ohne auf das [ursprüngliche Repository](https://github.com/SoulInfernoDE/oni_mods) hinzuweisen.

Dies ist ein inoffizieller Mod. Oxygen Not Included ist eine Marke von Klei Entertainment.
