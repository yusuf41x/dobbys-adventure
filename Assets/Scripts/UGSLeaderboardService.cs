using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

using Unity.Services.Core;
using Unity.Services.Core.Environments;            // <-- environment seçmek için
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;

public class UGSLeaderboardService : MonoBehaviour
{
    public static UGSLeaderboardService I { get; private set; }

    [Header("UGS Settings")]
    [Tooltip("Dashboard'da oluşturduğun ortam adı: production veya development")]
    [SerializeField] private string environmentName = "production";  
    [Tooltip("Dashboard > Leaderboards içindeki ID (harf büyük/küçük duyarlı)")]
    [SerializeField] private string leaderboardId = "highscore";

    public string LastError { get; private set; }

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    async void Start()
    {
        try { await EnsureReady(); }
        catch (Exception e)
        {
            LastError = e.Message;
            Debug.LogError("[UGS] Init/SignIn ERROR (Start): " + e);
        }
    }

    private async Task EnsureReady()
    {
        // Initialize (environment ile)
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            var opts = new InitializationOptions().SetEnvironmentName(environmentName);
            await UnityServices.InitializeAsync(opts);
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log($"[UGS] Init+SignIn OK (env={environmentName}, playerId={AuthenticationService.Instance.PlayerId})");
        }
    }

    public async Task SubmitAsync(int score, string playerName)
    {
        try
        {
            await EnsureReady();

            var opts = new AddPlayerScoreOptions
            {
                Metadata = new Dictionary<string, string> { { "name", playerName } }
            };

            Debug.Log($"[UGS] Submit: score={score}, name={playerName}");
            var res = await LeaderboardsService.Instance.AddPlayerScoreAsync(leaderboardId, score, opts);

            Debug.Log($"[UGS] Submit OK: rank={res.Rank} meta={res.Metadata}");
        }
        catch (Exception e)
        {
            LastError = e.Message;
            Debug.LogError("[UGS] Submit ERROR: " + e);
        }
    }

    public async Task<List<LeaderboardEntry>> GetTopAsync(int limit = 50)
    {
        try
        {
            await EnsureReady();

            var page = await LeaderboardsService.Instance.GetScoresAsync(
                leaderboardId,
                new GetScoresOptions { Limit = limit }
            );

            return page?.Results ?? new List<LeaderboardEntry>();
        }
        catch (Exception e)
        {
            LastError = e.Message;
            Debug.LogError("[UGS] GetTop ERROR: " + e);
            return new List<LeaderboardEntry>();
        }
    }
    public string CurrentEnvironment => environmentName;
    public string CurrentLeaderboardId => leaderboardId;
}
