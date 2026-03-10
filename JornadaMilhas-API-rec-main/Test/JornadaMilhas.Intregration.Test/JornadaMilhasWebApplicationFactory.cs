using JornadaMilhas.API.DTO.Auth;
using JornadaMilhas.Dados;
using JornadaMilhas.Dominio.Entidades;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class JornadaMilhasWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll(typeof(DbContextOptions<JornadaMilhasContext>));

            services.AddDbContext<JornadaMilhasContext>(options =>
                options
                .UseLazyLoadingProxies()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=JornadaMilhasV3;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False"));
        });

        // 1. Primeiro, criamos o host
        var host = base.CreateHost(builder);

        // 2. Criamos um escopo para acessar o banco com segurança
        using (var scope = host.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<JornadaMilhasContext>();

            // Garante que o banco e as tabelas existam
            context.Database.EnsureCreated();

            // 3. O SEED: Verificamos se já existe uma rota, se não, criamos uma!
            if (!context.Rota.Any())
            {
                context.Rota.Add(new Rota("São Paulo", "Paris"));
                context.SaveChanges();
            }
        }

        // 4. Retornamos o host já com o banco alimentado
        return host;
    }

    // Dentro da sua Factory ou no setup do cliente

    public async Task<HttpClient> GetClientWithAccessTokenAsync()
    {
        // Configure as opções aqui para evitar problemas de redirecionamento (HTTPS/Login)
        var client = this.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var user = new UserDTO { Email = "tester@email.com", Password = "Senha123@" };
        var response = await client.PostAsJsonAsync("/auth-login", user);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<UserTokenDTO>();
        Console.WriteLine($"Token obtido: {result.Token}");

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.Token!);

        return client;
    }
}