using System.Globalization;
using System.Text.Json;
using ColetorDadosPublicos.Data;
using ColetorDadosPublicos.Models;

namespace ColetorDadosPublicos.Services;

/// <summary>
/// Coleta cotações de moedas da AwesomeAPI (dado público) e grava no banco.
/// Exemplo de ingestão periódica de dados externos.
/// </summary>
public class ColetorService : IColetorService
{
    private readonly HttpClient _http;
    private readonly AppDbContext _db;

    // Pares de moeda a coletar.
    private static readonly string[] Pares = { "USD-BRL", "EUR-BRL" };

    public ColetorService(HttpClient http, AppDbContext db)
    {
        _http = http;
        _db = db;
    }

    public async Task<int> ColetarAsync(CancellationToken ct = default)
    {
        var url = $"https://economia.awesomeapi.com.br/json/last/{string.Join(",", Pares)}";

        using var resposta = await _http.GetAsync(url, ct);
        resposta.EnsureSuccessStatusCode();

        await using var stream = await resposta.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        var salvas = 0;
        foreach (var prop in doc.RootElement.EnumerateObject())
        {
            var item = prop.Value;
            var par = $"{item.GetProperty("code").GetString()}-{item.GetProperty("codein").GetString()}";
            var valor = decimal.Parse(
                item.GetProperty("bid").GetString()!,
                CultureInfo.InvariantCulture);

            _db.Cotacoes.Add(new Cotacao
            {
                Par = par,
                Valor = valor,
                ColetadaEm = DateTime.UtcNow
            });
            salvas++;
        }

        await _db.SaveChangesAsync(ct);
        return salvas;
    }
}
