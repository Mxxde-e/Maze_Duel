# Maze Duel

A local two-player dungeon arena game built with **Unity and C#**. Share a keyboard, choose your fighters, and battle through stone mazes filled with spike traps. Reduce your opponent's health to zero to win the round.

![Maze Duel gameplay with sword slashes and shield effects](Documentation/Screenshots/gameplay.png)

## Features

- **Three fighters:** Knight, Mage, and Heavy, each with different health, movement speed, and attacks.
- **Three arenas:** Stone Crypt, Four Pillars, and Split Keep, with manual selection or a Random option.
- **Stamina:** attacks, fireballs, and held shields consume stamina, which recovers between exchanges.
- **Chest rewards:** timed chest spawns offer health restoration, a temporary shield, or a speed boost.
- **Audio settings:** separate music and sound-effect volume sliders with saved settings.
- **Combat feedback:** animated sword crescents, glowing shields, block flashes, hit sparks, hurt sounds, red damage flashes, camera shake, and knockback.
- **Dungeon environments:** a central crest, 14 spike traps per arena, torches, stone framing, and decorative props.
- **Player setup:** optional custom names, fighter previews, and controls that match the selected fighter.
- **Round flow:** health bars, winner portraits, rematches, arena changes, and a pause menu with Resume, Restart, and Main Menu.
- **Pixel-art presentation:** four-direction character animations, pixel-style headings, and background music.

The game is a playable prototype in active development. Multiplayer currently uses one computer and one keyboard.

## Screenshots

| Fighter and arena selection | Round results |
| --- | --- |
| ![Main menu with fighter selection, player names, and four arena choices](Documentation/Screenshots/main-menu.png) | ![Winner screen with Play Again and Change Arena buttons](Documentation/Screenshots/round-over.png) |

## How to play

1. Choose **Knight**, **Mage**, or **Heavy** for each player.
2. Enter player names, or leave the fields blank for **Player 1** and **Player 2**. Names support up to 16 characters.
3. Select an arena or choose **Random**, then click **Start Match**.
4. Use the maze for cover, avoid the trap warnings, and defeat the other player.
5. After the round, choose **Play Again** for a rematch or **Change Arena** to return to the setup menu.

### Controls

| Action | Player 1 | Player 2 |
| --- | --- | --- |
| Move | W / A / S / D | Arrow keys |
| Sword attack / cast fireball | T | Comma ( , ) |
| Hold shield (Knight and Heavy) | Y | Period ( . ) |
| Pause / resume | Escape | Escape |

Knight and Heavy shields block sword attacks and fireballs, and prevent attacks while held. Mages use ranged fireballs and do not have shields. Shields do not protect against spike traps.

### Fighters

| Fighter | Health | Play style |
| --- | --- | --- |
| Knight | 100 HP | Balanced movement, sword attacks, and shield blocking. |
| Mage | 80 HP | Ranged fireballs with brief aim assist and a straight final approach; no held shield. |
| Heavy | 150 HP | Slower movement, stronger melee attacks, a longer attack cooldown, and shield blocking. |

### Stamina and fireballs

Each fighter starts with 100 stamina. A sword swing costs 25, a fireball costs 30, and holding a shield drains 25 per second. Regeneration restores 20 per second after a one-second delay. At zero stamina, attacks and held shields become unavailable until stamina recovers to 30. A small bar below the fighter shows spent stamina and turns red during exhaustion.

Mage fireballs briefly curve toward a visible opponent near their firing direction, leading the opponent's movement. Steering lasts up to 0.75 seconds and ends once the fireball is within 1.65 units of the opponent. The final approach is straight, giving the opponent an opportunity to dodge. Solid cover blocks aim assist, and held shields can block the projectile.

### Chests and power-ups

The first chest appears five seconds into the match. Later spawn attempts occur every 15-20 seconds, with at most three unopened chests at a time. Uncollected chests expire after 25 seconds; opened chests remain briefly before disappearing.

Walk into a chest to open it and receive one of three rewards.

| Reward | Effect |
| --- | --- |
| Health | Restore health to the fighter's maximum. |
| Speed | Move 50% faster for six seconds. |
| Shield | Gain damage protection for five seconds. |

### Arenas and hazards

| Arena | Layout |
| --- | --- |
| Stone Crypt | The original maze, with twisting lanes and close combat. |
| Four Pillars | A more open center, four bastions, and broad flanking routes. |
| Split Keep | Offset strongholds and winding routes around the center. |

Every arena includes the central crest and **14 individually placed spike traps**. Trap locations stay fixed within each map; their activation timing varies. Amber warnings appear before the spikes rise. Each activation deals **12 damage** to a player at most once.

**Random** selects an arena when each round starts, including after a rematch or restart. The same arena can be selected again.

### Pause and rematches

- **Resume** continues the current match.
- **Restart** resets the round with the same fighters and player names. A fixed arena stays selected; Random makes a fresh selection.
- **Main Menu** leaves the match and returns to fighter and arena selection without closing the game.
- **Play Again** starts another round with full health and reset spawn positions.

The settings panel provides separate music and sound-effect volume controls and remembers them between sessions. Quit Game closes the standalone application. Pausing freezes gameplay while the background music continues. In the Unity Editor, use the **Stop** square to end Play mode.

## Play the Windows build

Extract the entire build ZIP, open the extracted folder, and launch `Maze_Duel.exe`. Keep the executable together with `Maze_Duel_Data`, `UnityPlayer.dll`, `MonoBleedingEdge`, and the other supplied runtime files.

## Run the project

**Required Unity Editor:** `6000.6.2f1` (Unity 6.6).

1. Clone this repository:

   ```bash
   git clone https://github.com/Mxxde-e/Maze_Duel.git
   ```

2. Install the matching Editor version through **Unity Hub**.
3. Add the cloned project folder to Unity Hub and open it.
4. Allow Unity to restore packages and import assets.
5. Open `Assets/Scenes/MainMaze.unity` and press **Play**.
6. Click the **Game** view before using the keyboard controls.

The project uses the **Universal Render Pipeline**, **2D Tilemaps**, **Input System**, and **TextMesh Pro**. Dependencies are declared in `Packages/manifest.json`.

## Build

Use Unity's **Build Profiles** window to create a Windows build with `Assets/Scenes/MainMaze.unity` included. A suitable output folder is `Builds/Windows-Final/`.

Run the generated executable and keep its accompanying data folders and DLLs together when sharing the build. Build output is excluded from Git, so cloning this repository provides the source project rather than a playable executable. Create a fresh build to include the latest changes.

## Project structure

```text
Assets/
  Art/             Character sprites, dungeon artwork, and visual effects
  Audio/           Music and sound effects
  Scenes/          MainMaze and project scenes
  Scripts/         Combat, movement, health, traps, map selection, and round flow
  Tiles/           Tile assets used by the arenas
  UI/              Fonts and UI resources
Documentation/     Screenshots and project notes
Packages/          Unity package dependencies
ProjectSettings/   Unity project configuration
```

The three arenas are grouped under **ArenaMaps** in `MainMaze`. Only the selected arena is active during play.

## Credits and asset licenses

- Dungeon tiles: [Lowbit Lab - Stone Crypt free sample](https://lowbitlab.itch.io/pixel-dungeon-tileset).
- Music: [Chiptune Battle Music by pmiller](https://opengameart.org/content/chiptune-battle-music).
- Pixel font: [Press Start 2P](https://fonts.google.com/specimen/Press+Start+2P).
- UI text rendering: TextMesh Pro and its supplied font resources.

Third-party assets retain their original licenses. The dungeon asset license restricts redistribution of the raw assets as an asset pack, tileset, or template; see [the included license](Assets/Art/Dungeon/LowbitLab-LICENSE.txt). No blanket open-source license is granted for third-party assets.
