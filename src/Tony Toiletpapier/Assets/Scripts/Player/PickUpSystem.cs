using System;
using UnityEngine;

public class PickUpSystem : MonoBehaviour
{
    public event Action pickUpEvent;
    public Collider2D colliderObject;

 
    public enum PickupType { Coin, Health }
    [SerializeField] private PickupType pickupType;
    [SerializeField] private int value = 1; 

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D obj)
    {
        if (obj.CompareTag("Player"))
        {
            colliderObject = obj;

            if (pickUpEvent != null)
            {
                pickUpEvent.Invoke();
            }

        
            if (pickupType == PickupType.Coin)
            {
               
                Debug.Log("Munt opgepakt: +" + value);
            }
            else if (pickupType == PickupType.Health)
            {
                PlayerHealth playerHealth = obj.GetComponent<PlayerHealth>();
                if (playerHealth != null && playerHealth.currentHealth < playerHealth.maxHealth)
                {
                    playerHealth.RestoreHealth(value);
                    Debug.Log("Health opgepakt: +" + value);
                    Destroy(gameObject);
                }
                else
                {
                    
                    Debug.Log("Health al vol!");
                    return; 
                }
            }

            Destroy(gameObject);
        }
    }
}