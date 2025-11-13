using System;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.UIElements;

public class ManageEnemyHealth : MonoBehaviour
{
    public float maxHealth =100f;
    public float currentHealth;
    public HealthBarDispllay healthBar;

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
        currentHealth -= damage;
        currentHealth = Math.Clamp(currentHealth, 0, maxHealth);
        // This is to make sure the health doesnt go below 0 or above maxHealth
        healthBar.UpdateHealthBar(currentHealth, maxHealth);
    }
}
