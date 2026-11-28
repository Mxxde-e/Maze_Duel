HEAVY AND MAGE REMASTER
======================
Original code-authored 64x64 pixel art matching the Knight remaster, blue and red teams.
Four directions: down, left, right, up. All use a fixed feet pivot (0.5, 6/64), 32 PPU, Point filtering and no compression.
Heavy: 4 idle, 6 walk, 7 melee and 4 shield frames per direction (84 per team).
Mage: 4 idle, 6 walk and 6 cast frames per direction; the final four slots are reserved idle poses, not a shield ability (80 per team).

KnightDirectionalVisual is the shared frame player for all three fighters. The name is retained so existing Knight component references remain valid.
MageCaster uses PlayCast and releases the fireball exactly once at 0.3 seconds. Legacy Animator event support remains for non-remastered prefabs.
Original animation controllers are retained but disabled on remastered fighter visuals. Mage SpriteFacing is disabled because direction is drawn into the new frames.
Selection and winner portraits are updated. Damage, health, movement speed, cooldowns and collider sizes are unchanged.

Source
Source/generate_heavy_mage_v2.py uses shared palette constants from Source/generate_knight_v2.py.
Rebuild: uv run --with pillow python Source/generate_heavy_mage_v2.py <output-folder>
Keep the frame layout and existing Unity sprite metadata when replacing PNGs so references remain stable.
