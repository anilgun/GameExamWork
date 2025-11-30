using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 

public class PlayerMovement : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("Can Ayarları")]
    public int maxHealth = 3;
    private int currentHealth;
    private bool isInvincible = false;

    [Header("UI Ayarları")]
    public TextMeshProUGUI canText;

    [Header("Game Manager")]
    public GameManager gameManager;


    Rigidbody2D rb;
    Animator anim;


    bool isGrounded;
    bool isSliding;
    bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentHealth = maxHealth;

        if (canText != null)
            canText.text = "Can: " + currentHealth;
    }

    void Update()
    {
        if (isDead) return;


        float move = Input.GetAxisRaw("Horizontal");

        if (isSliding)
        {
            rb.linearVelocity = new Vector2(
                Mathf.Lerp(rb.linearVelocity.x, move * moveSpeed * 3f, 0.03f),
                rb.linearVelocity.y
            );
        }
        else
        {
            rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);
        }


        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }


        anim.SetFloat("Speed", Mathf.Abs(move));
        anim.SetBool("isJumping", !isGrounded);
        anim.SetBool("isSliding", isSliding);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;

        if (collision.gameObject.CompareTag("Ice"))
        {
            isGrounded = true;
            isSliding = true;
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;

        if (collision.gameObject.CompareTag("Ice"))
            isSliding = false;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;


        if (collision.CompareTag("FinishLine"))
        {
            Debug.Log("BÖLÜM BİTTİ! KAZANDIN!");

            if (canText != null)
                canText.gameObject.SetActive(false);

            isDead = true;
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
            this.enabled = false;

            if (gameManager != null)
                gameManager.ShowWinScreen();
        }

        else if (collision.CompareTag("Water"))
        {
            Debug.Log("SUYA DÜŞTÜ! OYUN BİTTİ!");
            Die(); 
        }
    }

 
    public void TakeDamage(int damage)
    {
        if (isInvincible || isDead)
            return;
        currentHealth -= damage;
        if (canText != null)
            canText.text = "Can: " + currentHealth;
        Debug.Log("HASAR ALINDI! Kalan Can: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            isInvincible = true;
            Invoke(nameof(ResetInvincible), 1.0f);
        }
    }

    void ResetInvincible()
    {
        isInvincible = false;
        Debug.Log("Dokunulmazlık bitti.");
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Penguen Öldü!");


        if (canText != null)
            canText.gameObject.SetActive(false);

        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;
        this.enabled = false;

        if (gameManager != null)
        {
            gameManager.ShowGameOverScreen();
        }
        else
        {
            Debug.LogError("GameManager referansı Player'a atanmamış!");
        }
    }
}