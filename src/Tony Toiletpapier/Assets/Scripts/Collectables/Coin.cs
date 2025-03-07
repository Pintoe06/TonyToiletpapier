using UnityEngine;

public class Coin : MonoBehaviour
{
    CoinManager CoinManager;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        GameObject cointCounter = GameObject.FindWithTag("CoinCounter");
        CoinManager = cointCounter.GetComponent<CoinManager>();
    }

    void OnTriggerEnter2D(Collider2D obj)
    {
        if (obj.CompareTag("Player"))
        {
            Destroy(gameObject);
            CoinManager.AddCount();
        }
    }
}
