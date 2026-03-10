using JornadaMilhas.API.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace JornadaMilhas.Intregration.Test;

[Collection("API Collection")]
public class OfertaViagem_DELETE
{
    private readonly JornadaMilhasWebApplicationFactory _app;
    private readonly ContextCollection _fixture;

    public OfertaViagem_DELETE(ContextCollection fixture, JornadaMilhasWebApplicationFactory app)
    {
        _fixture = fixture;
        _app = app;
    }

    [Fact]
    public async Task DELETE_Exclui_Uma_Oferta_De_Viagem_Com_Sucesso()
    {
        // Arrange
        var ofertaFake = _fixture.OfertaFaker.Generate();
        var client = await _app.GetClientWithAccessTokenAsync();

        // Criamos o cenário (a oferta precisa existir)
        var responsePost = await client.PostAsJsonAsync("/ofertas-viagem", ofertaFake);
        var ofertaCriada = await responsePost.Content.ReadFromJsonAsync<OfertaViagemResponse>();

        // Act
        var resultado = await client.DeleteAsync($"/ofertas-viagem/{ofertaCriada!.Id}");

        // Assert
        // O que você espera que aconteça após um delete?
        // Geralmente um HttpStatusCode.NoContent ou Ok.
        Assert.Equal(System.Net.HttpStatusCode.NoContent, resultado.StatusCode);
    }

    [Fact]
    public async Task DELETE_Tenta_Excluir_Uma_Oferta_De_Viagem_Inexistente()
    {
        // Arrange
        var client = await _app.GetClientWithAccessTokenAsync();
        int idInexistente = 9999; // ID que não existe no banco
        // Act
        var resultado = await client.DeleteAsync($"/ofertas-viagem/{idInexistente}");
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, resultado.StatusCode);
    }
}