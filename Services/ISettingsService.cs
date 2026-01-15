namespace FlipTap.Services;

/// <summary>
/// Serviço para gerenciamento de configurações do app
/// </summary>
public interface ISettingsService
{
    /// <summary>
    /// Tema atual do app (true = Dark, false = Light)
    /// </summary>
    bool IsDarkMode { get; set; }

    /// <summary>
    /// Habilitar som no sorteio
    /// </summary>
    bool IsSoundEnabled { get; set; }

    /// <summary>
    /// Habilitar vibração/háptico no sorteio
    /// </summary>
    bool IsVibrationEnabled { get; set; }

    /// <summary>
    /// Aplica o tema atual ao app
    /// </summary>
    void ApplyTheme();

    /// <summary>
    /// Alterna entre os temas Light e Dark
    /// </summary>
    void ToggleTheme();
}
