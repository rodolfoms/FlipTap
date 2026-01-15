namespace FlipTap.Services;

/// <summary>
/// Implementação do serviço de configurações
/// </summary>
public class SettingsService : ISettingsService
{
    private const string DarkModeKey = "FlipTap_IsDarkMode";
    private const string SoundKey = "FlipTap_IsSoundEnabled";
    private const string VibrationKey = "FlipTap_IsVibrationEnabled";

    public bool IsDarkMode
    {
        get => Preferences.Default.Get(DarkModeKey, GetSystemThemeDefault());
        set
        {
            Preferences.Default.Set(DarkModeKey, value);
            ApplyTheme();
        }
    }

    public bool IsSoundEnabled
    {
        get => Preferences.Default.Get(SoundKey, true);
        set => Preferences.Default.Set(SoundKey, value);
    }

    public bool IsVibrationEnabled
    {
        get => Preferences.Default.Get(VibrationKey, true);
        set => Preferences.Default.Set(VibrationKey, value);
    }

    public void ApplyTheme()
    {
        if (Application.Current is null)
            return;

        Application.Current.UserAppTheme = IsDarkMode
            ? AppTheme.Dark
            : AppTheme.Light;
    }

    public void ToggleTheme()
    {
        IsDarkMode = !IsDarkMode;
    }

    private static bool GetSystemThemeDefault()
    {
        return Application.Current?.RequestedTheme == AppTheme.Dark;
    }
}
