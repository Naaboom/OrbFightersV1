using UnityEngine;
using UnityEngine.UI;

public class SelectionManager : MonoBehaviour
{
    [Header("Orb Prefabs & Icons")]
    public OrbController[] orbPrefabs;
    public Sprite[] orbIcons;

    [Header("Left Player UI")]
    public Image leftIcon;
    public Button leftPrevButton;
    public Button leftNextButton;

    [Header("Right Player UI")]
    public Image rightIcon;
    public Button rightPrevButton;
    public Button rightNextButton;

    [Header("Begin Battle Button")]
    public Button beginButton;

    [Header("Managers")]
    public GameManager gameManager;
    public Canvas selectionCanvas; // whole UI canvas

    private int leftIndex = 0;
    private int rightIndex = 1;

    void Start()
    {
        leftPrevButton.onClick.AddListener(() => ChangeSelection(-1, true));
        leftNextButton.onClick.AddListener(() => ChangeSelection(1, true));
        rightPrevButton.onClick.AddListener(() => ChangeSelection(-1, false));
        rightNextButton.onClick.AddListener(() => ChangeSelection(1, false));

        beginButton.onClick.AddListener(OnBeginBattle);

        UpdateIcons();
    }

    void ChangeSelection(int direction, bool isLeft)
    {
        if (isLeft)
        {
            leftIndex = (leftIndex + direction + orbPrefabs.Length) % orbPrefabs.Length;
        }
        else
        {
            rightIndex = (rightIndex + direction + orbPrefabs.Length) % orbPrefabs.Length;
        }

        UpdateIcons();
    }

    void UpdateIcons()
    {
        leftIcon.sprite = orbIcons[leftIndex];
        rightIcon.sprite = orbIcons[rightIndex];
    }

    void OnBeginBattle()
    {
        // fade out the menu music before starting battle
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayMusic(MusicManager.Instance.battleMusic);

        // hide UI
        selectionCanvas.enabled = false;

        // tell the GameManager to spawn chosen orbs
        gameManager.StartBattle(leftIndex, rightIndex);
    }
}
