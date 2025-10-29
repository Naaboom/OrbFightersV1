using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class UIButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Button Animation Settings")]
    public float hoverScale = 1.2f;
    public float normalScale = 1f;
    public float scaleSpeed = 10f;

    [Header("Button Sound Settings")]
    public AudioClip hoverSound;
    public AudioClip clickSound;
    private AudioSource audioSource;

    [Header("Scene Management")]
    public string sceneToLoad;

    private bool isHovered = false;
    private bool isLoading = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;  // dont need spatial for 2d ok
    }

    void Update()
    {
        float targetScale = isHovered ? hoverScale : normalScale;
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * targetScale, Time.deltaTime * scaleSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isLoading) return; // prevents sound spam while loading
        isHovered = true;
        PlaySound(hoverSound);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isLoading) return;
        isHovered = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isLoading) return;
        isLoading = true;
        StartCoroutine(HandleClick());
    }

    private IEnumerator HandleClick()
    {
        // click sound
        if (clickSound != null)
            audioSource.PlayOneShot(clickSound);

        // wait for click sound to finish or .25 sec
        float waitTime = (clickSound != null) ? clickSound.length : 0.25f;
        yield return new WaitForSeconds(waitTime);

        // fade music before changing scene
        if (MusicManager.Instance != null)
        {
            if (sceneToLoad == "TitleScene")
            {
                MusicManager.Instance.FadeToMenuMusic();
            }
            else if (sceneToLoad == "BattleScene")
            {
                MusicManager.Instance.PlayMusic(MusicManager.Instance.battleMusic);
            }
        }

        // scene change
        if (!string.IsNullOrEmpty(sceneToLoad))
            SceneManager.LoadScene(sceneToLoad);
        else
            QuitGame();
    }


    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
    }

    private void QuitGame()
    {
        Debug.Log("Quit button clicked. Exiting game");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
