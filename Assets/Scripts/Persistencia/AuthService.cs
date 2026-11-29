using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;

public static class AuthService
{
    public static string Username { get; private set; }
    public static bool IsSignedIn =>
        UnityServices.State == ServicesInitializationState.Initialized
        && AuthenticationService.Instance.IsSignedIn;

    public static async Task InitAsync()
    {
        if (UnityServices.State == ServicesInitializationState.Uninitialized)
            await UnityServices.InitializeAsync();
    }

    // El SignUp inicia sesión automáticamente si tiene éxito
    public static async Task RegisterAsync(string user, string pass)
    {
        await InitAsync();
        await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(user, pass);
        Username = user;
    }

    public static async Task LoginAsync(string user, string pass)
    {
        await InitAsync();
        await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(user, pass);
        Username = user;
    }

    public static void Logout()
    {
        if (IsSignedIn) AuthenticationService.Instance.SignOut(true);
        Username = null;
    }
}