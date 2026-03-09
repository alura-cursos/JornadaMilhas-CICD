using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;

namespace JornadaMilhas.Intregration.Test
{
    // Substitua 'Program' se o seu tipo de entrada tiver outro nome/namespace
    public class JornadaMilhasWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
            builder.UseEnvironment("Test");

            builder.ConfigureServices(services =>
            {
                // REMARQUE: substitua 'YourDbContext' pelo seu DbContext real
                var dbContextDescriptor = services.SingleOrDefault(
                    d => d.ServiceType?.IsGenericType == true
                         && d.ServiceType.GetGenericTypeDefinition() == typeof(DbContextOptions<>)
                );

                if (dbContextDescriptor != null)
                    services.Remove(dbContextDescriptor);

                // conexão com DB única por execução (LocalDB). Ajuste provider/connection string conforme necessário.
                var uniqueDbName = $"JornadaMilhasTest_{Guid.NewGuid():N}";
                var connectionString = $"Server=(localdb)\\mssqllocaldb;Database={uniqueDbName};Trusted_Connection=True;MultipleActiveResultSets=true";

                // Substitua 'YourDbContext' pelo seu DbContext concreto
                services.AddDbContext<YourDbContext>(options =>
                    options.UseSqlServer(connectionString));

                // Registra auth de teste
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthHandler.Scheme;
                    options.DefaultChallengeScheme = TestAuthHandler.Scheme;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.Scheme, _ => { });
            });

            var host = builder.Build();

            // Garante banco limpo e aplica migrações antes dos testes
            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                // Substitua 'YourDbContext' pelo seu DbContext concreto
                var db = services.GetRequiredService<YourDbContext>();

                // Garante que não haverá conflito com DB de runs anteriores
                db.Database.EnsureDeleted();
                db.Database.Migrate();
            }

            host.Start();
            return host;
        }
    }
}