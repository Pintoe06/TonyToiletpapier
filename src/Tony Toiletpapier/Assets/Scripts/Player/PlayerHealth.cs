using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    CheckPoint CheckPoint;
    [SerializeField] private GameObject _heartPrefab;
    [SerializeField] private Transform _heartContainer;
    [SerializeField] public int maxHealth;
    [SerializeField] private float rayCastDistance;
    [SerializeField] private LayerMask EnemyLayer;
    [SerializeField] private GameObject deathScreenPanel;

    private bool isHit;
    public int currentHealth;
    private int currentHearts = 0;
    private List<GameObject> _hearts = new List<GameObject>();
    [SerializeField] private float invincibilityTime = 1.1f;
    private float invincibilityTimer = 0f;
    private bool isInvincible = false;
    private bool isDead = false;

    void Start()
    {
        CheckPoint = FindAnyObjectByType<CheckPoint>();
        currentHealth = maxHealth;
        UpdateHearts();

        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (isDead) return;

        Debug.DrawRay(transform.position, -transform.right * rayCastDistance, Color.red);
        Debug.DrawRay(transform.position, transform.right * rayCastDistance, Color.red);
        isHit = Physics2D.Raycast(transform.position, -transform.right, rayCastDistance, EnemyLayer) ||
                Physics2D.Raycast(transform.position, transform.right, rayCastDistance, EnemyLayer);

        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer <= 0)
            {
                isInvincible = false;
            }
        }

        UpdateHearts();
    }

    public void TakeTrapDamage()
    {
        TakeDamage();
    }

    public void TakeDamage()
    {
        if (!isInvincible && !isDead)
        {
            currentHealth--;
            isInvincible = true;
            invincibilityTimer = invincibilityTime;

            Animator animator = GetComponent<Animator>();
            if (animator != null)
            {
                animator.SetTrigger("Hurt");
            }

            UpdateHearts();

            if (currentHealth < 1)
            {
                Death();
            }
        }
    }

    private void UpdateHearts()
    {
        Debug.Log($"UpdateHearts called. CurrentHealth: {currentHealth}, CurrentHearts: {currentHearts}, MaxHealth: {maxHealth}");

        while (currentHearts > currentHealth)
        {
            currentHearts--;
            if (currentHearts >= 0 && currentHearts < _hearts.Count)
            {
                Destroy(_hearts[currentHearts]);
                _hearts.RemoveAt(currentHearts);
            }
        }

        while (currentHearts < currentHealth && currentHearts < maxHealth)
        {
            if (_heartPrefab != null && _heartContainer != null)
            {
                GameObject newHeart = Instantiate(_heartPrefab, _heartContainer);
                _hearts.Add(newHeart);
                currentHearts++;
            }
            else
            {
                Debug.LogError("Heart prefab or container is not set!");
                break;
            }
        }
    }

    public void Death()
    {
        isDead = true;

        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        Time.timeScale = 0f;

        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Death Screen Panel is not assigned!");
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    public void RespawnAtCheckpoint()
    {
        Time.timeScale = 1f;

        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(false);
        }

        isDead = false;
        currentHealth = maxHealth;
        UpdateHearts();

        if (CheckPoint != null)
        {
            CheckPoint.respawnOnPoint();
        }
    }
}