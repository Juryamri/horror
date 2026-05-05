using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 60f;
    public float lifeTime = 3f;
    public int damage = 1;

    private Rigidbody rb;
    private bool hasHit = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.linearVelocity = transform.forward * speed;
        }

        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter(Collider other)
    {
        HitSomething(other.gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        HitSomething(collision.gameObject);
    }

    void HitSomething(GameObject hitObject)
    {
        if (hasHit)
            return;

        if (hitObject.CompareTag("Player"))
            return;

        hasHit = true;

        MonsterHealth monster = hitObject.GetComponentInParent<MonsterHealth>();

        if (monster != null)
        {
            monster.TakeDamage(damage);
            Debug.Log("Hit monster!");
        }
        else
        {
            Debug.Log("Hit: " + hitObject.name);
        }

        Destroy(gameObject);
    }
}