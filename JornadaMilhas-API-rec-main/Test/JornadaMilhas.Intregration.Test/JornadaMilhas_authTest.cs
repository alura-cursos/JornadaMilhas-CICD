using JornadaMilhas.API.DTO.Auth;
using System.Net.Http.Json;

namespace JornadaMilhas.Intregration.Test;

public class JornadaMilhas_authTest
{
    [Fact]
    public async Task POST_Efetua_login_com_sucesso()
    {
        //arrange
        var app = new JornadaMilhasWebApplicationFactory();

        var user = new UserDTO { Email = "tester@email.com", Password = "Senha123@" };

        using var client = app.CreateClient();
        //act
        var resultado = await client.PostAsJsonAsync("/auth-login", user);
        //assert
        Assert.Equal(System.Net.HttpStatusCode.OK, resultado.StatusCode);
    }
}