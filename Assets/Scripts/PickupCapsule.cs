using UnityEngine;

public enum CapsuleType { Health, Armor, Ammo, DoubleDamage, Speed, InfiniteAmmo }

public class PickupCapsule : MonoBehaviour
{
    public CapsuleType type;
    public float powerUpDuration = 10f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerStats player = other.GetComponent<PlayerStats>();
        PlayerMovement movement = other.GetComponent<PlayerMovement>();
        WeaponSystem weapon = other.GetComponent<WeaponSystem>();

        if (player == null) return;

        switch (type)
        {
            case CapsuleType.Health:
                player.AddHealth(25);
                break;
            case CapsuleType.Armor:
                player.AddArmor(25);
                break;
            case CapsuleType.Ammo:
                weapon.AddAmmo(30);
                break;
            case CapsuleType.DoubleDamage:
                player.ActivateDoubleDamage(powerUpDuration);
                break;
            case CapsuleType.Speed:
                movement.ActivateSpeedBoost(powerUpDuration);
                break;
            case CapsuleType.InfiniteAmmo:
                player.ActivateInfiniteAmmo(powerUpDuration);
                break;
        }

        Destroy(gameObject);
    }
}