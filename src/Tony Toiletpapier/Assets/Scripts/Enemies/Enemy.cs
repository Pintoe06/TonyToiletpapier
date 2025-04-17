using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float attackCooldown; //Not used now but usefull for later 
    [SerializeField] private float range;
    [SerializeField] private float colliderDistance;
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private int health = 1;

    private float cooldownTimer = Mathf.Infinity;
    private Animator anim;
    private PlayerHealth playerHealth;
    private EnemyPatrol enemyPatrol;
    private SpriteRenderer spriteRenderer;
    private bool canDamage = true;     // Controls possible contact damage cooldown
    private float contactDamageColdown = 1f;
    private float contactDamageTimer = 0f;
    private bool isDead = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol = GetComponent<EnemyPatrol>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (isDead) return;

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
        if (enemyPatrol != null)         // Disable patrol when player is detected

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

    private void OnDrawGizmos()         // Visualize detection range in editor

    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
        new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z));
    }

    private void DamagePlayer() //Not used now but usefull for later 
    {
        if (playerInsight() && playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) //Not used now but usefull for later 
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
            if (anim != null)
            {
                anim.SetTrigger("Hurt");
            }
        }
    }

    private void Die()   // Handle enemy death state

    {
        isDead = true;

        if (enemyPatrol != null)
            enemyPatrol.enabled = false;

        if (boxCollider != null)
            boxCollider.enabled = false;

        if (anim != null)
        {
            anim.SetTrigger("Die");
        }

        StartCoroutine(FlashAndFade());
    }

    private IEnumerator FlashAndFade()         // Flash white and fade out before destroying (might be useless)

    {
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.1f);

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
