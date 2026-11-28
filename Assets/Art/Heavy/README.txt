HEAVY SOLDIER
=============
Sprites/Blue, Sprites/Red   64x64 frames (blue drawn facing right, red drawn facing left; same feet pivot as the knights)
Sheets/                     the same frames as sprite sheets
Editor/HeavySetup.cs        one-click importer / animation / prefab builder (finds its own folder)
Source/                     the Python that draws every frame

Animations (same names as the knights, so KnightAnimator / KnightVisualInput / PlayerAttack just work)
  Idle 4 @ 5 fps (loops) | Swing 7 @ 12 fps (overhead smash, impact on frame 4) | Shield 4 @ 10 fps (last frame holds)

Setup
  1. Copy the "Heavy" folder into Assets/Art (so you get Assets/Art/Heavy).
  2. Run  Tools > Heavy > Build Heavy Soldier  and check the Console says which folder it used.
  3. Prefabs appear in Heavy/Prefabs: HeavyBlue (P1) and HeavyRed (P2). Each already has SpriteRenderer, Animator,
     KnightAnimator and KnightVisualInput (shield key + sprite flip set for its player).
  Heavy stats (slower, tougher, harder hits) are set on the player's FighterLoadout, not on the prefab.
