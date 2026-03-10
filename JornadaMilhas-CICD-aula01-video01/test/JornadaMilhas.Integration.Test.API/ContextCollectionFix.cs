using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JornadaMilhas.Integration.Test.API;

[CollectionDefinition("Jornada Milhas Collection")]
public class ContextCollectionFix : ICollectionFixture<JornadaMilhasWebApplicationFactory>
{
    // Esta classe não precisa de código.
    // Ela serve apenas para agrupar as classes de teste que usarão a mesma Factory.
}