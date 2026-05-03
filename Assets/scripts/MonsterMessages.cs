using UnityEngine;
using TMPro;

public class MonsterMessages : MonoBehaviour
{
    public GameObject messagePanel;
    public TMP_Text messageText;

    public float messageEvery = 19f;

    public string[] messages =
    {
        "Ready or not... I'm coming.",
        "Right behind you.",
        "We're in the same room.",
        "Rise and shine.",
        "I will get you.",
        "You can't hide forever.",
        "I can hear you breathing.",
        "Don't turn around.",
        "Your flashlight won't save you.",
        "Run while you still can."
    };

    private float timer;
    private bool messageIsShowing = false;
    private int lastMessageIndex = -1;

    void Start()
    {
        timer = messageEvery;

        if (messagePanel != null)
            messagePanel.SetActive(false);
    }

    void Update()
    {
        if (messageIsShowing)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
            {
                HideMessage();
            }

            return;
        }

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            ShowRandomMessage();
            timer = messageEvery;
        }
    }

    void ShowRandomMessage()
    {
        if (messagePanel == null || messageText == null || messages.Length == 0)
            return;

        int randomIndex = Random.Range(0, messages.Length);

        // عشان ما يكرر نفس الجملة مرتين وراء بعض
        if (messages.Length > 1)
        {
            while (randomIndex == lastMessageIndex)
            {
                randomIndex = Random.Range(0, messages.Length);
            }
        }

        lastMessageIndex = randomIndex;

        messageText.text = messages[randomIndex];
        messagePanel.SetActive(true);

        messageIsShowing = true;
    }

    void HideMessage()
    {
        if (messagePanel != null)
            messagePanel.SetActive(false);

        messageIsShowing = false;
    }
}