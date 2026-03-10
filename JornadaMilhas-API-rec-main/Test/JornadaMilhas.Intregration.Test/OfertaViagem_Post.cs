using Azure;
using JornadaMilhas.API.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace JornadaMilhas.Intregration.Test;

[Collection("API Collection")]
public class OfertaViagem_Post
{
    private readonly JornadaMilhasWebApplicationFactory _app;
    private readonly ContextCollection _fixture;

    public OfertaViagem_Post(JornadaMilhasWebApplicationFactory app, ContextCollection fixture)
    {
        _app = app;
        _fixture = fixture;
    }

    [Fact]
    public async Task POST_Cria_Uma_Oferta_De_Viagem_Com_Dados_Aleatorios()
    {
        // Arrange
        using var client = await _app.GetClientWithAccessTokenAsync();

        // Aqui está o segredo: Geramos um objeto que a API espera (Request)
        // usando o Bogus que configuramos anteriormente.
        var ofertaRequest = _fixture.OfertaFaker.Generate();

        // Act
        var resultado = await client.PostAsJsonAsync("/ofertas-viagem", ofertaRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Created, resultado.StatusCode);

        var conteudo = await resultado.Content.ReadFromJsonAsync<OfertaViagemResponse>();
        Assert.NotNull(conteudo);
        Assert.Equal(ofertaRequest.preco, conteudo.preco); // Valida se o preço gravado é o mesmo enviado
    }

    [Fact]
    public async Task POST_Cria_uma_oferta_de_viagem_Sem_autorizacao()
    {
        //arrange

        using var client = _app.CreateClient(); // Não inclui o token de acesso aqui
        var ofertaViagem = new
        {
            // Objeto 'rota' (deve bater com RotaRequest)
            rota = new { origem = "São Paulo", destino = "Paris" },

            // Objeto 'periodo' (deve bater com PeriodoRequest)
            periodo = new
            {
                dataInicial = DateTime.Now.AddDays(1),
                dataFinal = DateTime.Now.AddDays(10)
            },

            preco = 1500.00,
            desconto = 50.0
        };

        //act
        var resultado = await client.PostAsJsonAsync("/ofertas-viagem", ofertaViagem);

        var conteudoErro = await resultado.Content.ReadAsStringAsync();
        //assert
        // Adicione isso logo após o "var response = ..."

        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, resultado.StatusCode);
    }
}