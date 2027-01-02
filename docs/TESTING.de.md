<p align="center"><a href="TESTING.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-en.svg" height="32" alt="English"></a> <a href="TESTING.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-de-active.svg" height="32" alt="Deutsch"></a></p>

# Prüfliste

Am besten mit der Kopie eines Spielstands oder einer neuen Kolonie. Der Sandbox-Modus (in den Spieloptionen erlauben, dann Umschalt+S) liefert Forschung, Material und sofortiges Bauen.

Wenn etwas schiefgeht, hilft das Protokoll:

- Windows: `%USERPROFILE%\AppData\LocalLow\Klei\Oxygen Not Included\Player.log`
- Linux: `~/.config/unity3d/Klei/Oxygen Not Included/Player.log`

| Nr. | Prüfung | Erwartet |
| --- | --- | --- |
| 1 | Spiel mit eingeschaltetem Mod starten | Kein Absturz; im Protokoll kein Fehler mit `SolidsInfiniteStorage` |
| 2 | **Baumenü:** „Basis“ öffnen, Bereich Lager | Unendliches Lager neben dem normalen, mit Symbol, Name, Beschreibung und Kosten |
| 3 | **Forschung:** Forschungsbaum öffnen | Das Gebäude gehört zu der Technologie, die den intelligenten Lagerbehälter freischaltet |
| 4 | Gebäude bauen | Zeigt ein Lager mit Gestein in Flüssigkeit und oben eine Annahme; Duplikanten bauen es |
| 5 | **Filter:** ein Material auswählen | Duplikanten bringen nur dieses Material; nach dem Abwählen fällt es heraus |
| 6 | Kapazitätsfeld ansehen, dann eine Grenze eintippen | Es zeigt zuerst `1000000000` und nicht `1E+09`; Lieferungen enden an der Grenze |
| 7 | Umbenennen, Priorität ändern, Einstellungen auf einen normalen Behälter kopieren und zurück | Filter und Priorität werden in beide Richtungen kopiert; das Unendliche Lager behält seine eigene Kapazitätsgrenze |
| 8 | **Auto-Sweeper:** mit Strom in Reichweite aufstellen | Er füllt den Behälter; mit einem Förderbandlader entnimmt er auch Material |
| 9 | **Große Massen:** mehr als 2.200 t eines Materials einlagern (Sandbox) | Die angezeigte Masse stimmt und ist nie negativ; Lieferungen laufen weiter |
| 10 | **Speichern/Laden:** speichern, Spiel beenden, laden | Inhalt, Masse, Filter, Grenze, Name und Priorität sind unverändert |
| 11 | **Sprachwechsel:** Sprache umstellen und Spiel neu starten | Name, Beschreibung und Wirkung sind übersetzt; ohne passende Übersetzung Englisch |
| 12 | **Zerlegen:** einen Behälter mit mehr als 2.200 t abreißen | Kein Absturz; die Haufen ergeben zusammen die gelagerte Masse |
| 13 | 1, 2 und 10 mit und ohne DLCs wiederholen | Gleiche Ergebnisse |
| 14 | 1, 2 und 10 mit eingeschaltetem Mod **Mod Updater** (Steam-Workshop 2018291283) wiederholen | Gleiche Ergebnisse; beide Mods stehen in der Mod-Liste. Er aktualisiert nur Mods aus dem Steam-Workshop und lässt diesen in `mods/Dev` in Ruhe |
| 15 | **Gleichzeitige Nutzung:** siehe <a href="#gleichzeitiges-ein--und-auslagern"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/inline-below-de.svg" height="24" align="absmiddle" alt="unten"></a> | Gesamtmasse vorher und nachher gleich; alle Aufträge laufen weiter |
| 16 | **Kühlkammer:** aus dem Menü „Nahrung“ bauen, Nahrung auswählen | Duplikanten und Auto-Sweeper füllen sie; hungrige Duplikanten essen daraus; die Frische der Nahrung sinkt nicht |
| 17 | **Verbinden:** Unendliches Lager und Kammern nebeneinander bauen, eines in der Mitte abreißen | Wände zwischen gleichen Nachbarn verschwinden und kommen wieder, zwischen Unendlichem Lager und Kammer bleibt eine Wand; jedes Gebäude behält eigenen Inhalt und eigene Filter |
| 18 | **Schutz:** Schleim und Eis in einem warmen Raum im Unendlichen Lager lagern | Der Schleim verliert keine Masse, das Eis schmilzt nicht |
| 19 | **Warenanzeige:** ein leeres Lager ansehen, füllen, leeren, speichern und laden | Gestein bzw. Nahrung hinter dem Glas ist nur zu sehen, solange etwas eingelagert ist |
| 20 | **Annahme:** Unendliches Lager und Kammer im Boden versenken, einen Auto-Sweeper aufstellen, der nur die obersten Felder erreicht | Duplikanten und Auto-Sweeper füllen und leeren beide über die Annahme |
| 21 | **Bewegter Innenraum:** drei Lager zu verschiedenen Zeiten nebeneinander bauen, wegschauen und zurück, das Spiel anhalten | Flüssigkeit und Nebel bewegen sich auch ohne Lieferung, an den Übergängen im Gleichschritt, und stehen bei Pause still |
| 22 | **Flaschen:** in einem Unendlichen Lager eine Flüssigkeit und ein Gas auswählen, eine Flasche und einen Kanister in die Nähe legen, eine Handpumpe in Reichweite; danach das Unendliche Lager abreißen | Duplikanten bringen Vorhandenes und holen nichts an der Pumpe; hinter dem Glas sind Flaschen zu sehen; nach dem Abriss liegen sie verschlossen auf einem Feld |
| 23 | **Einstellungen kopieren:** Unendliches Lager mit Feststoffen und Flaschen auf einen normalen Behälter, normaler Behälter auf eine Kühlkammer | Der Behälter übernimmt nur die Feststoffe; die Kammer lässt sich nicht als Ziel wählen und behält ihre Nahrung |
| 24 | **Umziehen:** ein gefülltes Lager verpacken, abreißen, woanders eines bauen und das Gefäß holen; zwischendurch speichern und laden | Ein Gefäß enthält alles, niemand benutzt den Inhalt, und nach dem Auspacken sind Masse, Temperatur und Frische unverändert (Nahrung hat −20 °C) |
| 25 | **Eier:** ein Ei einige Zyklen im Unendlichen Lager und eines in einem normalen Behälter lagern, dann beide herausnehmen | Nur das im normalen Behälter verliert Lebensfähigkeit; das andere zeigt „Ruht“ und brütet draußen weiter |
| 26 | **Klappe:** Duplikanten und ein Auto-Sweeper bringen etwas und holen einen Teil und einen ganzen Stapel, bei beiden Gebäuden; einen Auftrag mittendrin abbrechen | Alle zielen auf die Öffnung der Klappe; sie ist während der Arbeit offen, Waren fallen hinein oder fliegen heraus, danach schließt sie sich |
| 27 | **Kühlung:** warme Nahrung in einer Kammer einlagern, einen Teil herausnehmen und liegen lassen; einen Spielstand einer älteren Version laden | Das Fenster zeigt „Gespeicherte Temperatur: -20 °C“; alles darin erreicht sie mit der Zeit, große Haufen später, und behält sie, auch in einem heißen Raum; der Raum behält seine Temperatur; draußen ist Nahrung noch kalt und verdirbt anfangs langsamer |
| 28 | **Spieländerungen:** eine Kolonie mit vollen Lagern mit einer Fassung des Mods laden, der etwas fehlt (siehe Entwicklung) | Die Kolonie lädt, alles liegt in seinem Lager, eine Meldung erscheint, und nach dem Speichern lädt der heile Mod sie wieder |

Bei 9 und 12 im Protokoll auch nach `FindNextChore found an entry` suchen. Der Autor eines anderen Mods mit sehr großen Behältern berichtet von diesem Fehler im Zusammenhang mit Auto-Sweepern.

## Gleichzeitiges Ein- und Auslagern

Mehrere Duplikanten und Auto-Sweeper füllen und leeren gleichzeitig ein Unendliches Lager, und zwischendurch wechselt der Filter.

**Aufbau** (Sandbox, geschlossener Raum, mit Strom)

- Ein Unendliches Lager, Priorität 5, nur Obsidian ausgewählt. Nichts anderes in der Kolonie verbraucht Obsidian.
- Zwei normale Lagerbehälter, Priorität 7, nur Obsidian ausgewählt. Sie holen Material aus dem Unendlichen Lager.
- Ein Förderbandlader, Priorität 7, nur Obsidian ausgewählt. Seine Schiene endet in einer Förderbandrutsche, die das Material wieder in den Raum fallen lässt.
- Zwei Auto-Sweeper. Beide erreichen das Unendliche Lager, einer zusätzlich den Förderbandlader, der andere die Stelle unter der Rutsche.
- Mindestens vier Duplikanten mit sehr hoher Priorität für *Lagern*.
- Mindestens 300 t Obsidian: 250 t im Unendlichen Lager, der Rest auf dem Boden.

**Ablauf**

1. Pausieren. Das gesamte Obsidian zusammenzählen: alle Behälter, Förderbandlader, Schiene und Boden. Spiel speichern.
2. Zwei Zyklen mit dreifacher Geschwindigkeit laufen lassen. Duplikanten und beide Auto-Sweeper müssen dabei sichtbar gleichzeitig ein- und auslagern.
3. Während Lieferungen unterwegs sind, Obsidian am Unendlichen Lager abwählen, zehn Sekunden warten und wieder auswählen. Das fünfmal wiederholen.
4. Während laufender Lieferungen speichern, das Spiel beenden, laden und einen weiteren Zyklus laufen lassen.
5. Den Strom der Auto-Sweeper trennen, Obsidian überall abwählen und warten, bis niemand mehr etwas trägt. Pausieren und das gesamte Obsidian erneut zusammenzählen.

**Erwartet**

- Beide Summen stimmen auf 1 kg genau überein. Das Spiel selbst rundet beim Teilen und Zusammenlegen von Haufen um wenige Gramm.
- Kein Behälter und kein Haufen zeigt je eine negative Menge.
- Nach jedem Filterwechsel fällt das Material heraus, getragenes Obsidian wird abgelegt, und die Lieferungen beginnen von selbst wieder.
- Kein Duplikant und kein Auto-Sweeper bleibt untätig, solange es Obsidian zu bewegen gibt.
- `Player.log` enthält keine neue Zeile mit `[ERROR]`, insbesondere keine mit `FetchOrder error`, `Attempting to store` oder `FindNextChore found an entry`.
