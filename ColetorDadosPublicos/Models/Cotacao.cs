namespace ColetorDadosPublicos.Models;

public class Cotacao
{
    public int Id { get; set; }
    public string Par { get; set; } = string.Empty;   // ex.: USD-BRL
    public decimal Valor { get; set; }
    public DateTime ColetadaEm { get; set; }
}
