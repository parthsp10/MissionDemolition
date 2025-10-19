using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MissionDemolition : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text levelText;
    public TMP_Text shotsText;
    public Button switchViewButton;
    public Button restartButton;
    public Button nextButton;        

    [Header("Game Over UI")]
    public GameObject gameOverPanel; 
    public Button playAgainButton;   

    [Header("Win UI")]
    public GameObject winPanel;      

    [Header("Level Setup")]
    public Transform slingshot;      
    public Transform castleAnchor;   
    public GameObject[] castlePrefabs;

    [Header("Rules")]
    public int maxShotsPerLevel = 6;
    public float outOfShotsDelay = 1.5f;

    // runtime
    int levelIndex = 0;
    int shotsTaken = 0;
    GameObject currentCastle;
    bool won = false;
    bool gameOver = false;

    void Start()
    {
        if (switchViewButton) switchViewButton.onClick.AddListener(() => FollowCam.SetPOI(slingshot));
        if (restartButton)     restartButton.onClick.AddListener(RestartLevel);
        if (nextButton)        nextButton.onClick.AddListener(NextLevel);
        if (playAgainButton)   playAgainButton.onClick.AddListener(PlayAgain);

        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winPanel)      winPanel.SetActive(false);
        if (nextButton)    nextButton.gameObject.SetActive(false);

        BuildLevel();
        UpdateUI();
    }

    void BuildLevel()
    {
        if (currentCastle) Destroy(currentCastle);

        if (castlePrefabs != null && castlePrefabs.Length > 0 &&
            levelIndex >= 0 && levelIndex < castlePrefabs.Length &&
            castlePrefabs[levelIndex] != null)
        {
            currentCastle = Instantiate(castlePrefabs[levelIndex],
                                        castleAnchor.position, Quaternion.identity, castleAnchor);
        }

        shotsTaken = 0;
        won = false;
        gameOver = false;

        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winPanel)      winPanel.SetActive(false);
        if (nextButton)    nextButton.gameObject.SetActive(false);

        FollowCam.SetPOI(slingshot);
        UpdateUI();
    }

    public static void NotifyShotFired()
    {
        var md = FindObjectOfType<MissionDemolition>();
        if (md == null || md.gameOver || md.won) return;

        md.shotsTaken++;
        md.UpdateUI();

        if (md.shotsTaken >= md.maxShotsPerLevel)
        {
            md.Invoke(nameof(md.CheckOutOfShots), md.outOfShotsDelay);
        }
    }

    void CheckOutOfShots()
    {
        if (!won && !gameOver) ShowGameOver();
    }

    void ShowGameOver()
    {
        gameOver = true;
        if (gameOverPanel) gameOverPanel.SetActive(true);
    }

    public void NotifyWin()
    {
        if (won || gameOver) return;
        won = true;

        if (winPanel)   winPanel.SetActive(true);
        if (nextButton) nextButton.gameObject.SetActive(true);
    }

    void UpdateUI()
    {
        int total = Mathf.Max(1, castlePrefabs == null ? 1 : castlePrefabs.Length);
        if (levelText) levelText.text = $"Level: {levelIndex + 1} / {total}";
        if (shotsText) shotsText.text = $"Shots: {shotsTaken} / {maxShotsPerLevel}";
    }

    void RestartLevel() => BuildLevel();

    void NextLevel()
    {
        if (castlePrefabs == null || castlePrefabs.Length == 0) return;
        levelIndex = Mathf.Clamp(levelIndex + 1, 0, castlePrefabs.Length - 1);
        BuildLevel();
    }

    void PlayAgain()
    {
        levelIndex = 0;
        BuildLevel();
    }
}
