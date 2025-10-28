using UnityEngine;

public class StaffWeapon : Weapon
{
    [Header("Staff Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireCooldown = 1.5f;
    public float projectileSpeed = 12f;

    [Header("Power Growth")]
    public float radiusGrowth = 0.4f;
    public int damageGrowth = 1;

    [Header("Audio")]
    public AudioClip explosionSound;    // plays when the orb explodes

    private float lastFireTime;
    private int bonusDamage = 0;
    private float bonusRadius = 0f;

    protected override void Update()
    {
        base.Update();

        // autofire every cooldown time
        if (Time.time - lastFireTime >= fireCooldown)
        {
            ShootProjectile();
            lastFireTime = Time.time;
        }
    }

    private void ShootProjectile()
    {
        if (projectilePrefab == null || firePoint == null) return;

        // spawn projectile
        GameObject projObj = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        StaffProjectile proj = projObj.GetComponent<StaffProjectile>();

        if (proj != null)
        {
            float totalDamage = baseDamage + bonusDamage;
            proj.Initialize(this, totalDamage, projectileSpeed, bonusRadius);
        }
    }

    // called by ShockwaveExplosion when it hits something
    public void GainPower()
    {
        bonusDamage += damageGrowth;
        bonusRadius += radiusGrowth;
        Debug.Log($"[StaffWeapon] Power increased → Damage: {baseDamage + bonusDamage}, Radius Bonus: {bonusRadius:F1}");
    }
}