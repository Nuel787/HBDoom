using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DoomHUDController : MonoBehaviour
{
    public Slider healthBar;
    public Slider armorBar;
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI weaponNameText;

    public PlayerStats playerStats;
    public PlayerShooting playerShooting;

    void Start()
    {
        if (playerStats != null)
        {
            healthBar.maxValue = playerStats.maxHealth;
            healthBar.value = playerStats.currentHealth;
            armorBar.maxValue = playerStats.maxArmor;
            armorBar.value = playerStats.currentArmor;
        }
    }

    void Update()
    {
        if (playerStats != null)
        {
            healthBar.value = playerStats.currentHealth;
            armorBar.value = playerStats.currentArmor;
        }

        if (playerShooting != null)
        {
            ammoText.text = $"{playerShooting.currentAmmo} / {playerShooting.maxAmmo}";
            weaponNameText.text = playerShooting.currentWeaponName;
        }
    }
}
