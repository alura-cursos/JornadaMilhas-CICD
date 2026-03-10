using JornadaMilhas.API.DTO.Response;
using JornadaMilhas.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace JornadaMilhas.Intregration.Test
{
    [Collection("API Collection")]
    public class OfertaViagem_Get
    {
        private readonly JornadaMilhasWebApplicationFactory _app;
        private readonly ContextCollection _fixture;

        public OfertaViagem_Get(JornadaMilhasWebApplicationFactory app, ContextCollection fixture)
        {
            _app = app;
            _fixture = fixture;
        }

        [Fact]
        public async Task GET_Lista_ofertas_de_viagem_com_sucesso()
        {
            //arrange
            using var client = await _app.GetClientWithAccessTokenAsync();

            //act
            var resultado = await client.GetAsync("/ofertas-viagem");
            var conteudo = await resultado.Content.ReadAsStringAsync();
            Console.WriteLine($"--- CONTEÚDO DA RESPOSTA: {conteudo} ---");

            //assert
            Assert.Equal(System.Net.HttpStatusCode.OK, resultado.StatusCode);
        }

        [Fact]
        public async Task GET_Lista_ofertas_de_viagem_Sem_autorizacao()
        {
            //arrange
            using var client = _app.CreateClient();
            //act
            var resultado = await client.GetAsync("/ofertas-viagem");
            var conteudo = await resultado.Content.ReadAsStringAsync();
            Console.WriteLine($"--- CONTEÚDO DA RESPOSTA: {conteudo} ---");
            //assert
            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, resultado.StatusCode);
        }

        [Fact]
        public async Task GET_recupera_oferta_de_viagem_por_id_com_sucesso()
        {
            // 1. ARRANGE (Preparação)
            using var client = await _app.GetClientWithAccessTokenAsync();

            var novaOferta = new
            {
                rota = new { origem = "São Paulo", destino = "Paris" },
                periodo = new
                {
                    dataInicial = DateTime.Now.AddDays(1),
                    dataFinal = DateTime.Now.AddDays(10)
                },
                preco = 1500.00,
                desconto = 50.0
            };
            // 1. Envia a oferta (Agora a API devolve o objeto!)
            var respostaPost = await client.PostAsJsonAsync("/ofertas-viagem", novaOferta);

            // 2. Lê o ID direto do corpo da resposta (O "Caminho Feliz")
            var ofertaCriada = await respostaPost.Content.ReadFromJsonAsync<OfertaViagemResponse>();

            // 3. Agora o ID está na mão, sem erro de URI!
            var ofertaId = ofertaCriada.Id;

            Console.WriteLine($"--- ID CAPTURADO DO CORPO: {ofertaId} ---");

            // 4. Faz o GET por ID
            var resultado = await client.GetAsync($"/ofertas-viagem/{ofertaId}");

            // assert
            Assert.Equal(System.Net.HttpStatusCode.OK, resultado.StatusCode);
            // Garantia extra
        }

        [Fact]
        public async Task GET_Lista_Ofertas_Paginadas_Com_Sucesso()
        {
            // 1. Arrange: Cria a massa de dados (ex: 30 ofertas)
            using var client = await _app.GetClientWithAccessTokenAsync();

            // O segredo está aqui: o Bogus gera uma LISTA de objetos
            var listaDeOfertas = _fixture.OfertaFaker.Generate(30);

            // Salva tudo no banco via POST (ou direto via DAL se tiver acesso)
            foreach (var oferta in listaDeOfertas)
            {
                await client.PostAsJsonAsync("/ofertas-viagem", oferta);
            }

            // 2. Act: Pede a página 2 com 10 itens
            int pagina = 2;
            int tamanho = 10;
            var resultado = await client.GetAsync($"/ofertas-viagem?pagina={pagina}&tamanhoPorPagina={tamanho}");
            var conteudo = await resultado.Content.ReadFromJsonAsync<IEnumerable<OfertaViagemResponse>>();

            // 3. Assert
            Assert.Equal(System.Net.HttpStatusCode.OK, resultado.StatusCode);
            Assert.NotNull(conteudo);
            Assert.Equal(tamanho, conteudo.Count()); // Garante que vieram EXATAMENTE 10
        }

        [Fact]
        public async Task GET_falha_intecional_na_paginacao()
        {
            // Arrange
            using var client = await _app.GetClientWithAccessTokenAsync();
            // Act
            int pagina = -1; // Página inválida
            int tamanho = 10;
            var resultado = await client.GetAsync($"/ofertas-viagem?pagina={pagina}&tamanhoPorPagina={tamanho}");
            var conteudo = await resultado.Content.ReadAsStringAsync();
            Console.WriteLine($"--- CONTEÚDO DA RESPOSTA: {conteudo} ---");

            // Assert
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, resultado.StatusCode);
        }

        [Fact]
        public async Task GET_Recupera_dados_ultimas_paginas_vazias()
        {
            using var client = await _app.GetClientWithAccessTokenAsync();
            // Pede uma página que claramente não existe ainda
            var resultado = await client.GetAsync("/ofertas-viagem?pagina=999");
            var ofertas = await resultado.Content.ReadFromJsonAsync<IEnumerable<OfertaViagemResponse>>();

            Assert.Empty(ofertas); // Garante que veio a lista, mas sem itens
        }

        [Fact]
        public async Task Get_pagina_com_tamanho_excessivo()
        {
            using var client = await _app.GetClientWithAccessTokenAsync();

            var resultado = await client.GetAsync("/ofertas-viagem?tamanhoPorPagina=999999");
            // Você pode decidir se retorna BadRequest ou se a API "capa" o valor para no máximo 50
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, resultado.StatusCode);
        }
    }
}