using UnityEngine;

public class Traps : MonoBehaviour
{
    [SerializeField] private float damageCooldown = 1f;
    private bool canDamage = true;
    private float timer;

    private void Update()
    {
        if (!canDamage)
        {
            timer += Time.deltaTime;
            if (timer >= damageCooldown)
            {
                canDamage = true;
                timer = 0f;
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision) 
    {
        if (collision.CompareTag("Player") && canDamage)
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeTrapDamage();
                canDamage = false;
            }
        }
    }
}