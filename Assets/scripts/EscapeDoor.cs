using UnityEngine;
using UnityEngine.SceneManagement;

public class EscapeDoor : MonoBehaviour
{
    public string winSceneName = "GOOD";

    private bool won = false;

    void OnTriggerEnter(Collider other)
    {
        if (won)
            return;

        if (other.CompareTag("Player"))
        {
            won = true;
            SceneManager.LoadScene(winSceneName);
        }
    }
}