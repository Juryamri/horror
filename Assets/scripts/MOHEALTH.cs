using UnityEngine;
using UnityEngine.SceneManagement;

public class MOHEALTH : MonoBehaviour
{
    Health healthsystem = new Health(100);
    public float health;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            healthsystem.damage(10);
        }

        if (collision.gameObject.CompareTag("heal"))
        {
            healthsystem.heal(10);
        }

        health = healthsystem.health; 

        if (health <= 0)
        {
            SceneManager.LoadScene("winSceneName");
        }
    }
}