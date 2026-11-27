MAGE + FIREBALL
===============

Contents
  Sprites/Blue, Sprites/Red   64x64 mage frames (blue faces right, red faces left, same feet pivot as the knights)
  Sprites/Fireball            fireball_fly (4 frames, 32x32) and fireball_explode (6 frames, 48x48)
  Sheets/                     the same frames as sprite sheets
  Editor/MageSetup.cs         one-click importer / animation / prefab builder
  Scripts/Fireball.cs         the projectile (flies, explodes, damages)
  Scripts/MageCaster.cs       Cast(direction) -> plays the animation -> spawns the fireball on the release frame
  Scripts/IDamageable.cs      tiny interface your health script implements so fireballs can hurt it
  Scripts/MageTestInput.cs    optional test keys (F = P1 cast, J = P2 cast)
  Source/                     the Python that draws every frame (generate_mage.py needs generate_knights.py beside it)

Animations
  Idle   4 frames @ 6 fps, loops
  Cast   6 frames @ 12 fps: raise, charge, charge peak, RELEASE (frame 3), follow-through, recover
  Fireball Fly (loops) and Explode (plays once, then the object is destroyed)

Setup
  1. Copy the "Mage" folder into Assets (so you get Assets/Mage).
  2. Wait for Unity to compile, then run  Tools > Mage > Build Mage and Fireball.
  3. Drag MageBlue / MageRed from Assets/Mage/Prefabs into a scene. Optionally add MageTestInput and press Play.
  4. In your health script add ": IDamageable" to the class and make sure it has public void TakeDamage(int amount).
  5. From your attack input call:  GetComponent<MageCaster>().Cast(aimDirection);

Notes
  - The setup never overwrites existing clips/controllers/prefabs. To rebuild, delete Assets/Mage/Animations and Assets/Mage/Prefabs.
  - Fireball.cs uses rb.linearVelocity (Unity 6). On Unity 2022 or older, change it to rb.velocity.
  - Fireballs ignore every collider under the shooter's IDamageable object, and ignore trigger colliders (pickups etc.).
  - Settings used: Pixels Per Unit 32, Point filter, no compression. Frames are 64px, so keep PPU the same as the knights.
