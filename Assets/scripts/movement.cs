using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float jumpForce = 30f;

    

    public bool canJump;
    public Rigidbody2D rb;
    public Animator animator;


    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
      float move = 0f;
       
      // check for A
      if (Keyboard.current.aKey.isPressed)
      {
          move = -1f;
      }
        
      // check for D  
      if (Keyboard.current.dKey.isPressed)
      {
         move = 1f;
      }

      // move the charictor
      rb.linearVelocity = new Vector2(
         move * moveSpeed,
         rb.linearVelocity.y
      );

      if (move != 0)
      {
        spriteRenderer.flipX = move < 0;
      }

      // JUMPING!!

      if (Keyboard.current.spaceKey.wasPressedThisFrame && canJump)
      {
          rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

          canJump = false;
      }

    }
}
