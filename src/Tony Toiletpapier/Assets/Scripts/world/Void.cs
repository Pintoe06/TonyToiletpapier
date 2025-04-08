using UnityEngine;
using UnityEngine.SceneManagement;

public class Void : MonoBehaviour
{
    PlayerHealth PlayerHealth;
    private void Start()
    {
        PlayerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth.Death();
        }
    }
}
