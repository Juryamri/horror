using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 40f;
    public float lifeTime = 3f;
    public int damage = 1;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = transform.forward * speed;

        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("BULLET HIT: " + collision.gameObject.name);

        MonsterHealth monster = collision.gameObject.GetComponentInParent<MonsterHealth>();

        if (monster != null)
        {
            monster.TakeDamage(damage);
            Debug.Log("MONSTER DAMAGED");
        }

        Destroy(gameObject);
    }
}