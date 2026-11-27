MAGE + FIREBALL  (v2 - works with Health / PlayerMovement / MazeRoundManager)
=============================================================================

Contents
  Sprites/Blue, Sprites/Red   64x64 mage frames (blue drawn facing right, red drawn facing left; same feet pivot as the knights)
  Sprites/Fireball            fireball_fly (4 frames) and fireball_explode (6 frames)
  Sheets/                     the same frames as sprite sheets
  Editor/MageSetup.cs         one-click importer / animation / prefab builder (finds its own folder)
  Scripts/Fireball.cs         the projectile: flies, explodes, calls Health.TakeDamage (damage = 15 by default)
  Scripts/MageCaster.cs       on the mage visual: Cast(direction) -> animation -> fireball spawns on the release frame
  Scripts/MageAttack.cs       on the PLAYER ROOT: reads the attack input, casts toward PlayerMovement.FacingDirection
  Scripts/SpriteFacing.cs     on the visual: flips the sprite left/right to match FacingDirection
  Scripts/MageTestInput.cs    optional test keys (F = P1, J = P2) - not needed once MageAttack is set up
  Source/                     the Python that draws every frame

Build
  1. Delete the old Assets/Mage folder (if any), then copy this "Mage" folder into Assets.
  2. Tools > Mage > Build Mage and Fireball. The Console should say which folder it is using.

Put a mage in the game (try Player 1 first)
  1. On the Player1 root: untick/remove PlayerAttack (so no sword swing), and hide or remove its placeholder SpriteRenderer.
  2. Add the MageAttack component to the Player1 root and drag in the same attack InputActionReference the sword used.
  3. Drag Assets/Mage/Prefabs/MageBlue.prefab onto Player1 so it becomes a CHILD. Set its local Y so the feet sit at the bottom
     of the collider (the prefab's pivot is at the feet).
  4. In MazeRoundManager.SetPlayerEnabled add these two lines after the PlayerAttack ones:
         var mage = player.GetComponent<MageAttack>();
         if (mage != null) mage.SetAttackEnabled(value);
  5. Press Play, press the attack key.

Notes
  - Fireball damage / speed / lifetime are public fields on Assets/Mage/Prefabs/Fireball.prefab. Players have 100 health.
  - Fireballs ignore every collider under the shooter's Health object and explode on walls and other players.
  - Fireball.cs uses rb.linearVelocity (Unity 6). On Unity 2022 or older change it to rb.velocity.
  - The setup never overwrites existing clips/controllers/prefabs. To rebuild, delete <Mage folder>/Animations and /Prefabs.
  - Pixels Per Unit is 32 (same as the knights). If the characters look too big next to your tiles, change PixelsPerUnit in MageSetup.cs.
