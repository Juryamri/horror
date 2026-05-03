using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 40f;
    public float lifeTime = 3f;
    public int damage = 1;

    private Rigidbody rb;
    private bool hasHit = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.linearVelocity = transform.forward * speed;
        }

        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasHit)
            return;

        if (other.CompareTag("Player"))
            return;

        hasHit = true;

        MonsterHealth monster = other.GetComponentInParent<MonsterHealth>();

        if (monster != null)
        {
            monster.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}