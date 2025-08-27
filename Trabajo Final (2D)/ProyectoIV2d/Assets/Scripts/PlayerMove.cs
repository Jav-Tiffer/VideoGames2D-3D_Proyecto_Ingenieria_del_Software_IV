using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private Vector2 playerDirection;
    public float playerSpeed;
    Rigidbody2D rb2d;

    public SpriteRenderer spriteRenderer;
    Animator animator;


    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
  
    private void FixedUpdate()
    {
        if (Input.GetKey("d") || Input.GetKey("right"))
        {
            rb2d.velocity = new Vector2(playerSpeed, rb2d.velocity.y);
            spriteRenderer.flipX = false;
            spriteRenderer.transform.rotation = Quaternion.Euler(0, 0, 0); 
        }
        else if (Input.GetKey("a") || Input.GetKey("left"))
        {
            rb2d.velocity = new Vector2(-playerSpeed, rb2d.velocity.y);
            spriteRenderer.flipX = true;
            spriteRenderer.transform.rotation = Quaternion.Euler(0, 0, 0); 
        }
        else if (Input.GetKey("w") || Input.GetKey("up"))
        {
            rb2d.velocity = new Vector2(rb2d.velocity.x, playerSpeed);
            if (spriteRenderer.flipX == true)
            {
                spriteRenderer.transform.rotation = Quaternion.Euler(0, 0, -90);
            }
            else
            {
                spriteRenderer.transform.rotation = Quaternion.Euler(0, 0, 90);
            }
        }
        else if (Input.GetKey("s") || Input.GetKey("down"))
        {
            rb2d.velocity = new Vector2(rb2d.velocity.x, -playerSpeed);
          
            if(spriteRenderer.flipX == true)
            {
                spriteRenderer.transform.rotation = Quaternion.Euler(0, 0, 90);
            }
            else
            {
                spriteRenderer.transform.rotation = Quaternion.Euler(0, 0, -90);
            }

        }
        else
        {
            rb2d.velocity = Vector2.zero;
        }

    }

}
