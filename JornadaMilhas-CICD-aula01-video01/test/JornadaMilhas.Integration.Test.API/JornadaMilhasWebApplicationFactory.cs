using JornadaMilhas.API.DTO.Auth;
using JornadaMilhas.Dados;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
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
            builder.ConfigureTestServices(services =>
            {
                // 1. Remove a configuração atual do Banco (se houver)
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<JornadaMilhasContext>));
                if (descriptor != null) services.Remove(descriptor);

                // 2. Força o uso da string que vem do ambiente (GitHub) ou uma fixa de teste
                services.AddDbContext<JornadaMilhasContext>(options =>
                {
                    options.UseSqlServer("Server=127.0.0.1,1433;Database=JornadaMilhas;User Id=sa;Password=SuaSenhaForte123!;TrustServerCertificate=True");
                });

                /// 3. Garantir um banco limpo, migrado e com o usuário de teste
                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<JornadaMilhasContext>();
                    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();

                    // Cria o usuário que o método GetClientWithAccessTokenAsync vai precisar
                    var identityUser = new IdentityUser
                    {
                        UserName = "tester@email.com",
                        Email = "tester@email.com",
                        EmailConfirmed = true
                    };

                    userManager.CreateAsync(identityUser, "Senha123@").GetAwaiter().GetResult();
                }
            });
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