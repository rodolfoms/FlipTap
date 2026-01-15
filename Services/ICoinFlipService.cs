namespace FlipTap.Services;

/// <summary>
/// Serviço para sorteio de cara ou coroa
/// </summary>
public interface ICoinFlipService
{
    /// <summary>
    /// Realiza o sorteio e retorna o resultado
    /// </summary>
    /// <returns>True para Cara, False para Coroa</returns>
    Task<bool> FlipCoinAsync();

    /// <summary>
    /// Total de sorteios que resultaram em Cara
    /// </summary>
    int HeadsCount { get; }

    /// <summary>
    /// Total de sorteios que resultaram em Coroa
    /// </summary>
    int TailsCount { get; }

    /// <summary>
    /// Total de sorteios realizados
    /// </summary>
    int TotalFlips { get; }

    /// <summary>
    /// Reseta o histórico de sorteios
    /// </summary>
    void ResetHistory();
}
