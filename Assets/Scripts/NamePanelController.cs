using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NamePanelController : MonoBehaviour
{
    [SerializeField] TMP_InputField nameInput;
    [SerializeField] GameObject panel;   // NamePanel
    [SerializeField] Button confirmButton;

    const string Key = "PLAYER_NAME";

    void Awake()
    {
        // Butonu koddan bağla
        if (confirmButton != null)
            confirmButton.onClick.AddListener(OnConfirm);
    }

    void OnEnable()
    {
        panel.SetActive(!PlayerPrefs.HasKey(Key));
    }

    public void OnConfirm()
    {
        var n = (nameInput.text ?? "").Trim();
        if (string.IsNullOrEmpty(n)) n = $"Runner{Random.Range(1000,9999)}";
        if (n.Length > 16) n = n[..16];

        PlayerPrefs.SetString(Key, n);
        PlayerPrefs.Save();
        panel.SetActive(false);
    }

    public static string PlayerName => PlayerPrefs.GetString(Key, "Runner");
}
