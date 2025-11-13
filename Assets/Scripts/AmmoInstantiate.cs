using Unity.Mathematics;
using UnityEngine;


public class AmmoInstantiate : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject Enemy;
    public GameObject ammo;
    public Transform origin;
    private float timer;
    void Start()
    {
        Enemy = GameObject.FindGameObjectsWithTag("enemy")[0];
    }

    // Update is called once per frame
    void Update()
    {
        
        float distance = Vector2.Distance(transform.position, Enemy.transform.position);
        if (distance < 10.0f)
        {
            timer += Time.deltaTime;
            if (timer >= 1.0f)
            {
                timer = 0;
                shoot();
            }
        }
        
        
    }

    void shoot()
    {
        Instantiate(ammo, origin.position, quaternion.identity);
    }
}
