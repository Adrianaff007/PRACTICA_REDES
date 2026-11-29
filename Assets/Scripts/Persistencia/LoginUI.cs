using Fusion;
using System;
using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;

public class LoginUI : MonoBehaviour
{
    [SerializeField] GameObject loginPanel;
    [SerializeField] TMP_InputField userInput, passInput;
    [SerializeField] TextMeshProUGUI feedbackText;
    [SerializeField] TextMeshProUGUI statsText;      // en el menú principal
    [SerializeField] CanvasGroup loginGroup;

    void Start()
    {
        FusionConnector.Instance.mainMenuObject.SetActive(false);
        loginPanel.SetActive(true);
        userInput.characterLimit = 16;               // NetworkString<_16>
        passInput.contentType = TMP_InputField.ContentType.Password;
        PlayerDataService.OnProfileChanged += RefreshStats;
    }
    void OnDestroy() => PlayerDataService.OnProfileChanged -= RefreshStats;

    public void OnRegisterClicked() => Run(true);
    public void OnLoginClicked() => Run(false);

    async void Run(bool register)
    {
        string u = userInput.text.Trim(), p = passInput.text;
        if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(p))
        { feedbackText.text = Loc.Get("UI", "err_auth_empty"); return; }

        loginGroup.interactable = false;
        feedbackText.text = "...";
        try
        {
            if (register) await AuthService.RegisterAsync(u, p);
            else await AuthService.LoginAsync(u, p);

            FusionConnector.Instance.LocalPlayerName = AuthService.Username;
            await PlayerDataService.LoadAsync();

            passInput.text = "";
            feedbackText.text = "";
            loginPanel.SetActive(false);
            FusionConnector.Instance.mainMenuObject.SetActive(true);
        }
        catch (RequestFailedException ex)
        {
            Debug.LogWarning($"Auth error {ex.ErrorCode}: {ex.Message}");
            feedbackText.text = MapError(ex, register);
        }
        catch (Exception ex)
        {
            Debug.LogError(ex);
            feedbackText.text = Loc.Get("UI", "err_auth_network");
        }
        loginGroup.interactable = true;
    }

    string MapError(RequestFailedException ex, bool register)
    {
        string m = ex.Message.ToLowerInvariant();
        if (m.Contains("exist")) return Loc.Get("UI", "err_auth_exists");
        if (m.Contains("password") || m.Contains("username") || m.Contains("invalid"))
            return Loc.Get("UI", register ? "err_auth_weak" : "err_auth_wrong");
        return Loc.Get("UI", "err_auth_network");
    }

    void RefreshStats()
    {
        var s = PlayerDataService.Current;
        statsText.text = Loc.Get("UI", "stats_label", s.gamesPlayed, s.bestScore, s.totalScore);
    }

    public void OnLogoutClicked()   // botón en el menú principal
    {
        AuthService.Logout();
        FusionConnector.Instance.LocalPlayerName = null;
        FusionConnector.Instance.mainMenuObject.SetActive(false);
        loginPanel.SetActive(true);
    }
}