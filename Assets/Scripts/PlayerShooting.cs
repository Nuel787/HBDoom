using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Configuración de armas")]
    public string currentWeaponName = "Rifle"; // nombre del arma actual
    public int maxAmmo = 50;
    public int currentAmmo;
    public float fireRate = 0.1f; // tiempo entre disparos
    public float reloadTime = 2f;
    public float damage = 10f;
    public float range = 100f;

    [Header("Efectos")]
    public ParticleSystem muzzleFlash;
    public AudioSource shootSound;
    public AudioSource reloadSound;
    public Camera playerCamera;

    private bool isReloading = false;
    private float nextTimeToFire = 0f;

    void Start()
    {
        if (currentAmmo <= 0)
            currentAmmo = maxAmmo;

        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    void Update()
    {
        if (isReloading)
            return;

        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        // 🔫 Disparo
        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            Shoot();
        }

        // 🔁 Recargar manualmente
        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo)
        {
            StartCoroutine(Reload());
        }
    }

    void Shoot()
    {
        currentAmmo--;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (shootSound != null)
            shootSound.Play();

        // 🔸 Raycast para detectar impacto
        if (playerCamera != null)
        {
            RaycastHit hit;
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, range))
            {
                Debug.Log("Impacto en: " + hit.transform.name);

                // Si tiene un enemigo con salud
                EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
        }
    }

    System.Collections.IEnumerator Reload()
    {
        isReloading = true;
        Debug.Log("Recargando...");

        if (reloadSound != null)
            reloadSound.Play();

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        isReloading = false;
        Debug.Log("Recarga completa!");
    }

    // 🟣 Power-up: Munición infinita
    public void ActivateInfiniteAmmo(float duration)
    {
        StartCoroutine(InfiniteAmmoRoutine(duration));
    }

    private System.Collections.IEnumerator InfiniteAmmoRoutine(float duration)
    {
        int oldAmmo = currentAmmo;
        currentAmmo = int.MaxValue;
        Debug.Log("♾️ Munición infinita activada!");

        yield return new WaitForSeconds(duration);

        currentAmmo = oldAmmo;
        Debug.Log("🔚 Munición infinita desactivada.");
    }
}
