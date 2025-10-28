using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class Weapon : MonoBehaviour
{
    [Header("References")]
    public Transform owner;
    public Rigidbody2D rb;
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;

    [Header("Orbit Settings")]
    public float orbitRadius = 1.5f;
    public float orbitSpeed = 180f;
    public float startAngle = 0f;
    public float orbitDir = 1f; // +1 = clockwise | -1 = counterclockwise

    [Header("Combat Settings")]
    public float baseDamage = 10f;
    public float hitCooldown = 0.15f;
    public float bounceForce = 12f;

    [Header("Audio Clips")]
    public AudioClip[] hitSounds;   // multiple hit variants
    public AudioClip ricochetSound; // when weapons clash

    private float angle;
    private Dictionary<OrbController, float> lastHitTimes = new();

    // intialization
    protected virtual void Start()
    {
        angle = startAngle;

        if (owner == null && transform.parent != null)
            owner = transform.parent;

        if (owner == null)
            Debug.LogWarning($"{name} has no owner set!", this);
        else
            Debug.Log($"{name} owner assigned to {owner.name}", this);

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // update loop
    protected virtual void Update() => OrbitAroundOwner();

    protected virtual void OrbitAroundOwner()
    {
        if (owner == null) return;

        // update orbit angle based on direction and speed
        angle += orbitSpeed * orbitDir * Time.deltaTime;
        float rad = angle * Mathf.Deg2Rad;

        // calculates offset from orb center
        Vector3 offset = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0) * orbitRadius;
        transform.position = owner.position + offset;

        // makes the weapon face outward away from orb center
        transform.right = offset.normalized * orbitDir;

        // flip sprite horizontally if orbit direction reversed
        if (spriteRenderer != null)
            spriteRenderer.flipX = orbitDir < 0;
    }

    // collision handling
    protected virtual void OnTriggerEnter2D(Collider2D col)
    {
        if (owner == null) return;

        // weapon vs weapon for ricochet
        Weapon otherWeapon = col.GetComponent<Weapon>();
        if (otherWeapon != null)
        {
            // stops race condition, only one weapon handles the ricochet
            // literally the longest time spent figuring out why ricochet wasnt working until i heard about race conditions were a thing
            if (otherWeapon.GetInstanceID() > GetInstanceID())
                return;

            Rigidbody2D myOrb = owner.GetComponent<Rigidbody2D>();
            Rigidbody2D otherOrb = otherWeapon.owner.GetComponent<Rigidbody2D>();

            if (myOrb && otherOrb)
            {
                Vector2 dir = (myOrb.position - otherOrb.position).normalized;
                float bouncePower = 8f;

                myOrb.AddForce(dir * bouncePower, ForceMode2D.Impulse);
                otherOrb.AddForce(-dir * bouncePower, ForceMode2D.Impulse);
            }

            // reverse orbit directions
            orbitDir *= -1f;
            otherWeapon.orbitDir *= -1f;

            Debug.Log($"{name} ricocheted! New orbitDir = {orbitDir}, {otherWeapon.name} = {otherWeapon.orbitDir}");

            // flip both sprites visually
            if (spriteRenderer != null)
                spriteRenderer.flipX = orbitDir < 0;
            if (otherWeapon.spriteRenderer != null)
                otherWeapon.spriteRenderer.flipX = otherWeapon.orbitDir < 0;

            PlaySound(ricochetSound);

            return;
        }

        // weapon vs orb
        OrbController hitOrb = col.GetComponentInParent<OrbController>();
        OrbController ownerOrb = owner.GetComponent<OrbController>();

        if (hitOrb == null || ownerOrb == null || hitOrb == ownerOrb)
            return;

        // per target cooldown
        lastHitTimes.TryGetValue(hitOrb, out float lastHit);
        if (Time.time - lastHit < hitCooldown) return;
        lastHitTimes[hitOrb] = Time.time;

        // apply damage and feedback
        hitOrb.TakeDamage(baseDamage);
        hitOrb.TriggerHitFeedback();

        // knockback
        Vector2 knockDir = (hitOrb.transform.position - ownerOrb.transform.position).normalized;
        Rigidbody2D targetRb = hitOrb.GetComponent<Rigidbody2D>();
        if (targetRb)
        {
            targetRb.velocity = Vector2.zero;
            targetRb.AddForce(knockDir * bounceForce, ForceMode2D.Impulse);
        }

        // plays random hit sound
        if (hitSounds != null && hitSounds.Length > 0)
        {
            AudioClip clip = hitSounds[Random.Range(0, hitSounds.Length)];
            PlaySound(clip);
        }

        // custom weapon effects
        OnWeaponHit(hitOrb);
    }

    // helpers
    protected void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip, 1f);
    }

    protected virtual void OnWeaponHit(OrbController target) { }
}
