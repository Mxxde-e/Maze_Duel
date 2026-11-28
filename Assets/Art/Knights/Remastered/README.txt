KNIGHT REMASTER
===============
Blue and red Knights now use consistent 64x64 pixel frames with shaded armor and four-direction movement.

Atlas layout
Rows, from the top: down, left, right, up.
Columns: idle (4), walk (6), swing (7), shield (4).
Each atlas has 84 frames. Both teams together have 168 frames.
Import: 32 pixels per unit, Point filter, no compression, feet pivot (0.5, 0.09375).

Runtime
KnightDirectionalVisual reads the existing player facing and Rigidbody2D movement.
KnightAnimator forwards swing and shield actions to it. The old Animator is disabled only on upgraded Knights.
The same directional frame player is also used by the upgraded Heavy and Mage visuals. Combat damage and colliders are unchanged.
Start-screen and winner portraits use the updated Knight sprites.

Editable source
Source/generate_knight_v2.py draws the art deterministically; it does not modify the original images.
Rebuild atlases with: uv run --with pillow python Source/generate_knight_v2.py <output-folder>
Keep the frame layout and names when re-exporting so Unity sprite references remain stable.
The original artwork and animation clips remain available in the Knights folder.

