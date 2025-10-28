using UnityEngine;

public class SwordWeapon : Weapon
{
    public float damageGrowth = 1f;

    protected override void OnWeaponHit(OrbController target)
    {
        baseDamage += damageGrowth;
        Debug.Log($"Sword damage increased to {baseDamage}");
    }
}
