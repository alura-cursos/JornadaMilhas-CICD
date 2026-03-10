using JornadaMilhas.Dominio.Entidades;
using JornadaMilhas.Dominio.ValueObjects;
using JornadaMilhas.Integration.Test.API.DataBuilders;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Json;

namespace JornadaMilhas.Integration.Test.API;

[Collection("Jornada Milhas Collection")]
public class OfertaViagem_GET
{
    private readonly JornadaMilhasWebApplicationFactory app;

    public OfertaViagem_GET(JornadaMilhasWebApplicationFactory app)
    {
        this.app = app;
    }

    [Fact]
    public async Task Recuperar_OfertasViagens_Na_Consulta_Paginada()
    {
        //Arrange
        app.ExecuteNoContexto(context =>
        {
            context.Database.ExecuteSqlRaw("DELETE FROM OfertasViagem"); // Garanta a limpeza
            var lista = new OfertaViagemDataBuilder().Generate(80);
            context.OfertasViagem.AddRange(lista);
            context.SaveChanges();
        });

        using var client = await app.GetClientWithAccessTokenAsync();

        //Act - REMOVIDO A BARRA EXTRA ANTES DA '?'
        var response = await client.GetFromJsonAsync<ICollection<OfertaViagem>>($"/ofertas-viagem?pagina=1&tamanhoPorPagina=80");

        //Assert
        Assert.NotNull(response);
        Assert.Equal(80, response.Count());
    }

    [Fact]
    public async Task Recuperar_OfertasViagens_Na_Ultima_Pagina()
    {
        //Arrange
        app.ExecuteNoContexto(context =>
        {
            context.Database.ExecuteSqlRaw("DELETE FROM OfertasViagem");
            var lista = new OfertaViagemDataBuilder().Generate(80);
            context.OfertasViagem.AddRange(lista);
            context.SaveChanges();
        });

        using var client = await app.GetClientWithAccessTokenAsync();

        //Act - REMOVIDO A BARRA EXTRA
        var response = await client.GetFromJsonAsync<ICollection<OfertaViagem>>($"/ofertas-viagem?pagina=4&tamanhoPorPagina=25");

        //Assert
        Assert.NotNull(response);
        Assert.Equal(5, response.Count());
    }

    [Fact]
    public async Task Recuperar_OfertasViagens_Quando_Pagina_Negativa()
    {
        //Arrange
        using var client = await app.GetClientWithAccessTokenAsync();

        //Act
        // Como o seu MapGet retorna Results.BadRequest(), verificamos o StatusCode
        var response = await client.GetAsync("/ofertas-viagem?pagina=-5&tamanhoPorPagina=25");

        //Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}