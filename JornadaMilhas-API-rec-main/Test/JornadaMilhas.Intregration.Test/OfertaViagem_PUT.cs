using JornadaMilhas.API.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace JornadaMilhas.Intregration.Test;

[Collection("API Collection")]
public class OfertaViagem_PUT
{
    private readonly JornadaMilhasWebApplicationFactory _app;
    private readonly ContextCollection _fixture;

    public OfertaViagem_PUT(ContextCollection fixture, JornadaMilhasWebApplicationFactory app)
    {
        _fixture = fixture;
        _app = app;
    }

    [Fact]
    public async Task PUT_Deve_Atualizar_Uma_Oferta_Existente()
    {
        // 1. Arrange: Cria a oferta original
        var client = await _app.GetClientWithAccessTokenAsync();
        var ofertaOriginal = _fixture.OfertaFaker.Generate();
        var responsePost = await client.PostAsJsonAsync("/ofertas-viagem", ofertaOriginal);
        var ofertaCriada = await responsePost.Content.ReadFromJsonAsync<OfertaViagemResponse>();

        // 2. Modifica um dado (O seu objeto anônimo com as infos novas)
        var precoNovo = 999.99;
        var ofertaParaAtualizar = new
        {
            id = ofertaCriada!.Id,
            destino = "Londres",
            preco = precoNovo
        };

        // --- O QUE FALTAVA AQUI: O PASSO 3 (ACT) ---
        // A gente envia o objeto anônimo para a API salvar no banco
        var resultadoPut = await client.PutAsJsonAsync($"/ofertas-viagem/{ofertaCriada.Id}", ofertaParaAtualizar);
        Assert.Equal(System.Net.HttpStatusCode.NoContent, resultadoPut.StatusCode);

        // 4. Verificação (GET)
        // Agora sim, buscamos do banco para ver se o "Londres" e o "999.99" entraram
        var getResponse = await client.GetAsync($"/ofertas-viagem/{ofertaCriada.Id}");
        var ofertaNoBanco = await getResponse.Content.ReadFromJsonAsync<OfertaViagemResponse>();

        // 5. Assert Final
        Assert.NotNull(ofertaNoBanco); // [cite: 2026-03-03]
        Assert.Equal(precoNovo, ofertaNoBanco.preco); // [cite: 2026-01-16]
    }
}