using UnityEngine;
using UnityEngine.AI;

public class MonsterHealth : MonoBehaviour
{
    public int hitsToDie = 10;
    private int currentHits = 0;

    public GameObject deathEffect;
    public AudioSource deathSound;

    private bool isDead = false;

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHits += damage;

        Debug.Log("Monster hit: " + currentHits + " / " + hitsToDie);

        if (currentHits >= hitsToDie)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        if (deathSound != null)
            deathSound.Play();

        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null)
            agent.enabled = false;

        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        Destroy(gameObject, 1f);
    }
}