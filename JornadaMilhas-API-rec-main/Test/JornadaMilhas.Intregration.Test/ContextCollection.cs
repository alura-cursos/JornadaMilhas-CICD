using Bogus;
using JornadaMilhas.API.DTO.Request;
using JornadaMilhas.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JornadaMilhas.Intregration.Test;

// 1. O MARCADOR (A definição da coleção)
[CollectionDefinition("API Collection")]
public class APICollection : ICollectionFixture<JornadaMilhasWebApplicationFactory>, ICollectionFixture<ContextCollection>
{
    // Esta classe fica vazia! Ela serve apenas para dizer ao xUnit:
    // "Quem usar 'API Collection' vai receber a Factory e a ContextCollection".
}

// 2. A SUA CLASSE DE DADOS (A fixture real)
public class ContextCollection
{
    public Faker<OfertaViagemRequest> OfertaFaker { get; }

    public ContextCollection()
    {
        OfertaFaker = new Faker<OfertaViagemRequest>()
            .CustomInstantiator(f => new OfertaViagemRequest(
                new RotaRequest("São Paulo", "Paris"),
                new PeriodoRequest(DateTime.Now.AddDays(1), DateTime.Now.AddDays(10)),
                f.Random.Double(100, 5000), // Usa o gerador 'f' aqui dentro!
                50.0
            ));

        // Se quiser mudar algo depois da criação, o RuleFor continua funcionando:
        // .RuleFor(o => o.desconto, f => 10.0);
    }
}