using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ScoreController : MonoBehaviour
{
    public static ScoreController Instance; // Optional: for easy access

    [SerializeField] private TMP_Text scoreText;
    private int currentScore = 0;

    void Awake()
    {
        // Optional singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        UpdateScoreDisplay();
    }

    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreDisplay();
    }

    public void SetScore(int newScore)
    {
        currentScore = newScore;
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentScore}";
            // Or use: scoreText.text = "Score: " + currentScore.ToString();
        }
    }

    // If you want to get the current score
    public int GetCurrentScore()
    {
        return currentScore;
    }
}
