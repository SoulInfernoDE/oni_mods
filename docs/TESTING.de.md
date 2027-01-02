<p align="center"><a href="TESTING.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-en.svg" height="32" alt="English"></a> <a href="TESTING.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-de-active.svg" height="32" alt="Deutsch"></a></p>

# Prüfliste

Am besten mit der Kopie eines Spielstands oder einer neuen Kolonie. Wenn nichts anderes dabeisteht, gelten die Standardoptionen: Hover-Geräusch aus, Klick-Geräusch durch das Hover-Geräusch ersetzt.

Wenn etwas schiefgeht, hilft das Protokoll:

- Windows: `%USERPROFILE%\AppData\LocalLow\Klei\Oxygen Not Included\Player.log`
- Linux, Proton: `~/.steam/debian-installation/steamapps/compatdata/457140/pfx/drive_c/users/steamuser/AppData/LocalLow/Klei/Oxygen Not Included/Player.log`
- Linux, nativ: `~/.config/unity3d/Klei/Oxygen Not Included/Player.log`

| Nr. | Prüfung | Erwartet |
| --- | --- | --- |
| 1 | Spiel mit eingeschaltetem Mod starten und im Protokoll nach `SoundSwitch` suchen | `Mod SoundSwitch initialized` mit der Version aus `mod_info.yaml`, keine Fehler |
| 2 | Mods-Bildschirm öffnen | SoundSwitch hat einen Knopf **Optionen**, auch zusammen mit anderen Mods, die diesen Bildschirm ändern, zum Beispiel Mod Updater |
| 3 | Optionen öffnen | Lesbare Texte in der Spielsprache, nichts, was mit `STRINGS.` beginnt |
| 4 | Eine Option ändern und das Spiel **nicht** neu starten | Die Änderung wirkt sofort |
| 5 | Mit dem Mauszeiger über Objekte fahren | Still |
| 6 | Ein Objekt anklicken | Das Hover-Geräusch, genau einmal |
| 7 | Einen natürlichen Block, zum Beispiel Kohle, mehrmals anklicken | Beim ersten Klick das Hover-Geräusch, danach still. Bitte einen natürlichen Block nehmen: Bei Gebäuden liegt immer auch ein Gas auf dem Feld, dort wählt jeder Klick das nächste Objekt |
| 8 | Mehrmals auf ein Feld mit mehreren Objekten klicken | Jeder Klick wählt das nächste Objekt und spielt das Hover-Geräusch |
| 9 | **Klick-Geräusch ausschalten** an, **Hover-Geräusch ausschalten** aus, dann ein Objekt anklicken | Still, auch direkt nach dem Klick |
| 10 | Alle drei Optionen ausschalten | Die eigenen Hover- und Klick-Geräusche des Spiels |
| 11 | Spiel neu starten und die Optionen öffnen | Die letzten Einstellungen sind noch da |
| 12 | Spaced Out!: auf der Sternenkarte über Objekte fahren und sie anklicken | Wie ohne den Mod: beim Überfahren still, Klicks behalten das Geräusch des Spiels |
| 13 | Im laufenden Spiel Escape drücken und **Optionen → Audio** öffnen | Drei Zeilen von SoundSwitch unter den Optionen des Spiels, in der Spielsprache, nichts überlappt |
| 14 | Eine dieser Zeilen ändern, das Fenster schließen und ein Objekt anklicken | Die Änderung wirkt sofort; das Menü **Mods** zeigt dieselbe Einstellung |
