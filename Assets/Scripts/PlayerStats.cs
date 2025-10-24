using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public int maxArmor = 100;
    public int currentArmor;
    public float baseDamage = 10f;
    public float damageMultiplier = 1f;

    private bool infiniteAmmo = false;
    private bool doubleDamage = false;

    void Start()
    {
        currentHealth = maxHealth;
        currentArmor = 0;
    }

    public void AddHealth(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        Debug.Log("Vida actual: " + currentHealth);
    }

    public void AddArmor(int amount)
    {
        currentArmor = Mathf.Min(currentArmor + amount, maxArmor);
        Debug.Log("Armadura actual: " + currentArmor);
    }

    public void ActivateDoubleDamage(float duration)
    {
        if (!doubleDamage)
            StartCoroutine(DoubleDamageRoutine(duration));
    }

    private System.Collections.IEnumerator DoubleDamageRoutine(float duration)
    {
        doubleDamage = true;
        damageMultiplier = 2f;
        Debug.Log("🔥 Doble daño activado!");
        yield return new WaitForSeconds(duration);
        damageMultiplier = 1f;
        doubleDamage = false;
        Debug.Log("💤 Doble daño terminado.");
    }

    public void ActivateInfiniteAmmo(float duration)
    {
        if (!infiniteAmmo)
            StartCoroutine(InfiniteAmmoRoutine(duration));
    }

    private System.Collections.IEnumerator InfiniteAmmoRoutine(float duration)
    {
        infiniteAmmo = true;
        Debug.Log("♾️ Munición infinita activada!");
        yield return new WaitForSeconds(duration);
        infiniteAmmo = false;
        Debug.Log("💤 Munición infinita terminada.");
    }

    public bool HasInfiniteAmmo()
    {
        return infiniteAmmo;
    }
}