using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class Player : MonoBehaviour
{
    private AudioSource audioSource;
    private int health = 100;
    public int coins;
    public Image healthImage;

    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public AudioClip jumpClip;
    public AudioClip hurtClip;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private bool isGrounded;

    public int extraJumpsValue = 1;
    private int extraJumps;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource= GetComponent<AudioSource>();
        extraJumps = extraJumpsValue;
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed,
            rb.linearVelocity.y
        );
        if (rb.linearVelocity.x != 0)
{
    if (rb.linearVelocity.x > 0)
    {
        spriteRenderer.flipX = false;
    }
    else
    {
        spriteRenderer.flipX = true;
    }
}

        if (isGrounded)
        {
            extraJumps = extraJumpsValue;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2( rb.linearVelocity.x,jumpForce);
                PlaySFX(jumpClip);
            }
            else if (extraJumps > 0)
            {
                rb.linearVelocity = new Vector2( rb.linearVelocity.x, jumpForce  );
                extraJumps--;
                PlaySFX(jumpClip);
            }
        }

        SetAnimation(moveInput);
        healthImage.fillAmount = health / 100f;
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    private void SetAnimation(float moveInput)
    {
        if (isGrounded)
        {
            if (Mathf.Abs(moveInput) < 0.1f)
            {
                animator.Play("player_idle");
            }
            else
            {
                animator.Play("player_run");
            }
        }
        else
        {
            if (rb.linearVelocity.y > 0.1f)
            {
                animator.Play("player_jump");
            }
            else
            {
                animator.Play("player_fall");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.gameObject.CompareTag("Damage"))
    {
        PlaySFX(hurtClip);
        health -= 25;

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpForce
        );

        StartCoroutine(BlinkRed());

        if (health <= 0)
        {
            Die();
        }
    }
    else if (collision.gameObject.CompareTag("BouncePad"))
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpForce * 1.5f
        );
    }
}

    private IEnumerator BlinkRed()
    {
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        spriteRenderer.color = Color.white;
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    public void PlaySFX(AudioClip audioClip, float volume = 1f)
{
    audioSource.clip = audioClip;
    audioSource.volume = volume;
    audioSource.Play();
}
}