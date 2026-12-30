using ColetorDadosPublicos;
using ColetorDadosPublicos.Data;
using ColetorDadosPublicos.Services;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

builder.Services.AddHttpClient<IColetorService, ColetorService>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

// Cria o banco/tabelas na primeira execução (demo).
// Em produção, use Migrations: dotnet ef migrations add Inicial && dotnet ef database update
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

host.Run();
