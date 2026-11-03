KNIGHTS - blue (P1) and red (P2) sprite set
============================================

Contents
  Sprites/Blue, Sprites/Red   individual 64x64 PNG frames (blue faces right, red faces left)
  Sheets/                     the same frames as sprite sheets (rows: idle, swing, shield)
  Editor/KnightSetup.cs       one-click importer / animation builder
  Scripts/KnightAnimator.cs   Swing() and SetShield(bool) - call these from your input code
  Scripts/KnightTestInput.cs  optional test keys (P1: F swing, G shield / P2: J swing, K shield)
  Source/generate_knights.py  the Python script that draws every frame (change colours/poses, re-run)

Animations (frames @ fps)
  Idle    4 @ 6    loops
  Swing   7 @ 14   plays once (wind-up, slash arc, follow-through) then returns to Idle
  Shield  4 @ 10   raises, flashes, then the last frame holds while Shield = true

Setup
  1. Copy the whole "Knights" folder into your project's Assets folder (so you get Assets/Knights).
  2. Wait for Unity to import/compile, then run  Tools > Knights > Build Animations and Prefabs.
  3. Drag Assets/Knights/Prefabs/BlueKnight.prefab and RedKnight.prefab into a scene.
  4. Optional: add KnightTestInput to each prefab instance and press Play to try the moves.

Rebuilding
  The setup never overwrites existing clips/controllers/prefabs. To rebuild from scratch, delete
  Assets/Knights/Animations and Assets/Knights/Prefabs, then run the menu item again.

Settings used: Pixels Per Unit 32, Filter Mode Point, no compression, pivot at the feet (0.5, 0.094).
