using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text missionText;

    public int totalScore = 5;

    private int currentScore = 0;

    private void Start()
    {
        UpdateUI();

        if (missionText != null)
            missionText.text = "Mission: Kureleri Topla!";
    }

    public void AddScore(int amount)
    {
        currentScore += amount;

        if (currentScore >= totalScore)
        {
            currentScore = totalScore;

            if (missionText != null)
                missionText.text = "Görev Tamamlandı! Tüm küreler toplandı.";
        }
        else
        {
            if (missionText != null)
                missionText.text = "Küre toplandı!";
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Puan: " + currentScore + " / " + totalScore;
    }
}