using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    public int maxAmmo = 100;
    public int currentAmmo;
    public float fireRate = 0.2f;
    private float nextFireTime;

    private PlayerStats stats;

    void Start()
    {
        currentAmmo = maxAmmo;
        stats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time > nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (currentAmmo <= 0 && !stats.HasInfiniteAmmo())
        {
            Debug.Log("Sin munición!");
            return;
        }

        if (!stats.HasInfiniteAmmo())
            currentAmmo--;

        float totalDamage = stats.baseDamage * stats.damageMultiplier;
        Debug.Log("💥 Disparo hecho. Daño: " + totalDamage);
    }

    public void AddAmmo(int amount)
    {
        currentAmmo = Mathf.Min(currentAmmo + amount, maxAmmo);
        Debug.Log("Munición actual: " + currentAmmo);
    }
}