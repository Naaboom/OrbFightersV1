using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class StaffProjectile : MonoBehaviour
{
    private Rigidbody2D rb;
    private StaffWeapon owner;
    private float damage;
    private float speed;
    private float bonusRadius;

    [Header("Explosion Settings")]
    public GameObject explosionPrefab;
    public float baseExplosionRadius = 2f;
    public float explosionForce = 8f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(StaffWeapon owner, float damage, float speed, float bonusRadius)
    {
        this.owner = owner;
        this.damage = damage;
        this.speed = speed;
        this.bonusRadius = bonusRadius;

        rb.velocity = transform.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        // ignore collisions with owner
        if (owner != null && col.transform.IsChildOf(owner.owner)) return;

        Explode();
    }

    private void Explode()
    {
        if (explosionPrefab != null)
        {
            var explosionObj = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            var shockwave = explosionObj.GetComponent<ShockwaveExplosion>();
            if (shockwave != null)
            {
                float radius = baseExplosionRadius + bonusRadius;
                shockwave.Initialize(owner, damage, radius, explosionForce);
            }
        }

        // play explosion sound once per projectile
        if (owner != null && owner.explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(owner.explosionSound, transform.position);
        }

        Destroy(gameObject);
    }
}
