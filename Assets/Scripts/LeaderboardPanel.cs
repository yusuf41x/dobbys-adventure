using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Unity.Services.Leaderboards.Models;
using Unity.Services.Authentication;

public class LeaderboardPanel : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] Transform content;
    [SerializeField] GameObject rowPrefab;
    [SerializeField] Button refreshBtn;
    [SerializeField] TMP_Text statusText;

    const string NameKey = "PLAYER_NAME";
    bool isRefreshing;

    void OnEnable()
    {
        _ = Refresh();                 
    }

    void Start()
    {
        if (refreshBtn != null)
        {
            refreshBtn.onClick.RemoveAllListeners();
            refreshBtn.onClick.AddListener(RefreshNow); 
        }
    }
    public void RefreshNow() => _ = Refresh();

    async System.Threading.Tasks.Task Refresh()
    {
        if (isRefreshing) return;
        isRefreshing = true;

        if (statusText) statusText.text = "Loading...";
        if (refreshBtn) refreshBtn.interactable = false;

        List<LeaderboardEntry> list = null;
        try
        {
            list = await UGSLeaderboardService.I.GetTopAsync(50);
        }
        catch (System.Exception e)
        {
            Debug.LogError("[LB] Refresh error: " + e);
        }

        Draw(list ?? new List<LeaderboardEntry>());

        if (statusText)
        {
            if (list != null && list.Count > 0)
                statusText.text = $"Total {list.Count} Players";
            else
                statusText.text = string.IsNullOrEmpty(UGSLeaderboardService.I?.LastError)
                                  ? "No records found"
                                  : "Error: " + UGSLeaderboardService.I.LastError;
        }

        if (refreshBtn) refreshBtn.interactable = true;
        isRefreshing = false;
    }
    void Back()
    {
        
    }
    void Draw(List<LeaderboardEntry> list)
    {
        if (!content || !rowPrefab)
        {
            Debug.LogWarning("[LB] Content veya RowPrefab atanmadı.");
            return;
        }

        foreach (Transform t in content) Destroy(t.gameObject);

        string myPlayerId = AuthenticationService.Instance.IsSignedIn
            ? AuthenticationService.Instance.PlayerId
            : null;
        string myLocalName = PlayerPrefs.GetString(NameKey, "Runner");

        for (int i = 0; i < list.Count; i++)
        {
            var entry = list[i];
            var rowGO = Instantiate(rowPrefab, content);

            var rowUI = rowGO.GetComponent<LeaderboardRowUI>();

            string displayName = ExtractName(entry.Metadata);
            if (string.IsNullOrEmpty(displayName) &&
                !string.IsNullOrEmpty(myPlayerId) &&
                entry.PlayerId == myPlayerId)
            {
                displayName = myLocalName;
            }

            int scoreInt;
            try { scoreInt = (int)entry.Score; }
            catch { scoreInt = Mathf.RoundToInt((float)entry.Score); }

            if (rowUI != null)
            {
                rowUI.Set(i + 1, string.IsNullOrEmpty(displayName) ? "Runner" : displayName, scoreInt);
            }
            else
            {
                var texts = rowGO.GetComponentsInChildren<TMP_Text>(true);
                if (texts.Length >= 3)
                {
                    texts[0].text = (i + 1).ToString();                                  
                    texts[1].text = string.IsNullOrEmpty(displayName) ? "Runner" : displayName; 
                    texts[2].text = scoreInt.ToString();                                  
                }
                else
                {
                    Debug.LogWarning("[LB] Row prefab içinde 3 TMP_Text bekleniyordu.");
                }
            }
        }
    }

    string ExtractName(string metadata)
    {
        if (string.IsNullOrEmpty(metadata)) return null;
        var m = metadata.Trim();
        if (m == "{}" || m == "null") return null;

        if (!m.StartsWith("{"))
            return m.Trim('"');

        string v = TryGetJsonValue(m, "name")
                ?? TryGetJsonValue(m, "playerName")
                ?? TryGetJsonValue(m, "displayName");
        return string.IsNullOrEmpty(v) ? null : v;
    }

    string TryGetJsonValue(string json, string key)
    {
        var match = Regex.Match(json, $"\"{key}\"\\s*:\\s*\"([^\"]*)\"", RegexOptions.IgnoreCase);
        return match.Success ? match.Groups[1].Value : null;
    }
}
