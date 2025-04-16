using UnityEngine;

public class EnemyHead : MonoBehaviour
{
    [SerializeField] private float bounceForce = 10f;
    [SerializeField] private GameObject enemyObject; // Het hele vijand object

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Bereken de richting van de botsing
            Vector2 hitDirection = collision.contacts[0].normal;
            // Als de speler van boven komt (y-as)
            if (hitDirection.y < -0.5f)
            {
                // Bounce effect op de speler
                Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
                }

                // Gebruik de TakeDamage methode in plaats van direct vernietigen
                Enemy enemy = enemyObject.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(1);
                }
            }
        }
    }
}