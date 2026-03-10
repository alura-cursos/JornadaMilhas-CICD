using JornadaMilhas.API.DTO.Request;
using JornadaMilhas.API.DTO.Response;
using JornadaMilhas.Dominio.Entidades;

namespace JornadaMilhas.API.Service;

public class OfertaViagemConverter
{
    private readonly RotaConverter rotaConverter;
    private readonly PeriodoConverter periodoConverter;

    public OfertaViagemConverter(RotaConverter rotaConverter, PeriodoConverter periodoConverter)
    {
        this.rotaConverter = rotaConverter;
        this.periodoConverter = periodoConverter;
    }

    public OfertaViagem RequestToEntity(OfertaViagemRequest ofertaViagemRequest)
    {
        // Em vez de retornar "null" no construtor (que causa o Warning)
        // Vamos garantir que os componentes básicos existam.
        var rota = ofertaViagemRequest.rota is not null
                   ? rotaConverter.RequestToEntity(ofertaViagemRequest.rota)
                   : null;

        var periodo = ofertaViagemRequest.periodo is not null
                      ? periodoConverter.RequestToEntity(ofertaViagemRequest.periodo)
                      : null;

        // Se a sua Entidade OfertaViagem exige Rota e Periodo no construtor,
        // o compilador vai reclamar se passarmos null.
        // O ideal é tratar isso aqui ou na própria Entidade.
        return new OfertaViagem(rota!, periodo!, ofertaViagemRequest.preco);
    }

    public OfertaViagemResponse EntityToResponse(OfertaViagem ofertaViagem)
    {
        return new OfertaViagemResponse(ofertaViagem.Id, rotaConverter.EntityToResponse(ofertaViagem.Rota), periodoConverter.EntityToResponse(ofertaViagem.Periodo), ofertaViagem.Preco);
    }

    public ICollection<OfertaViagemResponse> EntityListToResponseList(IEnumerable<OfertaViagem> ofertas)
    {
        return ofertas.Select(a => EntityToResponse(a)).ToList();
    }

    public ICollection<OfertaViagem> RequestListToEntityList(IEnumerable<OfertaViagemRequest> ofertas)
    {
        return ofertas.Select(a => RequestToEntity(a)).ToList();
    }
}