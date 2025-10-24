using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Configuración de salud del enemigo")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Efectos opcionales")]
    public ParticleSystem deathEffect;
    public AudioSource deathSound;

    void Start()
    {
        currentHealth = maxHealth;
    }

    // 📉 Cuando recibe daño
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log($"{gameObject.name} recibió {amount} de daño. Salud restante: {currentHealth}");

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log($"{gameObject.name} ha muerto.");

        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        if (deathSound != null)
            deathSound.Play();

        Destroy(gameObject); // destruye al enemigo
    }
}
