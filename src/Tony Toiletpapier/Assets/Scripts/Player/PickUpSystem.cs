using System;
using UnityEngine;

public class PickUpSystem : MonoBehaviour
{
    public event Action pickUpEvent;
    public Collider2D colliderObject;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D obj)
    {
        if (obj.CompareTag("Player"))
        {
            colliderObject = obj;
            pickUpEvent.Invoke();
            Destroy(gameObject);
        }
    }
}
