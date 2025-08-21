using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] GameObject namePanel;        // Canvas/NamePanel
    [SerializeField] GameObject mainMenuPanel;    // Canvas/MainMenuPanel
    [SerializeField] GameObject leaderboardPanel; // Canvas/LeaderboardPanel

    [Header("Inputs")]
    [SerializeField] TMP_InputField nameInput;    // NamePanel/NameInput

    [Header("Settings")]
    [SerializeField] string gameSceneName = "MainLevel";
    const string NameKey = "PLAYER_NAME";

    void Start()
    {
        bool hasName = PlayerPrefs.HasKey(NameKey);
        ShowOnly(hasName ? mainMenuPanel : namePanel);   // İlk açılış durumu

        if (!hasName) FocusNameInput();
    }

    // --- Buttons ---

    // Confirm (NamePanel)
    public void ConfirmName()
    {
        var n = (nameInput?.text ?? "").Trim();
        if (string.IsNullOrEmpty(n)) n = $"Runner{Random.Range(1000, 9999)}";
        if (n.Length > 16) n = n.Substring(0, 16);

        PlayerPrefs.SetString(NameKey, n);
        PlayerPrefs.Save();

        ShowMainMenu();    // isim kaydolduktan sonra menüye geç
    }

    // Play (MainMenuPanel)
    public void Play()
    {
        if (!PlayerPrefs.HasKey(NameKey)) { ShowNamePanel(); return; }
        SceneManager.LoadScene(gameSceneName);
    }

    // Leaderboard (MainMenuPanel)
    public void ShowLeaderboard()
    {
        ShowOnly(leaderboardPanel);
        // Panel açılınca listeyi yenile
        leaderboardPanel.GetComponent<LeaderboardPanel>()?.RefreshNow();
    }

    // --- YENİ: Change Name (MainMenuPanel'deki butona bağla) ---
    public void OpenChangeName()
    {
        // mevcut ismi input'a yaz (yoksa boş bırak)
        if (nameInput) nameInput.text = PlayerPrefs.GetString(NameKey, "");
        ShowNamePanel();
        FocusNameInput();
    }

    // Back/Close (LeaderboardPanel)
    public void ShowMainMenu()   => ShowOnly(mainMenuPanel);
    public void ShowNamePanel()  => ShowOnly(namePanel);

    // --- Core ---
    void ShowOnly(GameObject target)
    {
        if (namePanel)        namePanel.SetActive(target == namePanel);
        if (mainMenuPanel)    mainMenuPanel.SetActive(target == mainMenuPanel);
        if (leaderboardPanel) leaderboardPanel.SetActive(target == leaderboardPanel);
    }

    // --- YENİ: input'u odakla (daha iyi UX) ---
    void FocusNameInput()
    {
        if (!nameInput) return;
        nameInput.Select();
        nameInput.ActivateInputField();
        nameInput.caretPosition = nameInput.text?.Length ?? 0;
    }
}
