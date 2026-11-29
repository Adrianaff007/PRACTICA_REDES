using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.CloudSave;
using UnityEngine;

[Serializable]
public class PlayerProfile
{
    public int gamesPlayed, bestScore, totalScore, lastScore;
    public string lastPlayedUtc = "";
}

public static class PlayerDataService
{
    public static PlayerProfile Current { get; private set; } = new PlayerProfile();
    public static event Action OnProfileChanged;

    static readonly HashSet<string> Keys = new HashSet<string>
        { "games_played", "best_score", "total_score", "last_score", "last_played_utc" };

    public static async Task LoadAsync()
    {
        Current = new PlayerProfile();
        try
        {
            var data = await CloudSaveService.Instance.Data.Player.LoadAsync(Keys);
            if (data.TryGetValue("games_played", out var a)) Current.gamesPlayed = a.Value.GetAs<int>();
            if (data.TryGetValue("best_score", out var b)) Current.bestScore = b.Value.GetAs<int>();
            if (data.TryGetValue("total_score", out var c)) Current.totalScore = c.Value.GetAs<int>();
            if (data.TryGetValue("last_score", out var d)) Current.lastScore = d.Value.GetAs<int>();
            if (data.TryGetValue("last_played_utc", out var e)) Current.lastPlayedUtc = e.Value.GetAs<string>();
        }
        catch (Exception ex) { Debug.LogError("CloudSave Load: " + ex.Message); }
        OnProfileChanged?.Invoke();
    }

    public static async Task RegisterGameAsync(int score)
    {
        if (!AuthService.IsSignedIn) return;

        Current.gamesPlayed++;
        Current.totalScore += score;
        Current.lastScore = score;
        Current.bestScore = Mathf.Max(Current.bestScore, score);
        Current.lastPlayedUtc = DateTime.UtcNow.ToString("o");

        var data = new Dictionary<string, object>
        {
            { "games_played", Current.gamesPlayed },
            { "best_score", Current.bestScore },
            { "total_score", Current.totalScore },
            { "last_score", Current.lastScore },
            { "last_played_utc", Current.lastPlayedUtc },
        };
        try { await CloudSaveService.Instance.Data.Player.SaveAsync(data); }
        catch (Exception ex) { Debug.LogError("CloudSave Save: " + ex.Message); }
        OnProfileChanged?.Invoke();
    }
}