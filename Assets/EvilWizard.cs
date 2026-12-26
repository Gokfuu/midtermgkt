using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class EvilWizard : MonoBehaviour
{
    public float moveSpeed = 200f;
    public float jumpHeight = 450f;
    public float jumpDuration = 0.6f;
    public GameObject projectilePrefab;

    public int health = 100;
    public TextMeshProUGUI healthText;

    private bool isJumping = false;
    private bool isDead = false;
    private float jumpTimer = 0f;
    private float startY;

    private Animator anim;
    private Collider2D playerCollider;

    private RaycastHit2D[] hitResults = new RaycastHit2D[10];
    private ContactFilter2D contactFilter;

    void Start()
    {
        anim = GetComponent<Animator>();
        playerCollider = GetComponent<Collider2D>();

        contactFilter = new ContactFilter2D();
        contactFilter.useTriggers = false;

        UpdateHealthUI();
    }

    void Update()
    {
        if (Keyboard.current == null || isDead) return;

        float move = 0f;

        if (Keyboard.current.aKey.isPressed)
            move = -150f;

        if (Keyboard.current.dKey.isPressed)
            move = 150f;

        if (move < 0)
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }
        else if (move > 0)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }

        float distance = Mathf.Abs(move * moveSpeed * Time.deltaTime);

        if (move != 0 && playerCollider != null)
        {
            Vector2 direction = move > 0 ? Vector2.right : Vector2.left;

            int hitCount = playerCollider.Cast(
                direction,
                contactFilter,
                hitResults,
                distance
            );

            if (hitCount > 0)
                distance = Mathf.Max(0f, hitResults[0].distance - 0.1f);

            transform.position += (Vector3)(direction * distance);
        }

        anim.SetFloat("Speed", Mathf.Abs(move));

        if (Keyboard.current.qKey.wasPressedThisFrame)
            Attack();

        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isJumping)
        {
            isJumping = true;
            jumpTimer = 0f;
            startY = transform.position.y;
        }

        if (isJumping)
        {
            jumpTimer += Time.deltaTime;

            float progress = jumpTimer / jumpDuration;
            float height = Mathf.Sin(progress * Mathf.PI) * jumpHeight;

            transform.position = new Vector3(
                transform.position.x,
                startY + height,
                transform.position.z
            );

            if (progress >= 1f)
            {
                isJumping = false;

                transform.position = new Vector3(
                    transform.position.x,
                    startY,
                    transform.position.z
                );
            }
        }
    }

    void Attack()
    {
        anim.SetTrigger("Attack");

        Vector2 direction = transform.localScale.x < 0
            ? Vector2.left
            : Vector2.right;

        float width = playerCollider.bounds.extents.x;

        Vector3 spawnPosition = playerCollider.bounds.center
            + (Vector3)(direction * (width + 0.2f));

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        projectile.GetComponent<Projectile>().Launch(direction);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;
        health = Mathf.Max(health, 0);

        UpdateHealthUI();

        if (health <= 0)
        {
            isDead = true;
            isJumping = false;
            anim.SetBool("Death", true);
        }
        else
        {
            anim.SetTrigger("Hurt");
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
            healthText.text = "Player Health: " + health;
    }
}

