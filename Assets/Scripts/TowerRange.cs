using System.Collections.Generic;
using UnityEngine;

public class TowerRange : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public string enemyTag = "enemy";
    public List<ManageEnemyHealth> enemiesInRange = new();

    void OnTriggerEnter2D(Collider2D other)
    {
       if (!other.CompareTag(enemyTag)) return;
       var enemyHealth = other.GetComponent<ManageEnemyHealth>();
       if (enemyHealth && !enemiesInRange.Contains(enemyHealth))  enemiesInRange.Add(enemyHealth);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(enemyTag)) return;
        var enemyHealth = other.GetComponent<ManageEnemyHealth>();
        if (enemyHealth) enemiesInRange.Remove(enemyHealth);
    }
}
