using UnityEngine;
using TMPro;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(OrbPhysicsController))]
public class OrbController : MonoBehaviour
{
    [Header("Stats")]
    public float health = 100f;

    [Header("References")]
    public TMP_Text healthText;
    public SpriteRenderer outlineSprite;

    private SpriteRenderer sprite;
    private Color originalColor;
    private OrbPhysicsController physicsController;

    protected virtual void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        originalColor = sprite.color;
        physicsController = GetComponent<OrbPhysicsController>();

        UpdateHealthUI();
    }

    public virtual void TakeDamage(float dmg)
    {
        health -= dmg;
        UpdateHealthUI();

        // trigger physics freeze
        if (physicsController)
            physicsController.TriggerHitFreeze();

        if (health <= 0)
            Destroy(gameObject);
    }

    public void TriggerHitFeedback()
    {
        if (physicsController)
            physicsController.TriggerHitFreeze();
    }

    protected void UpdateHealthUI()
    {
        if (healthText)
            healthText.text = Mathf.RoundToInt(health).ToString();
    }
}
