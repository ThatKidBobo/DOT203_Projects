using System;
using Unity.Mathematics;
using UnityEngine;

public class SquareHealth : MonoBehaviour
{
    public static event Action<int> OnHealthChange;
    public static event Action DelegatesDied;
    
    [SerializeField] private int maxHealth = 100;
    private int _currentHealth;

    void Awake()
    {
        _currentHealth = maxHealth;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(10);
        }
    }
    

    private void TakeDamage(int damage)
    {
        
        if (_currentHealth == 0)
        {
            DelegatesDied?.Invoke();
            return;
            
        }
        _currentHealth = Mathf.Max(_currentHealth - damage, 0);
        OnHealthChange?.Invoke(_currentHealth);
  
    }
}


