using UnityEngine;

public class EnemyHead : MonoBehaviour
{
    [SerializeField] private float bounceForce = 10f; // How high player bounces after hitting head of enemy
    [SerializeField] private GameObject enemyObject;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Vector2 hitDirection = collision.contacts[0].normal;
            // Check if player is hitting from above

            if (hitDirection.y < -0.5f)
            {
                // Make player bounce up while keeping horizontal momentum
                Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
                }

                                // Deal damage to the enemy

                Enemy enemy = enemyObject.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(1);
                }
            }
        }
    }
}
