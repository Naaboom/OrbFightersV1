using UnityEngine;

public class DaggerWeapon : Weapon
{
    public float spinGrowth = 1000f; // degrees/sec added per hit

    protected override void OnWeaponHit(OrbController target)
    {
        orbitSpeed += spinGrowth;
        Debug.Log($"Dagger spin increased to {orbitSpeed}°/s");
    }
}
