using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class SpearWeapon : Weapon
{
    [Header("Spear Growth Settings")]
    public float lengthGrowthPerHit = 0.25f;    // how much the spear grows per hit

    private Transform spearVisual;
    private BoxCollider2D boxCollider;
    private Vector3 originalScale;
    private Vector2 baseColliderSize;

    protected override void Start()
    {
        base.Start();

        spearVisual = transform;
        originalScale = spearVisual.localScale;
        boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = true;

        // store the collider's original size
        baseColliderSize = boxCollider.size;
    }

    protected override void OnWeaponHit(OrbController target)
    {
        base.OnWeaponHit(target);

        // grow the spear visually
        Vector3 newScale = spearVisual.localScale;
        newScale.x += lengthGrowthPerHit;
        spearVisual.localScale = newScale;

        // recalculate collider based on original dimensions
        Vector2 newSize = baseColliderSize;
        newSize.x = baseColliderSize.x * newScale.x / originalScale.x; // grows relative to original
        boxCollider.size = newSize;

        // center collider forward along spear’s direction
        boxCollider.offset = new Vector2(newSize.x * 0.5f * Mathf.Sign(orbitDir), 0f);

        Debug.Log($"Spear grew visual X: {newScale.x:F2}, collider length: {newSize.x:F2}");
    }

    private void LateUpdate()
    {
        if (boxCollider == null) return;

        // keeps collider aligned with spear tip based on orbit direction
        boxCollider.offset = new Vector2(boxCollider.size.x * 0.5f * Mathf.Sign(orbitDir), 0f);
    }
}
