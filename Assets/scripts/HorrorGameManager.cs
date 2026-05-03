using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class HorrorGameManager : MonoBehaviour
{
    public float gameTime = 120f;

    public float blackoutEvery = 10f;
    public float blackoutDuration = 3f;

    public Light[] lightsToTurnOff;

    public PlayerMovement player;
    public MonsterAI monster;

    public string badSceneName = "BAD";

    private float blackoutTimer;

    private Color originalAmbientColor;
    private float originalAmbientIntensity;
    private bool originalFog;
    private Color originalFogColor;

    void Start()
    {
        blackoutTimer = blackoutEvery;

        originalAmbientColor = RenderSettings.ambientLight;
        originalAmbientIntensity = RenderSettings.ambientIntensity;
        originalFog = RenderSettings.fog;
        originalFogColor = RenderSettings.fogColor;
    }

    void Update()
    {
        gameTime -= Time.deltaTime;
        blackoutTimer -= Time.deltaTime;

        if (gameTime <= 0)
        {
            SceneManager.LoadScene(badSceneName);
        }

        if (blackoutTimer <= 0)
        {
            blackoutTimer = blackoutEvery;
            StartCoroutine(BlackoutEvent());
        }
    }

    IEnumerator BlackoutEvent()
    {
        foreach (Light l in lightsToTurnOff)
        {
            if (l != null)
                l.enabled = false;
        }

        RenderSettings.ambientLight = Color.black;
        RenderSettings.ambientIntensity = 0f;
        RenderSettings.fog = true;
        RenderSettings.fogColor = Color.black;

        if (player != null)
            player.canMove = false;

        if (monster != null)
            monster.StartRage();

        yield return new WaitForSeconds(blackoutDuration);

        foreach (Light l in lightsToTurnOff)
        {
            if (l != null)
                l.enabled = true;
        }

        RenderSettings.ambientLight = originalAmbientColor;
        RenderSettings.ambientIntensity = originalAmbientIntensity;
        RenderSettings.fog = originalFog;
        RenderSettings.fogColor = originalFogColor;

        if (player != null)
            player.canMove = true;

        if (monster != null)
            monster.StopRage();
    }
}