using ColetorDadosPublicos.Models;
using Microsoft.EntityFrameworkCore;

namespace ColetorDadosPublicos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cotacao> Cotacoes => Set<Cotacao>();
}
