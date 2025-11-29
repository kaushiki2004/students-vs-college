using System;
using UnityEngine;


public class ManageEnemyHealth : MonoBehaviour
{
    public float maxHealth =100f;
    public float currentHealth;
    public HealthBarDispllay healthBar;
    public event System.Action<ManageEnemyHealth> OnEnemyDeath;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar.UpdateHealthBar(currentHealth, maxHealth);
    }
    public void Update()
    {
        healthBar.UpdateHealthBar(currentHealth, maxHealth);
    }
    public void TakeDamage(float damage)
    {   
        if (currentHealth -damage <= 0)
        {
            OnEnemyDeath?.Invoke(this);
            Debug.Log("Enemy died");
            Destroy(gameObject);
        }
        else
        {
            currentHealth -= damage;
            healthBar.UpdateHealthBar(currentHealth, maxHealth);
        }
    }
}
