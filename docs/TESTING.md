<p align="center"><a href="TESTING.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-en-active.svg" height="32" alt="English"></a> <a href="TESTING.de.md"><img src="https://raw.githubusercontent.com/SoulInfernoDE/oni_mods/main/assets/buttons/language-de.svg" height="32" alt="Deutsch"></a></p>

# Test checklist

Use a copy of a save or a new colony. Unless a step says otherwise, use the default options: hover sound off, click sound replaced with the hover sound.

If something goes wrong, the log helps:

- Windows: `%USERPROFILE%\AppData\LocalLow\Klei\Oxygen Not Included\Player.log`
- Linux, Proton: `~/.steam/debian-installation/steamapps/compatdata/457140/pfx/drive_c/users/steamuser/AppData/LocalLow/Klei/Oxygen Not Included/Player.log`
- Linux, native: `~/.config/unity3d/Klei/Oxygen Not Included/Player.log`

| No. | Check | Expected |
| --- | --- | --- |
| 1 | Start the game with the mod enabled and search the log for `SoundSwitch` | `Mod SoundSwitch initialized` with the version from `mod_info.yaml`, no errors |
| 2 | Open the Mods screen | SoundSwitch has an **Options** button, also together with other mods that change this screen, such as Mod Updater |
| 3 | Open the options | Readable texts in the game's language, nothing that starts with `STRINGS.` |
| 4 | Change an option and do **not** restart the game | The change takes effect at once |
| 5 | Move the mouse pointer over objects | Silent |
| 6 | Click an object | The hover sound, exactly once |
| 7 | Click a natural tile, for example coal, several times | The hover sound at the first click, then silent. Use a natural tile: next to a building there is always a gas on the same tile, so each click there selects the next object |
| 8 | Click repeatedly on a tile with several objects | Each click selects the next object and plays the hover sound |
| 9 | **Turn off click sound** on, **Turn off hover sound** off, then click an object | Silent, also right after the click |
| 10 | Turn all three options off | The game's own hover and click sounds |
| 11 | Restart the game and open the options | The last settings are still there |
| 12 | Spaced Out!: move the pointer over objects on the starmap and click them | As without the mod: hovering is silent, clicks keep the game's sound |
| 13 | While playing: press Escape, open **Options → Audio** | Three rows of SoundSwitch below the game's own options, in the game's language, nothing overlaps |
| 14 | Change one of these rows, close the window and click an object | The change takes effect at once; the **Mods** menu shows the same setting |
