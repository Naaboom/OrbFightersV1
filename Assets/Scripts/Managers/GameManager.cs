using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Orb Prefabs")]
    public OrbController[] orbPrefabs;

    [Header("Spawn Points")]
    public Transform spawnLeft;
    public Transform spawnRight;

    [Header("UI")]
    public TextMeshProUGUI winnerText;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip winSound;

    private List<OrbController> orbs = new List<OrbController>();
    private bool battleOver = false;

    void Start()
    {
        winnerText.text = "";
    }

    public void StartBattle(int leftIndex, int rightIndex)
    {
        // stops invalid index access
        leftIndex = Mathf.Clamp(leftIndex, 0, orbPrefabs.Length - 1);
        rightIndex = Mathf.Clamp(rightIndex, 0, orbPrefabs.Length - 1);

        if (orbPrefabs.Length == 0)
        {
            Debug.LogError("GameManager: No orb prefabs assigned!");
            return;
        }

        // spawns selected orbs
        OrbController leftOrb = Instantiate(orbPrefabs[leftIndex], spawnLeft.position, Quaternion.identity);
        OrbController rightOrb = Instantiate(orbPrefabs[rightIndex], spawnRight.position, Quaternion.identity);

        orbs.Clear();
        orbs.Add(leftOrb);
        orbs.Add(rightOrb);

        battleOver = false;
        winnerText.text = "";
    }

    private bool intenseTriggered = false;
    void Update()
    {
        // removes destroyed orbs
        orbs.RemoveAll(o => o == null);

        // winner check
        if (!battleOver && orbs.Count == 1)
        {
            battleOver = true;
            string winnerName = orbs[0].gameObject.name.Replace("(Clone)", "").Trim();
            EndBattle(winnerName);
        }

        // restart battle with R
        if (Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene("BattleScene");

        if (!intenseTriggered)
        {
            foreach (var orb in orbs)
            {
                if (orb != null && orb.health <= 40)
                {
                    intenseTriggered = true;
                    MusicManager.Instance.PlayMusic(MusicManager.Instance.intenseMusic);
                    break;
                }
            }
        }
    }

    void EndBattle(string winnerName)
    {
        winnerText.text = $"{winnerName} Wins!";

        // plays win sound
        if (audioSource && winSound)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(winSound);
        }

        // fade out music after win
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.FadeOut(MusicManager.Instance.fadeDuration);
        }
    }
}
