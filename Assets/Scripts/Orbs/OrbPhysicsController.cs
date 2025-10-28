using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class OrbPhysicsController : MonoBehaviour
{
    [Header("Movement & Bounce")]
    public float moveForce = 8f;
    public float maxSpeed = 14f;
    public float minSpeed = 4f;
    public float bounceDamp = 0.9f; // how much speed to keep after wall bounce
    public float forceGrowthRate = 5f; // builds momentum slowly

    [Header("Freeze Feedback")]
    public float hitFreezeTime = 0.08f;
    public Color hitColor = Color.white;

    [Header("Physics")]
    public PhysicsMaterial2D bouncyMaterial;
    public float gravityScale = 0f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip bounceSound;


    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Color originalColor;
    private bool isFrozen = false;
    private float currentForce;





    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        originalColor = sprite.color;
        currentForce = moveForce;

        rb.gravityScale = gravityScale;
        rb.sharedMaterial = bouncyMaterial;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        // gives random launch direction
        Vector2 dir = Random.insideUnitCircle.normalized;
        rb.AddForce(dir * moveForce, ForceMode2D.Impulse);
    }

    private void FixedUpdate()
    {
        if (isFrozen) return;

        // the gradual force buildup
        currentForce = Mathf.Min(currentForce + forceGrowthRate * Time.fixedDeltaTime, maxSpeed);

        // clamp velocity to stop buggy infinite speed
        if (rb.velocity.magnitude < minSpeed)
            rb.velocity = rb.velocity.normalized * minSpeed;

        rb.velocity = Vector2.ClampMagnitude(rb.velocity, maxSpeed);
        rb.AddForce(Random.insideUnitCircle * 0.2f, ForceMode2D.Force);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts.Length == 0) return;

        // reflects direction based on wall normal
        Vector2 normal = collision.contacts[0].normal;
        Vector2 reflected = Vector2.Reflect(rb.velocity, normal);

        // adds small random angle so it doesnt get stuck bouncing vertically
        float randomAngle = Random.Range(-15f, 15f);
        reflected = Quaternion.Euler(0, 0, randomAngle) * reflected;

        // keeps original speed magnitude to keep energy
        reflected = reflected.normalized * rb.velocity.magnitude;

        // dampen slightly to stop infinite acceleration
        float bounceDamp = 0.95f;
        rb.velocity = reflected * bounceDamp;

        // bounce sound
        if (audioSource && bounceSound)
            audioSource.PlayOneShot(bounceSound);
    }



    // called externally when hit by weapon
    public void TriggerHitFreeze()
    {
        if (!isFrozen)
            StartCoroutine(FreezeAndResume());
    }


    // cool hit effect
    private IEnumerator FreezeAndResume()
    {
        isFrozen = true;

        Vector2 storedVel = rb.velocity;
        rb.velocity = Vector2.zero;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;

        sprite.color = hitColor;

        yield return new WaitForSeconds(hitFreezeTime);

        sprite.color = originalColor;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.velocity = storedVel;

        isFrozen = false;
    }
}
