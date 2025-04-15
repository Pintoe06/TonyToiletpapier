using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float attackCooldown;
    [SerializeField] private float range;
    [SerializeField] private float colliderDistance;
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private int health = 1; // Nieuwe variabele voor gezondheid

    private float cooldownTimer = Mathf.Infinity;
    private Animator anim;
    private PlayerHealth playerHealth;
    private EnemyPatrol enemyPatrol;
    private SpriteRenderer spriteRenderer; // Nieuwe variabele voor sprite renderer
    private bool canDamage = true;
    private float contactDamageColdown = 1f;
    private float contactDamageTimer = 0f;
    private bool isDead = false; // Nieuwe variabele om te controleren of de enemy dood is

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol = GetComponent<EnemyPatrol>();
        spriteRenderer = GetComponent<SpriteRenderer>(); // SpriteRenderer component ophalen
    }

    private void Update()
    {
        if (isDead) return; // Doe niets als de enemy dood is

        cooldownTimer += Time.deltaTime;
        if (playerInsight())
        {
            if (cooldownTimer >= attackCooldown)
            {
                cooldownTimer = 0;
                if (anim != null)
                {
                    anim.SetTrigger("Attack");
                }
            }
        }
        if (enemyPatrol != null)
        {
            enemyPatrol.enabled = !playerInsight();
        }
        if (!canDamage)
        {
            contactDamageTimer += Time.deltaTime;
            if (contactDamageTimer >= contactDamageColdown)
            {
                canDamage = true;
                contactDamageTimer = 0f;
            }
        }
    }

    private bool playerInsight()
    {
        RaycastHit2D hit =
            Physics2D.BoxCast(boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z),
            0, Vector2.left, 0, playerLayer);
        if (hit.collider != null)
            playerHealth = hit.transform.GetComponent<PlayerHealth>();
        return hit.collider != null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
        new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z));
    }

    private void DamagePlayer()
    {
        if (playerInsight() && playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && canDamage)
        {
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damageAmount);
                canDamage = false;
                contactDamageTimer = 0f;
            }
        }
    }

    // Nieuwe methode om schade toe te passen op de enemy
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
        else
        {
            // Speel hurt animatie af als die bestaat
            if (anim != null)
            {
                anim.SetTrigger("Hurt");
            }
        }
    }

    // Nieuwe methode voor wanneer de enemy sterft
    private void Die()
    {
        isDead = true;

        // Schakel scripts uit
        if (enemyPatrol != null)
            enemyPatrol.enabled = false;

        // Schakel colliders uit om interactie te voorkomen
        if (boxCollider != null)
            boxCollider.enabled = false;

        // Speel de "Die" animatie af
        if (anim != null)
        {
            anim.SetTrigger("Die");
        }

        // Start het wit worden en vervagen effect
        StartCoroutine(FlashAndFade());
    }

    // Nieuwe coroutine voor het wit worden en vervagen effect
    private IEnumerator FlashAndFade()
    {
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.1f);

        // Fade out
        float fadeTime = 0.2f;
        float elapsedTime = 0f;

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeTime);
            spriteRenderer.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        Destroy(gameObject);
    }
}