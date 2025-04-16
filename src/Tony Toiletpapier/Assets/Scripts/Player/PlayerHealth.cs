using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    CheckPoint CheckPoint;

    [SerializeField] private GameObject _heartPrefab;
    [SerializeField] private Transform _heartContainer;
    [SerializeField] public int maxHealth = 3;

    public int currentHealth { get; private set; } 
    private int currentHearts = 0;
    private List<GameObject> _hearts = new List<GameObject>();

    [SerializeField] private float invincibilityTime = 1f;
    private float invincibilityTimer = 0f;
    private bool isInvincible = false;

    void Start()
    {
        CheckPoint = FindAnyObjectByType<CheckPoint>();
        currentHealth = maxHealth;
        UpdateHearts();
    }

    void Update()
    {
        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer <= 0)
            {
                isInvincible = false;
            }
        }
    }

    public void TakeDamage(int damageAmount = 1)
    {
        if (isInvincible) return;

        currentHealth -= damageAmount;
        UpdateHearts();
        TakeDamage();


    }

    private void UpdateHearts()
    {
        while (currentHearts < currentHealth && currentHearts < maxHealth)
        {
            _hearts.Add(Instantiate(_heartPrefab, _heartContainer));
            currentHearts++;
        }

        while (currentHearts > currentHealth)
        {
            currentHearts--;
            Destroy(_hearts[currentHearts]);
            _hearts.RemoveAt(currentHearts);
        }
    }

    private void Die()
    {
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        if (!isHit)
        {
            NoDamage = true;
        }

        if (currentHealth < 1)
        {
            Death();
        }
    }
    public void Death()
    {
        SceneManager.LoadScene("SampleScene");
        if (CheckPoint != null)
        {
            CheckPoint.respawnOnPoint();
        }
        
    }
}


    public void RestoreHealth(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateHearts();
    }
}