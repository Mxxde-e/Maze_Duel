PICKUPS - chest, powerup icons and effects
==========================================
Sprites/Chest      32x32   chest_closed_00..01 (idle shimmer) and chest_open_00..04 (opening; the last frame holds)
Sprites/Powerups   24x24   powerup_heal_00..03 and powerup_shield_00..03 (floating, glowing icons, loop)
Sprites/Effects    64x64   shield_bubble_00..03 (loops around a player) and heal_burst_00..05 (plays once)
Sheets/                    the same frames as sprite sheets
Editor/PickupSpriteSetup.cs  sets import settings (Point filter, 32 pixels per unit, pivots)
Source/generate_pickups.py   the Python that draws every frame

Suggested speeds:  chest idle 3 fps | chest open 10 fps (play once, hold last frame) | icons 6 fps loop |
                   shield bubble 8 fps loop | heal burst 12 fps (play once)

Pivots: chest = bottom centre, icons = centre, effects = feet line (same as the fighters, so an effect placed at a
player's position lines up with the player).

Setup
  1. Copy the "Pickups" folder into Assets/Art (so you get Assets/Art/Pickups).
  2. Run  Tools > Pickups > Fix Sprite Import Settings.
  The chest / powerup scripts and prefabs come next, once I've seen how your traps and arena maps work.
