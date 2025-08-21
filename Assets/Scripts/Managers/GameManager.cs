using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] PlayerController playerController;
    [SerializeField] TMP_Text timeText;
    [SerializeField] GameObject gameOverText;
    [SerializeField] ScoreManager scoreManager;     // <-- Managers altındaki ScoreManager'ı sürükle

    [Header("Time")]
    [SerializeField] float startTime = 30f;

    [Header("Return To Menu")]
    [SerializeField] string menuSceneName = "Scene_Menu";
    [SerializeField] bool returnOnAnyKey = true;    // true: tuşa basınca dön
    [SerializeField] float autoReturnDelay = 2.0f;  // false ise bu kadar sn sonra dön
    [SerializeField] bool pauseOnGameOver = true;   // game over'da zamanı dondur

    float timeLeft;
    bool gameOver;

    public bool GameOver => gameOver;

    void Start()
    {
        timeLeft = startTime;
        if (gameOverText) gameOverText.SetActive(false);
    }

    void Update()
    {
        if (!gameOver) DecreaseTime();
    }

    public void IncreaseTime(float amount) => timeLeft += amount;

    void DecreaseTime()
    {
        timeLeft -= Time.deltaTime;
        if (timeText) timeText.text = timeLeft.ToString("F1");

        if (timeLeft <= 0f)
            PlayerGameOver();
    }

    void PlayerGameOver()
    {
        if (gameOver) return;
        gameOver = true;

        if (playerController) playerController.enabled = false;
        if (gameOverText) gameOverText.SetActive(true);

        if (pauseOnGameOver) Time.timeScale = 0f;

        // Final skoru al ve gönder (fire-and-forget)
        int finalScore = scoreManager ? scoreManager.Score : 0;
        string playerName = PlayerPrefs.GetString("PLAYER_NAME", "Runner");
        _ = UGSLeaderboardService.I.SubmitAsync(finalScore, playerName);

        // Menüye dönüş
        if (returnOnAnyKey) StartCoroutine(WaitForAnyKeyThenReturn());
        else                StartCoroutine(ReturnAfterDelay(autoReturnDelay));
    }

    IEnumerator WaitForAnyKeyThenReturn()
    {
        yield return null; // aynı frame tuş basımını yakalamamak için
        while (!Input.anyKeyDown) yield return null;
        ReturnToMenu();
    }

    IEnumerator ReturnAfterDelay(float seconds)
    {
        // zaman dondurulduysa gerçek zamanı kullan
        float t = 0f;
        while (t < seconds) { t += Time.unscaledDeltaTime; yield return null; }
        ReturnToMenu();
    }

    // Butona bağlamak istersen public bırakıyorum
    public void ReturnToMenu()
    {
        if (pauseOnGameOver) Time.timeScale = 1f;   // dondurduysak geri aç
        SceneManager.LoadScene(menuSceneName);
    }
}
