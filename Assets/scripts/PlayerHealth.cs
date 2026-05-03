using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int hp = 100;
    public TMP_Text hpText;

    public string deathSceneName = "BAD";

    void Start()
    {
        UpdateHpText();
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;

        if (hp < 0)
            hp = 0;

        UpdateHpText();

        if (hp <= 0)
        {
            Die();
        }
    }

    void UpdateHpText()
    {
        if (hpText != null)
        {
            hpText.text = "Health: " + hp;
        }
    }

    void Die()
    {
        SceneManager.LoadScene(deathSceneName);
    }
}