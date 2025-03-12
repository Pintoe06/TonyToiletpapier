using UnityEngine;

public class HealthCollectible : MonoBehaviour
{
    private PlayerHealth playerHealth;
    private PickUpSystem pickUpSystem;

    void Awake()
    {
        pickUpSystem = GetComponent<PickUpSystem>();

        pickUpSystem.pickUpEvent += AddHealth;
    }

    private void AddHealth()
    {
        playerHealth = pickUpSystem.colliderObject.GetComponent<PlayerHealth>();

        if (playerHealth.currentHealth < 3)
        {
            playerHealth.currentHealth++;
        }
    }
}
