using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 1.5f;
    [SerializeField] private float jumpForce = 10.0f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator animator;
    private int movingDirection;
    private bool isGrounded = false;
    private string IS_JUMPING = "isJumping";
    private string X_VELOCITY = "xVelocity";
    private string Y_VELOCITY = "yVelocity";

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(speed * movingDirection, rb.velocity.y);
        animator.SetFloat(X_VELOCITY, Mathf.Abs(rb.velocity.x));
        animator.SetFloat(Y_VELOCITY, rb.velocity.y);
    }

    public void StartMove()
    {
        movingDirection = 1;
        sr.flipX = false;
    }

    public void StopMove()
    {
        movingDirection = 0;
    }

    public void BackMove()
    {
        movingDirection = -1;
        sr.flipX = true;
    }

    public void Jump()
    {
        if (isGrounded)
        {
            isGrounded = false;
            rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
            animator.SetBool(IS_JUMPING, !isGrounded);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        isGrounded = true;
        animator.SetBool(IS_JUMPING, !isGrounded);
    }
}
