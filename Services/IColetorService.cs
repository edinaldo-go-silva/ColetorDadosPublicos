namespace ColetorDadosPublicos.Services;

public interface IColetorService
{
    /// <summary>Coleta os dados da fonte pública e persiste. Retorna quantos registros salvou.</summary>
    Task<int> ColetarAsync(CancellationToken ct = default);
}
