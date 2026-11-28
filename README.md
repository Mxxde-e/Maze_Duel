# Maze Duel

A 2D top-down sword-fighting game built in Unity with C#. Two players share one keyboard, navigate a stone maze, and fight until one player's health reaches zero.

## Current playable features

- Independent movement, sword attacks, and shield blocking for two players.
- Each player can choose Knight (balanced sword and shield), Mage (ranged fireballs, no shield), or Heavy (slower, stronger melee and shield).
- Four-direction idle, walking and combat poses for Knight, Heavy and Mage, with six-frame walk cycles and fireball sounds.
- Health bars, winner portraits, and a Play Again button.
- Optional player names shown beside health bars and on the winner screen.
- Escape-key pause menu with Resume, Restart, Quit, and fighter-specific controls.
- Background music.
- Four spike traps placed randomly each round on clear floor cells away from starting positions.
- Short physics-based knockback on unblocked sword and fireball hits.

This version is local multiplayer: both players use the same computer and keyboard. Online multiplayer is not implemented.

## How to play

1. Choose Knight, Mage, or Heavy for each player. Enter names, or leave them blank to use Player 1 and Player 2. Names are limited to 16 characters.
2. Click **Start Match**. Movement and attacks are disabled while entering names.
3. Reduce the opponent's health to zero to win.
4. Click **Play Again** (or **Restart** while paused) to restart with the same names and fighters, full health, and the saved starting positions.

| Action | Player 1 | Player 2 |
|---|---|---|
| Move | WASD | Arrow keys |
| Sword attack / cast fireball | T | Comma (,) |
| Shield (Knight only) | Y | Period (.) |
| Pause / resume | Escape (shared) | Escape (shared) |

Knights cannot attack while shielding. Their shields block swords and fireballs from all directions. Mages have ranged attacks but no shield. Knight sword hits deal 10 damage; Heavy hits deal 20 with a longer cooldown. Fireballs deal 15, with a 0.8-second casting cooldown. Knight has 100 HP, Mage 80 HP, and Heavy 150 HP. The pause menu freezes gameplay and disables movement and attacks; the music continues. Quit closes a built game or stops Play mode in Unity. The controls still need ergonomic testing with two players.

## Spike traps and knockback

Trap plates flash amber for 1.25 seconds before raising their spikes for 0.65 seconds. Each activation deals 12 damage to either player at most once. Shields do not block floor hazards. Traps retract for a random cooldown, freeze while paused, stop dealing damage after the round ends, and are placed again when restarting.

Unblocked sword and fireball hits briefly push the opponent away. Walls stop the push; normal movement resumes afterward. Blocking prevents both weapon damage and knockback.

## Open the Unity project

1. Clone the repository.
2. Install **Unity Editor 6000.6.2f1** through Unity Hub.
3. Add the cloned project folder in Unity Hub and open it.
4. Wait for assets to import, then open `Assets/Scenes/MainMaze.unity`.
5. Press Play.

## Windows build

The local Windows build is placed in `Builds/Windows/`. Run `MazeDuel.exe` from that folder. Keep all accompanying folders and DLLs together when sharing it. Builds are excluded from Git; they do not appear automatically when someone clones the repository.

## Planned / not implemented in this version

Chest spawning and power-up collection, map rotation, dash, ranged pickups, and stamina-based attacks remain development ideas. A chest sprite or an unused stamina script does not mean its gameplay system is complete. Teammates may have newer work on separate branches or devices; integrate and test it before updating this list.

## Credits

- Dungeon artwork: [Lowbit Lab - Stone Crypt free sample](https://lowbitlab.itch.io/pixel-dungeon-tileset).
- Knight artwork and animations: project team contribution.
- Music: [Chiptune Battle Music by pmiller](https://opengameart.org/content/chiptune-battle-music), listed as CC0.
- Title font: [Press Start 2P](https://fonts.google.com/specimen/Press+Start+2P).
- UI text uses TextMesh Pro and its supplied font resources.

Third-party assets retain their original licenses. The dungeon license's restrictions on raw-file redistribution must be resolved before publishing an editable source repository; no blanket open-source license is granted for third-party assets.



