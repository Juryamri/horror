using UnityEngine;
using UnityEngine.AI;

public class MonsterHealth : MonoBehaviour
{
    public int hitsToDie = 5;
    private int currentHits = 0;

    public GameObject deathEffect;
    public AudioSource deathSound;

    private bool isDead = false;

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHits += damage;

        Debug.Log("Monster HP: " + currentHits + " / " + hitsToDie);

        if (currentHits >= hitsToDie)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        Debug.Log("Monster died!");

        if (deathSound != null)
            deathSound.Play();

        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null)
            agent.enabled = false;

        MonsterAI ai = GetComponent<MonsterAI>();
        if (ai != null)
            ai.enabled = false;

        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        Destroy(gameObject, 1f);
    }
}