using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(CircleCollider2D))]
public class ShockwaveExplosion : MonoBehaviour
{
    private CircleCollider2D col;
    private StaffWeapon owner;
    private float damage;
    private float targetRadius;
    private float force;
    private float duration = 0.6f;
    private HashSet<OrbController> hitTargets = new();

    [Header("Visuals")]
    public SpriteRenderer ringSprite;
    public Color startColor = new Color(1f, 1f, 1f, 0.8f);
    public Color endColor = new Color(1f, 1f, 1f, 0f);

    public void Initialize(StaffWeapon owner, float damage, float radius, float force)
    {
        this.owner = owner;
        this.damage = damage;
        this.targetRadius = radius;
        this.force = force;

        col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;

        // start fully reset
        col.radius = 0f;
        if (ringSprite != null)
        {
            ringSprite.transform.localScale = Vector3.zero; // starts small
            ringSprite.color = startColor;
        }

        StartCoroutine(ExpandAndFade());
    }

    private IEnumerator ExpandAndFade()
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / duration);

            // linear growth from 0 to target
            float currentRadius = Mathf.Lerp(0f, targetRadius, progress);
            col.radius = currentRadius;

            if (ringSprite != null)
            {
                // syncs with collider size
                ringSprite.transform.localScale = Vector3.one * currentRadius * 2f * 0.1f;
                ringSprite.color = Color.Lerp(startColor, endColor, progress);
            }

            yield return null;
        }

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        OrbController orb = col.GetComponentInParent<OrbController>();

        // ignore owner orb & duplicate hits
        if (orb == null || hitTargets.Contains(orb)) return;
        if (owner != null && orb == owner.owner.GetComponent<OrbController>()) return;

        hitTargets.Add(orb);

        orb.TakeDamage(damage);
        orb.TriggerHitFeedback();

        // push/stun
        Rigidbody2D rb = orb.GetComponent<Rigidbody2D>();
        if (rb)
        {
            Vector2 dir = (orb.transform.position - transform.position).normalized;
            rb.AddForce(dir * force, ForceMode2D.Impulse);
        }

        // power attack on successful hit
        owner?.GainPower();
    }
}
