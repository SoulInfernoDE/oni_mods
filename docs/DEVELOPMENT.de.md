<p align="center"><a href="DEVELOPMENT.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-en.svg" height="32" alt="English"></a> <a href="DEVELOPMENT.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-de-active.svg" height="32" alt="Deutsch"></a></p>

# Entwicklung

<a href="../README.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/guide-de.svg" height="36" alt="Anleitung"></a>

## Bauen

Nötig sind das <a href="https://dotnet.microsoft.com/download"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-dotnet.svg" height="24" align="absmiddle" alt=".NET SDK"></a> ab Version 8 und ein installiertes Spiel ab Build 766861.

```bash
cd SolidsInfiniteStorage
dotnet build -c Release
```

Der fertige Mod liegt danach in `dist/SolidsInfiniteStorage`. Der Build sucht das Spiel unter Windows und Linux in den üblichen Steam-Ordnern. Liegt es woanders, `GamePath.props.example` nach `GamePath.props` kopieren und dort `OniManagedDir` auf den Ordner setzen, in dem `Assembly-CSharp.dll` liegt.

Die DLLs des Spiels sind urheberrechtlich geschützt. Sie werden nur aus der eigenen Installation gelesen und gehören nicht in dieses Repository.

## Eigene Fassung installieren

In einem Schritt bauen und installieren:

```bash
dotnet build -c Release -p:InstallMod=true
```

Oder den Ordner `dist/SolidsInfiniteStorage` selbst hierhin kopieren:

| System | Ordner |
| --- | --- |
| Windows | `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Dev\` |
| Linux | `~/.config/unity3d/Klei/Oxygen Not Included/mods/Dev/` |

Fehlt der Ordner `Dev`, einfach anlegen. Danach das Spiel starten, **Infinite Storage &amp; Food Chamber** unter **Mods** einschalten und das Spiel neu starten.

## Wo was liegt

Alles liegt in `SolidsInfiniteStorage`:

| Datei | Aufgabe |
| --- | --- |
| `Mod.cs`, `Patches.cs` | Start des Mods und die Eingriffe ins Spiel |
| `Compatibility.cs`, `LimitedNotice.cs`, `LostNotice.cs` | Was nach einer Änderung des Spiels passiert, siehe unten |
| `InfiniteBuilding.cs`, `InfiniteStorageConfig.cs`, `InfiniteFoodStorageConfig.cs` | Die beiden Gebäude |
| `Intake.cs`, `Hatch.cs`, `Interior.cs` | Annahme auf dem obersten Feld, Klappe, bewegter Innenraum |
| `Bottles.cs`, `RestingEggs.cs`, `Cooling.cs` | Flaschen und Kanister, Eier, Kühlung der Nahrung |
| `PackContents.cs`, `FetchContainer.cs`, `TransportContainer.cs` | Umzug eines Lagers samt Inhalt |
| `PileDropper.cs`, `CapacityLimitKeeper.cs`, `FormerName.cs` | Abriss, kopierte Einstellungen, Lager älterer Versionen |

## Wenn sich das Spiel ändert

Das Spiel schaltet einen Mod ab, sobald einer seiner Eingriffe scheitert, und ein Lager ohne seinen Mod ist mit dem nächsten Speichern verloren. Deshalb wird jeder Teil dieses Mods beim Start des Spiels einzeln ausprobiert: `Compatibility.cs` liest den Code jeder Klasse und schlägt alles nach, was sie benutzt. Fehlt etwas, scheitert das. Danach werden die Eingriffe einzeln angewendet. Vorab übersetzt wird der Code absichtlich nicht: Fehlt dabei etwas, kann das ganze Spiel abstürzen. Was nicht passt, bleibt aus, `Player.log` nennt den Grund in einer Zeile mit `[SolidsInfiniteStorage]`, und der Spieler bekommt eine Meldung. Jedes Gebäude und jeder Eintrag im Spielstand bleibt, wie er ist.

| Teil | Wenn er nicht passt |
| --- | --- |
| Anlegen der Gebäude, Transportgefäß | Zweiter Weg über die Namen der Parameter. Scheitert auch der, warnt bei einem fehlenden Gefäß eine andere Meldung vor dem Speichern (`LostNotice.cs`). Bei einem fehlenden Gebäude zeigt das Spiel sein eigenes Fehlerfenster und beendet sich. |
| Entnahme | Bis zu einem Update kann niemand etwas herausnehmen. Alles bleibt sicher, und beim Abriss fällt es wie gewohnt heraus. |
| Filter | Alles bleibt im Lager, auch was nicht ausgewählt ist |
| Schutz des Inhalts, Kapazität und andere Einstellungen | Nur diese Einstellung bleibt beim Standard des Spiels. Ohne den Schutz verdirbt, schmilzt und gast Ware wie im normalen Behälter. |
| Texte | Englisch statt der gewählten Sprache |
| Baumenü, Forschung | Die Gebäude lassen sich dort nicht bauen oder brauchen keine Forschung. Vorhandene funktionieren. |
| Gelagerte Masse | Über 2.147 t ist die angezeigte Masse falsch. Verloren geht nichts. |
| Kapazitätsfeld | Zeigt `1E+09` statt der ausgeschriebenen Zahl |
| Annahme | Gebracht und geholt wird am untersten Feld. Im Boden versenkte Lager sind bis zu einem Update nicht erreichbar. |
| Lieferungen und Suche der Auto-Sweeper | Sie erreichen nur Lager, deren unterstes Feld sie erreichen |
| Klappe | Steuerung des Spiels: Sie bewegt sich erst, wenn alles vorbei ist |
| Innenraum | Hinter dem Glas ist nichts zu sehen |
| Flaschen | „Alles“ wählt auch Flaschen, neue werden von selbst ausgewählt, oder ein normaler Behälter übernimmt sie beim Kopieren der Einstellungen |
| Ruhende Eier | Ein zweiter Weg springt ein. Erst wenn auch der scheitert, verlieren Eier Lebensfähigkeit wie im normalen Behälter. |
| Kühlung | Nahrung behält ihre Temperatur, verdirbt aber nicht |
| Abriss | Das Spiel lässt den Inhalt selbst fallen: langsamer bei Tausenden Haufen, und Gas entweicht aus den Kanistern |
| Verpacken, Holen | Die Knöpfe fehlen. Ein vorhandenes Gefäß behält seinen Inhalt. |
| Kapazitätsgrenze, früherer Name | Beim Kopieren der Einstellungen wird auch die Grenze übernommen; Lager älterer Versionen behalten ihren früheren Namen |

Die Grenze sind Typen des Spiels, von denen eine Klasse dieses Mods abgeleitet ist oder die sie in einem Feld hält: Verschwindet so einer ganz, kann das Spiel den Mod nicht laden, und die Lager fehlen. Dann nicht speichern.

## Testen

<a href="TESTING.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/testing-de.svg" height="36" alt="Prüfliste"></a>

## Grafik

Beide Gebäude zeichnet `assets/kanim/build_kanim.py`, das auch die Animationsdateien schreibt. Es braucht Python und `rsvg-convert`:

```bash
python3 assets/kanim/build_kanim.py SolidsInfiniteStorage/anim/assets
```

`assets/kanim/build_preview.py` zeichnet aus denselben Teilen ein stehendes Vorschaubild. Das animierte ist mit den Skripten in `assets/preview` im Spiel gefilmt. Texte und Bildschirmfotos für die Workshop-Seite liegen in `workshop`.

## Übersetzungen

Die Texte liegen in `SolidsInfiniteStorage/translations`. Für eine neue Sprache `templates.pot` nach `<Sprachcode>.po` kopieren, die `msgstr`-Zeilen ausfüllen und die Datei mit `msgfmt --check` prüfen. Die `<link="…">`-Marken unverändert lassen und nur den Text dazwischen übersetzen.
