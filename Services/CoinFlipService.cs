namespace FlipTap.Services;

/// <summary>
/// Implementação do serviço de sorteio de cara ou coroa
/// </summary>
public class CoinFlipService : ICoinFlipService
{
    private readonly Random _random;
    private int _headsCount;
    private int _tailsCount;

    private const string HeadsCountKey = "FlipTap_HeadsCount";
    private const string TailsCountKey = "FlipTap_TailsCount";

    public CoinFlipService()
    {
        _random = new Random();
        LoadHistory();
    }

    public int HeadsCount => _headsCount;
    public int TailsCount => _tailsCount;
    public int TotalFlips => _headsCount + _tailsCount;

    public async Task<bool> FlipCoinAsync()
    {
        // Simula um pequeno delay para efeito de animação
        await Task.Delay(100);

        var isHeads = _random.Next(2) == 0;

        if (isHeads)
            _headsCount++;
        else
            _tailsCount++;

        SaveHistory();

        return isHeads;
    }

    public void ResetHistory()
    {
        _headsCount = 0;
        _tailsCount = 0;
        SaveHistory();
    }

    private void LoadHistory()
    {
        _headsCount = Preferences.Default.Get(HeadsCountKey, 0);
        _tailsCount = Preferences.Default.Get(TailsCountKey, 0);
    }

    private void SaveHistory()
    {
        Preferences.Default.Set(HeadsCountKey, _headsCount);
        Preferences.Default.Set(TailsCountKey, _tailsCount);
    }
}
