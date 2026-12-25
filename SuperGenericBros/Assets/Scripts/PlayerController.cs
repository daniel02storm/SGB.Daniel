using System;
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float MoveSpeed = 6f;
    public float JumpForce = 8f;
    public Transform GroundCheck;
    public LayerMask GroundLayer;
    private float moveInput;
    public float BounceForce = 5f;
    private bool isGrounded;
    private int extraJumps;
    private bool assist;
    private SpriteRenderer playerSprite;
    private Rigidbody2D RB;
    private Animator animator;
    public event Action Died;
    void Awake()
    {
        RB = GetComponent<Rigidbody2D>();
        playerSprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        assist = PlayerPrefs.GetInt("Assist", 0) == 1;
        if (RB == null)
            Debug.LogError("Rigidbody2D saknas");
        if (GroundCheck == null)
            Debug.LogError("Groundcheck saknas");
    }
    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (GameManager.Instance != null && GameManager.Instance.GameState != State.Playing)
        {
            moveInput = 0f;
            animator.SetBool("IsRunning", false);
            return;
        }
        moveInput = Input.GetAxisRaw("Horizontal");
        FlipSprite();
        animator.SetBool("IsRunning", moveInput != 0);
        CheckGround();
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("YSpeed", RB.linearVelocity.y);
        Jump();
    }
    void FixedUpdate()
    {
        Move();
    }
    private void Move()
    {
        RB.linearVelocity = new Vector2(moveInput * MoveSpeed, RB.linearVelocity.y);
    }
    private void FlipSprite()
    {
        if (moveInput > 0)
            playerSprite.flipX = false;
        else if (moveInput < 0)
            playerSprite.flipX = true;
    }
    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(GroundCheck.position, 0.2f, GroundLayer);
    }
    private void Jump()
    {
        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                RB.linearVelocity = new Vector2(RB.linearVelocity.x, JumpForce);
                AudioManager.Instance.JumpPlay();
                extraJumps = assist ? 2 : 1;
            }
            else if (extraJumps > 0)
            {
                RB.linearVelocity = new Vector2(RB.linearVelocity.x, JumpForce);
                AudioManager.Instance.JumpPlay();
                extraJumps--;
            }
        }
    }
    public void Bounce()
    {
        RB.linearVelocity = new Vector2(RB.linearVelocity.x, BounceForce);
        extraJumps = assist ? 2 : 1;
        AudioManager.Instance.BouncePlay();
    }
    public void Die()
    {
        AudioManager.Instance.DeathPlay();
        RB.linearVelocity = Vector2.zero;
        RB.simulated = false;
        StartCoroutine(Blink());
    }
    private IEnumerator Blink()
    {
        for (int blinks = 0; blinks < 5; blinks++)
        {
            playerSprite.enabled = false;
            yield return new WaitForSeconds(0.1f);
            playerSprite.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }
        Died?.Invoke();
    }
}