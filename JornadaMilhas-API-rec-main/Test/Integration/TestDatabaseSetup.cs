// Exemplo mínimo: garantir DB limpo antes de migrar
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MyDbContext>();
    db.Database.EnsureDeleted();
    db.Database.Migrate();
}