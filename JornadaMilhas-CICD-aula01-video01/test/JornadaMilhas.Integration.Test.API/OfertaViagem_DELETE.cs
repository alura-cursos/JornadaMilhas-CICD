using JornadaMilhas.Dados;
using JornadaMilhas.Dominio.Entidades;
using JornadaMilhas.Dominio.ValueObjects;
using System.Net;

namespace JornadaMilhas.Integration.Test.API;

[Collection("Jornada Milhas Collection")]
public class OfertaViagem_DELETE
{
    private readonly JornadaMilhasWebApplicationFactory app;

    public OfertaViagem_DELETE(JornadaMilhasWebApplicationFactory app)
    {
        this.app = app;
    }

    [Fact]
    public async Task Deletar_OfertaViagem_PorId()
    {
        // Arrange
        var ofertaExistente = app.ExecuteNoContexto(context =>
        {
            var oferta = context.OfertasViagem.FirstOrDefault()
                         ?? new OfertaViagem { };

            if (oferta.Id == 0) { context.Add(oferta); context.SaveChanges(); }
            return oferta;
        });

        using var client = await app.GetClientWithAccessTokenAsync();

        // Act
        var response = await client.DeleteAsync($"/ofertas-viagem/{ofertaExistente.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}