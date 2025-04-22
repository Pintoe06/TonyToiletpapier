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
    private bool NoDamage = true;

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
        Debug.DrawRay(transform.position, -transform.right * rayCastDistance, Color.red, 99999999);
        Debug.DrawRay(transform.position, transform.right * rayCastDistance, Color.red, 999999999);
        isHit = Physics2D.Raycast(transform.position, -transform.right, rayCastDistance, EnemyLayer) ||
        Physics2D.Raycast(transform.position, transform.right, rayCastDistance, EnemyLayer);

        UpdateHearts();
        TakeDamage();

        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer <= 0)
            {
                isInvincible = false;
            }
        }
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

    public void TakeDamage()
    {
        if (isHit && NoDamage)
        {
            currentHealth--;
            NoDamage = false;

            Animator animator = GetComponent<Animator>();
            if (animator != null)
            {
                animator.SetTrigger("Hurt");
            }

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

        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }
    }
}