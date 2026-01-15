using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlipTap.Services;

namespace FlipTap.ViewModels;

/// <summary>
/// ViewModel principal da tela de sorteio
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly ICoinFlipService _coinFlipService;
    private readonly ISettingsService _settingsService;

    // Constantes de texto para os lados da moeda
    private const string CoinText = "?";
    private const string HeadsText = "C";   // Cara
    private const string TailsText = "K";   // Coroa (K de Koroa para diferenciar)

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ResultText))]
    [NotifyPropertyChangedFor(nameof(CoinDisplayText))]
    [NotifyPropertyChangedFor(nameof(HasResult))]
    [NotifyPropertyChangedFor(nameof(ResultColor))]
    [NotifyPropertyChangedFor(nameof(CoinBackgroundColor))]
    private bool? _lastResult;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FlipCoinCommand))]
    private bool _isFlipping;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ThemeIcon))]
    [NotifyPropertyChangedFor(nameof(ThemeText))]
    private bool _isDarkMode;

    [ObservableProperty]
    private int _headsCount;

    [ObservableProperty]
    private int _tailsCount;

    [ObservableProperty]
    private int _totalFlips;

    public MainViewModel(ICoinFlipService coinFlipService, ISettingsService settingsService)
    {
        _coinFlipService = coinFlipService;
        _settingsService = settingsService;

        IsDarkMode = _settingsService.IsDarkMode;
        UpdateStats();
    }

    public string ResultText => LastResult switch
    {
        true => "Cara!",
        false => "Coroa!",
        _ => "Toque para sortear"
    };

    public string CoinDisplayText => LastResult switch
    {
        true => HeadsText,
        false => TailsText,
        _ => CoinText
    };

    public string HeadsDisplayText => HeadsText;
    public string TailsDisplayText => TailsText;

    public bool HasResult => LastResult.HasValue;

    public Color ResultColor => LastResult switch
    {
        true => Application.Current?.UserAppTheme == AppTheme.Dark
            ? Color.FromArgb("#818CF8")
            : Color.FromArgb("#6366F1"),
        false => Application.Current?.UserAppTheme == AppTheme.Dark
            ? Color.FromArgb("#FBBF24")
            : Color.FromArgb("#F59E0B"),
        _ => Application.Current?.UserAppTheme == AppTheme.Dark
            ? Color.FromArgb("#64748B")
            : Color.FromArgb("#94A3B8")
    };

    public Color CoinBackgroundColor => LastResult switch
    {
        true => Application.Current?.UserAppTheme == AppTheme.Dark
            ? Color.FromArgb("#312E81")  // Indigo escuro
            : Color.FromArgb("#E0E7FF"), // Indigo claro
        false => Application.Current?.UserAppTheme == AppTheme.Dark
            ? Color.FromArgb("#78350F")  // Amber escuro
            : Color.FromArgb("#FEF3C7"), // Amber claro
        _ => Colors.Transparent
    };

    // Ícones de tema (caracteres ASCII simples)
    public string ThemeIcon => IsDarkMode ? "L" : "D";  // L = Light (claro), D = Dark (escuro)
    public string ThemeText => IsDarkMode ? "Claro" : "Escuro";

    [RelayCommand(CanExecute = nameof(CanFlip))]
    private async Task FlipCoinAsync()
    {
        IsFlipping = true;

        try
        {
            // Vibração háptica se habilitada
            if (_settingsService.IsVibrationEnabled)
            {
                try
                {
                    HapticFeedback.Default.Perform(HapticFeedbackType.Click);
                }
                catch
                {
                    // Ignora se o dispositivo não suportar
                }
            }

            // Aguarda a animação da moeda (tempo sincronizado com animação no code-behind)
            await Task.Delay(700);

            LastResult = await _coinFlipService.FlipCoinAsync();
            UpdateStats();

            // Anuncia resultado para leitores de tela
            SemanticScreenReader.Announce($"Resultado: {ResultText}");

            // Vibração de sucesso
            if (_settingsService.IsVibrationEnabled)
            {
                try
                {
                    HapticFeedback.Default.Perform(HapticFeedbackType.LongPress);
                }
                catch
                {
                    // Ignora se o dispositivo não suportar
                }
            }
        }
        finally
        {
            IsFlipping = false;
        }
    }

    private bool CanFlip() => !IsFlipping;

    [RelayCommand]
    private void ToggleTheme()
    {
        _settingsService.ToggleTheme();
        IsDarkMode = _settingsService.IsDarkMode;
        OnPropertyChanged(nameof(ResultColor));
        OnPropertyChanged(nameof(CoinBackgroundColor));

        var themeAnnounce = IsDarkMode ? "Modo escuro ativado" : "Modo claro ativado";
        SemanticScreenReader.Announce(themeAnnounce);
    }

    [RelayCommand]
    private async Task ResetHistoryAsync()
    {
        var confirm = await Application.Current!.MainPage!.DisplayAlert(
            "Zerar Histórico",
            "Deseja realmente zerar o histórico de sorteios?",
            "Sim, zerar",
            "Cancelar");

        if (confirm)
        {
            _coinFlipService.ResetHistory();
            LastResult = null;
            UpdateStats();
            SemanticScreenReader.Announce("Histórico zerado");
        }
    }

    [RelayCommand]
    private async Task ShareResultAsync()
    {
        if (!HasResult)
            return;

        var resultado = LastResult == true ? "CARA" : "COROA";
        var shareText = $"FlipTap: Deu {resultado}!\n\nEstatísticas:\nCaras: {HeadsCount}\nCoroas: {TailsCount}\nTotal: {TotalFlips}\n\nBaixe o app e faça seus sorteios!";

        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Text = shareText,
            Title = "Compartilhar resultado"
        });
    }

    private void UpdateStats()
    {
        HeadsCount = _coinFlipService.HeadsCount;
        TailsCount = _coinFlipService.TailsCount;
        TotalFlips = _coinFlipService.TotalFlips;
    }
}
