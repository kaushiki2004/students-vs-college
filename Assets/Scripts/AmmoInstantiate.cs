using System.Linq;
using Unity.Mathematics;
using UnityEngine;


public class AmmoInstantiate : MonoBehaviour
{
    [Header("Refs")]
    public TowerRange range;          // drag the component from the same GameObject
    public Transform origin;          // where bullets spawn
    public GameObject ammoPrefab;     // bullet prefab
   

    [Header("Stats")]
    public float fireRate = 1.0f;     // shots/sec
    public float projectileForce = 12f;

    ManageEnemyHealth currentTarget;
    float fireTimer;

    void Awake()
    {
        if (range == null)
            range = GetComponent<TowerRange>() ?? GetComponentInChildren<TowerRange>();
    }

    void Update()
    {
        if (range == null)
            return; // early-out protects null access
        //Drop the dead enemies from the list
        if (currentTarget==null || !range.enemiesInRange.Contains(currentTarget)) acquireTarget();

        if (currentTarget == null) return;

        fireTimer += Time.deltaTime;
        if (fireTimer >= 1f / fireRate)
        {
            fireTimer = 0f;
            shoot(currentTarget.transform);
        } 
        
    }

    void acquireTarget()
    {
        currentTarget = range.enemiesInRange
            .Where(e => e != null)
            .OrderBy(e => (e.transform.position - transform.position).sqrMagnitude)
            .FirstOrDefault();

        if (currentTarget != null)
            currentTarget.OnEnemyDeath += OnTargetDied;
    }

    void OnTargetDied( ManageEnemyHealth dead)
    {
        if (currentTarget == dead)
        {
            currentTarget.OnEnemyDeath -= OnTargetDied;
            currentTarget = null;
        }
    }

    void shoot(Transform target)
    {
        if (!ammoPrefab || !origin || !target) return;

        var ammoObj = Instantiate(ammoPrefab, origin.position, Quaternion.identity);
        var ammo = ammoObj.GetComponent<AmmoFire>();
        ammo.Init(target, projectileForce);
    }

    void OnDisable()
    {
        if (currentTarget != null)
            currentTarget.OnEnemyDeath -= OnTargetDied;
    }

    void OnDrawGizmosSelected()
    {
        if (range) { Gizmos.DrawWireSphere(transform.position, range.GetComponent<CircleCollider2D>().radius); }
    }

}
