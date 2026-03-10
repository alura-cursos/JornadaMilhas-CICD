using JornadaMilhas.API.DTO.Auth;
using JornadaMilhas.Dados;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace JornadaMilhas.Integration.Test.API
{
    public class JornadaMilhasWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // 1. Avisa que é ambiente de TESTE (isso pula as migrações pesadas do Program.cs)
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // 2. Remove a config original (Azure)
                services.RemoveAll(typeof(DbContextOptions<JornadaMilhasContext>));

                // 3. Injeta a config de Teste (Localhost ou SQLite)
                services.AddDbContext<JornadaMilhasContext>(options =>
                    options
                        .UseLazyLoadingProxies()
                        .UseSqlServer("Server=localhost,11433;Database=JornadaMilhasV3;User Id=sa;Password=Alura#2024;Encrypt=false;TrustServerCertificate=true;MultipleActiveResultSets=true;"));
            });

            base.ConfigureWebHost(builder);
        }

        public async Task<HttpClient> GetClientWithAccessTokenAsync()
        {
            var client = this.CreateClient();
            var user = new UserDTO { Email = "tester@email.com", Password = "Senha123@" };

            try
            {
                var resultado = await client.PostAsJsonAsync("/auth-login", user);
                if (!resultado.IsSuccessStatusCode)
                {
                    var erro = await resultado.Content.ReadAsStringAsync();
                    // Coloca um breakpoint aqui! Se cair aqui, a gente descobre o porquê do erro.
                    throw new Exception($"Erro no login: {resultado.StatusCode} - {erro}");
                }

                var result = await resultado.Content.ReadFromJsonAsync<UserTokenDTO>();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result!.Token);
            }
            catch (Exception ex)
            {
                // Se der Timeout, ele vai cair aqui.
                throw new Exception("O banco de dados não respondeu ao login. Verifique se o container está rodando.", ex);
            }

            return client;
        }

        // Dentro da sua JornadaMilhasWebApplicationFactory
        public void ExecuteNoContexto(Action<JornadaMilhasContext> acao)
        {
            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<JornadaMilhasContext>();
            acao(context);
        }

        public T ExecuteNoContexto<T>(Func<JornadaMilhasContext, T> acao)
        {
            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<JornadaMilhasContext>();
            return acao(context);
        }

        public async Task ResetarBancoDeDados(JornadaMilhasContext context)
        {
            // Limpa as tabelas na ordem inversa das chaves estrangeiras
            context.OfertasViagem.RemoveRange(context.OfertasViagem);
            context.Rota.RemoveRange(context.Rota);

            await context.SaveChangesAsync();
        }
    }
}