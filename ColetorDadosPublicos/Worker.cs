using ColetorDadosPublicos.Services;

namespace ColetorDadosPublicos;

public class Worker : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<Worker> _logger;
    private readonly TimeSpan _intervalo;

    public Worker(IServiceProvider services, ILogger<Worker> logger, IConfiguration config)
    {
        _services = services;
        _logger = logger;
        var minutos = config.GetValue<int?>("Coleta:IntervaloMinutos") ?? 60;
        _intervalo = TimeSpan.FromMinutes(minutos);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Coletor iniciado. Intervalo: {Min} min.", _intervalo.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var coletor = scope.ServiceProvider.GetRequiredService<IColetorService>();
                var qtd = await coletor.ColetarAsync(stoppingToken);
                _logger.LogInformation("Coleta às {Hora}: {Qtd} registro(s) salvo(s).",
                    DateTimeOffset.Now, qtd);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Falha na coleta; tentando novamente no próximo ciclo.");
            }

            await Task.Delay(_intervalo, stoppingToken);
        }
    }
}
