using UnityEngine;

public class HealthCollectable : MonoBehaviour
{
    [SerializeField] private int healthValue = 1;
    [SerializeField] private float respawnTime = 5f; 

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
      
        if (isCollected && respawnTime > 0)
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

            if (playerHealth != null && playerHealth.currentHealth < playerHealth.maxHealth)
            {
                Collect(playerHealth);
            }
        }
    }

    private void Collect(PlayerHealth playerHealth)
    {
        isCollected = true;

        spriteRenderer.enabled = false;
        boxCollider.enabled = false;

        playerHealth.RestoreHealth(healthValue);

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