using Unity.AppUI.Core;
using UnityEngine;

public class AmmoFire : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform target;
    public float force = 5f;

    public AudioClip hitSoundClip;
    float timer;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    public void Init(Transform t, float shotForce)
    {
        target = t;
        force = shotForce;
        if (target ==null) return;

        Vector2 direction = (Vector2)(target.position - transform.position);
        rb.linearVelocity = direction.normalized * force;

        float rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 5f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("enemy")) return;
        var eh = other.GetComponent<ManageEnemyHealth>();
        if (eh != null)
        {
            eh.TakeDamage(50f);
            AudioSource enemyAudioSource = eh.GetComponent<AudioSource>();

            // 3. Use PlayOneShot() to play the specific clip without interruption
            if (enemyAudioSource != null && hitSoundClip != null)
            {
                AudioSource.PlayClipAtPoint(hitSoundClip, transform.position);
            }
            Destroy(gameObject);
        }
    }

}
