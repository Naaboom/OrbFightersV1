using UnityEngine;

public class FloatUpDown : MonoBehaviour
{
    [Header("Floating Settings")]
    public float amplitude = 0.5f;  // how far it moves up/down
    public float speed = 1f;    // how fast it moves

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition; // remember starting position
    }

    void Update()
    {
        // offset using sin wave
        float newY = startPos.y + Mathf.Sin(Time.time * speed) * amplitude;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);
    }
}
