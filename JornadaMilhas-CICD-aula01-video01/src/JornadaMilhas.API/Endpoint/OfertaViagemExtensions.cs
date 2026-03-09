using JornadaMilhas.API.DTO.Request;
using JornadaMilhas.API.DTO.Response;
using JornadaMilhas.API.Service;
using JornadaMilhas.Dados.Database;
using JornadaMilhas.Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace JornadaMilhas.API.Endpoint;

public static class OfertaViagemExtensions
{
    public static void AddEndPointOfertas(this WebApplication app)
    {
        app.MapPost("/ofertas-viagem", async ([FromServices] OfertaViagemConverter converter, [FromServices] EntityDAL<OfertaViagem> entityDAL, [FromBody] OfertaViagemRequest ofertaReq) =>
        {
            OfertaViagem oferta = new();
            try
            {
                oferta = converter.RequestToEntity(ofertaReq);
                if (oferta.EhValido)
                {
                    await entityDAL.Adicionar(oferta);
                    return Results.Ok();
                }
                throw new Exception("Oferta inválida");
            }
            catch (Exception ex)
            {
                return Results.Problem($"Erro:{oferta.Erros} => {ex.Message}");
            }
        }).WithTags("Oferta Viagem").WithSummary("Adiciona uma nova oferta de viagem.").WithOpenApi().RequireAuthorization();

        app.MapGet("/ofertas-viagem/{id}", ([FromServices] OfertaViagemConverter converter, [FromServices] EntityDAL<OfertaViagem> entityDAL, int id) =>
        {
            var oferta = entityDAL.RecuperarPor(a => a.Id == id);
            if (oferta is null) return Results.NotFound();
            return Results.Ok(converter.EntityToResponse(oferta));
        }).WithTags("Oferta Viagem").WithSummary("Obtem oferta de viagem por id.").WithOpenApi().RequireAuthorization();

        app.MapDelete("/ofertas-viagem/{id}", async ([FromServices] OfertaViagemConverter converter, [FromServices] EntityDAL<OfertaViagem> entityDAL, int id) =>
        {
            var oferta = entityDAL.RecuperarPor(a => a.Id == id);
            if (oferta is null)
            {
                return Results.NotFound($"Oferta com ID={id} para exclusão não encontrado.");
            }
            await entityDAL.Deletar(oferta);
            return Results.NoContent();
        }).WithTags("Oferta Viagem").WithSummary("Deleta uma oferta de viagem por id.").WithOpenApi().RequireAuthorization();

        app.MapPut("/ofertas-viagem", async ([FromServices] OfertaViagemConverter converter, [FromServices] EntityDAL<OfertaViagem> entityDAL, [FromBody] OfertaViagemEditRequest ofertaReq) =>
        {
            var ofertaExistente = entityDAL.RecuperarPor(a => a.Id == ofertaReq.Id);

            if (ofertaExistente is null) return Results.NotFound();

            var ofertaConvertida = converter.RequestToEntity(ofertaReq);

            // ATUALIZAÇÃO SEGURA:
            ofertaExistente.Preco = ofertaReq.preco;
            ofertaExistente.Periodo = ofertaConvertida.Periodo;

            // Aqui está o truque: como não temos o RotaId no Request,
            // usamos o objeto de rota que o conversor criou.
            if (ofertaConvertida.Rota is not null)
            {
                ofertaExistente.Rota = ofertaConvertida.Rota;
            }

            await entityDAL.Atualizar(ofertaExistente);
            return Results.NoContent();
        }).WithTags("Oferta Viagem").WithSummary("Deleta uma oferta de viagem por id.").WithOpenApi().RequireAuthorization();
        app.MapGet("/ofertas-viagem", async ([FromServices] EntityDAL<OfertaViagem> entityDAL,
                                     [FromServices] OfertaViagemConverter converter,
                                     [FromQuery] int? pagina,
                                     [FromQuery] int? tamanhoPorPagina) =>
        {
            // 1. Valores padrão
            int p = pagina ?? 1;
            int t = tamanhoPorPagina ?? 25;

            // 2. Validação para o teste de Página Negativa passar
            if (p <= 0 || t <= 0)
            {
                return Results.BadRequest("Página e tamanho devem ser maiores que zero.");
            }

            // 3. Busca paginada usando o seu DAL
            var ofertas = await entityDAL.ListarPaginado(p, t);

            // 4. Converte para a lista de Response DTOs
            var listaResponse = converter.EntityListToResponseList(ofertas);

            return Results.Ok(listaResponse);
        })
        .WithTags("Oferta Viagem")
        .WithSummary("Lista ofertas de viagem com paginação.")
        .WithOpenApi()
        .RequireAuthorization();
    }
}