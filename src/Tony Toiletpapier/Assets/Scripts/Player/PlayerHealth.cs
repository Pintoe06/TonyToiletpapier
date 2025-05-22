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
    private bool isHit;
    public int currentHealth;
    private int currentHearts = 0;
    private List<GameObject> _hearts = new List<GameObject>();
    [SerializeField] private float invincibilityTime = 1.1f;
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
        if (!isInvincible)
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
        // Debug log om te zien wat er gebeurt
        Debug.Log($"UpdateHearts called. CurrentHealth: {currentHealth}, CurrentHearts: {currentHearts}, MaxHealth: {maxHealth}");

        // Verwijder overtollige hartjes
        while (currentHearts > currentHealth)
        {
            currentHearts--;
            if (currentHearts >= 0 && currentHearts < _hearts.Count)
            {
                Destroy(_hearts[currentHearts]);
                _hearts.RemoveAt(currentHearts);
            }
        }

        // Voeg nieuwe hartjes toe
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
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
        if (CheckPoint != null)
        {
            CheckPoint.respawnOnPoint();
        }
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }
    }
}