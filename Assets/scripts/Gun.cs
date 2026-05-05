using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Gun : MonoBehaviour
{
    public Camera playerCamera;
    public Transform shootPoint;
    public GameObject bulletPrefab;

    public float fireRate = 0.25f;

    public AudioSource gunSound;
    public ParticleSystem muzzleFlash;

    public TMP_Text ammoText;

    public int bullets = 30;
    public int maxBullets = 30;

    public string badSceneName = "BAD";

    private float nextFireTime = 0f;
    private bool gameEnded = false;

    void Start()
    {
        UpdateAmmoText();
    }

    void Update()
    {
        if (gameEnded)
            return;

        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (bullets <= 0)
        {
            EndBad();
            return;
        }

        if (bulletPrefab == null || shootPoint == null || playerCamera == null)
            return;

        nextFireTime = Time.time + fireRate;

        bullets--;
        UpdateAmmoText();

        if (gunSound != null)
            gunSound.Play();

        if (muzzleFlash != null)
            muzzleFlash.Play();

        Quaternion bulletRotation = Quaternion.LookRotation(playerCamera.transform.forward);
        Instantiate(bulletPrefab, shootPoint.position, bulletRotation);

        if (bullets <= 0)
        {
            EndBad();
        }
    }

    void UpdateAmmoText()
    {
        if (ammoText != null)
        {
            ammoText.text = "Ammo: " + bullets + " / " + maxBullets;
        }
    }

    void EndBad()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        SceneManager.LoadScene(badSceneName);
    }
}