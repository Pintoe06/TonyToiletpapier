using UnityEngine;

public class HealthCollectable : MonoBehaviour
{
    [SerializeField] private int healthValue = 1;
    [SerializeField] private float respawnTime = 5f; // Set to 0 if you don't want hearts to respawn

    private bool isCollected = false;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;
    private float respawnTimer = 0f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        playerHealth = pickUpSystem.colliderObject.GetComponent<PlayerHealth>();

        if (playerHealth.currentHealth < playerHealth.maxHealth)
        {
            respawnTimer += Time.deltaTime;
            if (respawnTimer >= respawnTime)
            {
                Respawn();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;

        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

            // Only collect if player isn't at max health
            if (playerHealth != null && playerHealth.currentHealth < playerHealth.maxHealth)
            {
                Collect(playerHealth);
            }
        }
    }

    private void Collect(PlayerHealth playerHealth)
    {
        isCollected = true;

        // Hide the heart
        spriteRenderer.enabled = false;
        boxCollider.enabled = false;

        // Restore player health
        playerHealth.RestoreHealth(healthValue);

        // Start respawn timer
        respawnTimer = 0f;
    }

    private void Respawn()
    {
        isCollected = false;
        spriteRenderer.enabled = true;
        boxCollider.enabled = true;
        respawnTimer = 0f;
    }
}