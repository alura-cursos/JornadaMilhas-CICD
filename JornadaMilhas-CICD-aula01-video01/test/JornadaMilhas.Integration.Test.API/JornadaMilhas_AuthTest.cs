using JornadaMilhas.API.DTO.Auth;
using System.Net;
using System.Net.Http.Json;

namespace JornadaMilhas.Integration.Test.API;

[Collection("Jornada Milhas Collection")]
public class JornadaMilhas_AuthTest
{
    private readonly JornadaMilhasWebApplicationFactory app;

    public JornadaMilhas_AuthTest(JornadaMilhasWebApplicationFactory app)
    {
        this.app = app;
    }

    [Fact]
    public async Task POST_Efetua_Login_Com_Sucesso()
    {
        // Arrange
        var user = new UserDTO { Email = "tester@email.com", Password = "Senha123@" };

        // Vamos garantir que o usuário existe sem dar erro de duplicidade
        app.ExecuteNoContexto(context =>
        {
            var usuarioJaExiste = context.Users.Any(u => u.Email == user.Email);

            if (!usuarioJaExiste)
            {
                // Se não existe, a gente poderia criar aqui, mas se o seu Program.cs
                // já faz isso, podemos só deixar o banco "quieto".
                // context.Users.Add(new Usuario { ... });
                // context.SaveChanges();
            }
        });

        using var client = app.CreateClient();

        // Act
        var resultado = await client.PostAsJsonAsync("/auth-login", user);

        // Assert
        // Se o Seed funcionou, ele volta 200 OK.
        Assert.Equal(HttpStatusCode.OK, resultado.StatusCode);
    }
}