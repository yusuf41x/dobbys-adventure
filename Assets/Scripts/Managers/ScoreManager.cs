using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] TMP_Text scoreText;

    int score = 0;

    // <-- GameManager'ın okuyacağı public özellik
    public int Score => score;

    void Start()
    {
        if (scoreText) scoreText.text = "0";
    }

    public void IncreaseScore(int amount)
    {
        if (gameManager && gameManager.GameOver) return;

        score += amount;
        if (scoreText) scoreText.text = score.ToString();
    }

    public void ResetScore()
    {
        score = 0;
        if (scoreText) scoreText.text = "0";
    }
}
