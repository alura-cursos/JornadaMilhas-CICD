using JornadaMilhas.API.DTO.Request;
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

                    // MUDANÇA AQUI:
                    // 1. Retorna Status 201 (Created)
                    // 2. Cria o Header 'Location' apontando para o GET por ID
                    // 3. Devolve o objeto criado no corpo (resolve o erro de JSON vazio!)
                    return Results.Created($"/ofertas-viagem/{oferta.Id}", converter.EntityToResponse(oferta));
                }
                return Results.BadRequest("Oferta inválida");
            }
            catch (Exception ex)
            {
                return Results.Problem($"Erro:{oferta.Erros} => {ex.Message}");
            }
        }).WithName("GetOfertaById").RequireAuthorization(); // Opcional: dar nome ajuda no CreatedAtRoute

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

        app.MapPut("/ofertas-viagem/{id}", async (int id,
    [FromServices] OfertaViagemConverter converter,
    [FromServices] EntityDAL<OfertaViagem> entityDAL,
    [FromBody] OfertaViagemEditRequest ofertaReq) =>
        {
            var ofertaAtualizada = entityDAL.RecuperarPor(a => a.Id == id); // Use o ID da URL! [cite: 2026-03-03]

            if (ofertaAtualizada is null)
            {
                return Results.NotFound($"Oferta com ID={id} não encontrada.");
            }

            // EM VEZ DE: var ofertaConvertida = converter.RequestToEntity(ofertaReq);
            // FAÇA ISSO: Atualize os campos da entidade que já está "viva" no contexto
            ofertaAtualizada.Preco = ofertaReq.preco;
            // Se precisar atualizar a rota, peça ao converter apenas a Rota, não a oferta toda
            // ofertaAtualizada.Rota = converter.RequestToRota(ofertaReq.rota);

            await entityDAL.Atualizar(ofertaAtualizada);
            return Results.NoContent();
        }).WithTags("Oferta Viagem").WithSummary("Atualiza uma oferta de viagem.").WithOpenApi().RequireAuthorization();

        app.MapGet("/ofertas-viagem/", async (
    [FromServices] OfertaViagemConverter converter,
    [FromServices] EntityDAL<OfertaViagem> entityDAL,
    [FromQuery] int pagina = 1,
    [FromQuery] int tamanhoPorPagina = 25) =>
        {
            // Validação de Página Negativa (Resolve o 500)
            if (pagina <= 0)
            {
                return Results.BadRequest("A página deve ser maior que zero.");
            }

            // Validação de Tamanho Excessivo (Resolve o OK indesejado)
            // Aqui você define o limite máximo para proteger seu banco [cite: 2026-01-16]
            if (tamanhoPorPagina <= 0 || tamanhoPorPagina > 100)
            {
                return Results.BadRequest("O tamanho da página deve estar entre 1 e 100.");
            }

            var oferta = await entityDAL.ListarPaginado(pagina, tamanhoPorPagina);
            return Results.Ok(converter.EntityListToResponseList(oferta));
        }).WithTags("Oferta Viagem").WithSummary("Obtem oferta de viagem paginado.").WithOpenApi().RequireAuthorization();
    }
}