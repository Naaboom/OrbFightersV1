using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [Header("Scrolling Settings")]
    public float scrollSpeed = 0.1f;    // background scroll speed
    public Vector2 direction = Vector2.left;    // scrolling direction

    private Renderer rend;
    private Vector2 offset;

    void Start()
    {
        rend = GetComponent<Renderer>();
        if (rend == null)
            Debug.LogError("No Renderer found on background object!");
    }

    void Update()
    {
        // moves texture offset based on time
        offset += direction.normalized * scrollSpeed * Time.deltaTime;
        rend.material.mainTextureOffset = offset;
    }
}
