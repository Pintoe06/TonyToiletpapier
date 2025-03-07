using System.Runtime.CompilerServices;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private GameObject _heartPrefab;
    [SerializeField] private Transform _heartContainer;
    [SerializeField] public int maxHealth;

    public int currentHealth;
    private int currentHearts = 0;

    private List<GameObject> _hearts = new List<GameObject>();

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHearts();
    }

    void Update()
    {
        UpdateHearts();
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
}


