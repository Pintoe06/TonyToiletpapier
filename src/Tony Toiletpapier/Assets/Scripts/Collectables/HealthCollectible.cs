using UnityEngine;

public class HealthCollectible : MonoBehaviour
{
    void Awake()
    {
     GetComponent<Collider2D>().isTrigger = true;

    }

    PlayerHealth playerHealth;
    private void OnTriggerEnter2D(Collider2D obj)
    {
        if (obj.CompareTag("Player"))
        {
            playerHealth = obj.GetComponent<PlayerHealth>(); 
            if (playerHealth != null)
            {
                playerHealth.currentHealth++;
                Destroy(gameObject);
            }
         
         
        }
    }




}
