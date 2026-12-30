<p align="center"><a href="TESTING.md">English</a> · <b>Deutsch</b></p>

# Prüfliste

Am besten mit der Kopie eines Spielstands oder einer neuen Kolonie. Der Sandbox-Modus (in den Spieloptionen erlauben, dann Umschalt+S) liefert Forschung, Material und sofortiges Bauen.

Wenn etwas schiefgeht, hilft das Protokoll:

- Windows: `%USERPROFILE%\AppData\LocalLow\Klei\Oxygen Not Included\Player.log`
- Linux: `~/.config/unity3d/Klei/Oxygen Not Included/Player.log`

| Nr. | Prüfung | Erwartet |
| --- | --- | --- |
| 1 | Spiel mit eingeschaltetem Mod starten | Kein Absturz; im Protokoll kein Fehler mit `SolidsInfiniteStorage` |
| 2 | **Baumenü:** „Basis“ öffnen, Bereich Lager | Unendlicher Lagerbehälter neben dem normalen, mit Symbol, Name, Beschreibung und Kosten |
| 3 | **Forschung:** Forschungsbaum öffnen | Das Gebäude gehört zu der Technologie, die den intelligenten Lagerbehälter freischaltet |
| 4 | Gebäude bauen | Sieht aus wie der normale Lagerbehälter; Duplikanten bauen es |
| 5 | **Filter:** ein Material auswählen | Duplikanten bringen nur dieses Material; nach dem Abwählen fällt es heraus |
| 6 | Kapazitätsfeld ansehen, dann eine Grenze eintippen | Es zeigt zuerst `1000000000` und nicht `1E+09`; Lieferungen enden an der Grenze |
| 7 | Umbenennen, Priorität ändern, Einstellungen auf einen normalen Behälter kopieren und zurück | Alles funktioniert in beide Richtungen |
| 8 | **Auto-Sweeper:** mit Strom in Reichweite aufstellen | Er füllt den Behälter; mit einem Förderbandlader entnimmt er auch Material |
| 9 | **Große Massen:** mehr als 2.200 t eines Materials einlagern (Sandbox) | Die angezeigte Masse stimmt und ist nie negativ; Lieferungen laufen weiter |
| 10 | **Speichern/Laden:** speichern, Spiel beenden, laden | Inhalt, Masse, Filter, Grenze, Name und Priorität sind unverändert |
| 11 | **Sprachwechsel:** Sprache umstellen und Spiel neu starten | Name, Beschreibung und Wirkung sind übersetzt; ohne passende Übersetzung Englisch |
| 12 | **Zerlegen:** einen Behälter mit mehr als 2.200 t abreißen | Kein Absturz; die Haufen ergeben zusammen die gelagerte Masse |
| 13 | 1, 2 und 10 mit und ohne DLCs wiederholen | Gleiche Ergebnisse |
| 14 | 1, 2 und 10 mit eingeschaltetem Mod **Mod Updater** (Steam-Workshop 2018291283) wiederholen | Gleiche Ergebnisse; beide Mods stehen in der Mod-Liste. Er aktualisiert nur Mods aus dem Steam-Workshop und lässt diesen in `mods/Dev` in Ruhe |

Bei 9 und 12 im Protokoll auch nach `FindNextChore found an entry` suchen. Der Autor eines anderen Mods mit sehr großen Behältern berichtet von diesem Fehler im Zusammenhang mit Auto-Sweepern.
