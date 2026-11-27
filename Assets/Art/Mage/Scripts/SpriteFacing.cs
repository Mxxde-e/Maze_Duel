using UnityEngine;

/// <summary>
/// Flips a side-view sprite left/right to match the player's FacingDirection.
/// Put it on the visual (the object with the SpriteRenderer), as a child of the player.
/// Tick "Sprite Faces Left" for art that is drawn facing left (the red knight and red mage).
/// Moving straight up or down keeps the last left/right side.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFacing : MonoBehaviour
{
    public bool spriteFacesLeft;

    SpriteRenderer sr;
    PlayerMovement movement;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        movement = GetComponentInParent<PlayerMovement>();
    }

    void LateUpdate()
    {
        if (movement == null) return;

        float x = movement.FacingDirection.x;
        if (Mathf.Abs(x) < 0.1f) return;

        bool facingRight = x > 0f;
        sr.flipX = facingRight == spriteFacesLeft;
    }
}
