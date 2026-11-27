# Maze Duel

A 2D top-down sword-fighting game built in Unity with C#. Two players share one keyboard, navigate a stone maze, and fight until one player's health reaches zero.

## Current playable features

- Independent movement, sword attacks, and shield blocking for two players.
- Knight sprites and attack/shield animations.
- Health bars, winner portraits, and a Play Again button.
- Optional player names shown beside health bars and on the winner screen.
- Escape-key pause menu with Resume and a controls reference.
- Background music.

This version is local multiplayer: both players use the same computer and keyboard. Online multiplayer is not implemented.

## How to play

1. Enter player names on the setup screen, or leave them blank to use Player 1 and Player 2. Names are limited to 16 characters.
2. Click **Start Match**. Movement and attacks are disabled while entering names.
3. Reduce the opponent's health to zero to win.
4. Click **Play Again** to restart the round with the same names, full health, and the saved starting positions.

| Action | Player 1 | Player 2 |
|---|---|---|
| Move | WASD | Arrow keys |
| Attack | T | Comma (,) |
| Shield | Y | Period (.) |
| Pause / resume | Escape (shared) | Escape (shared) |

Players cannot attack while shielding. Shields currently block attacks from all directions. The pause menu freezes gameplay and disables movement and attacks; the music continues. Player 1 uses the revised T/Y action keys; the layout needs further ergonomic testing with two players.

## Open the Unity project

1. Clone the repository.
2. Install **Unity Editor 6000.6.2f1** through Unity Hub.
3. Add the cloned project folder in Unity Hub and open it.
4. Wait for assets to import, then open `Assets/Scenes/MainMaze.unity`.
5. Press Play.

## Windows build

The local Windows build is placed in `Builds/Windows/`. Run `MazeDuel.exe` from that folder. Keep all accompanying folders and DLLs together when sharing it. Builds are excluded from Git; they do not appear automatically when someone clones the repository.

## Planned / not implemented in this version

Chest spawning and power-up collection, map rotation, hazards, dash, selectable builds, ranged pickups, and stamina-based attacks remain development ideas. A chest sprite or an unused stamina script does not mean its gameplay system is complete. Teammates may have newer work on separate branches or devices; integrate and test it before updating this list.

## Credits

- Dungeon artwork: [Lowbit Lab - Stone Crypt free sample](https://lowbitlab.itch.io/pixel-dungeon-tileset).
- Knight artwork and animations: project team contribution.
- Music: [Chiptune Battle Music by pmiller](https://opengameart.org/content/chiptune-battle-music), listed as CC0.
- Title font: [Press Start 2P](https://fonts.google.com/specimen/Press+Start+2P).
- UI text uses TextMesh Pro and its supplied font resources.

Third-party assets retain their original licenses. The dungeon license's restrictions on raw-file redistribution must be resolved before publishing an editable source repository; no blanket open-source license is granted for third-party assets.
