using System.Collections.Generic;
using Domain.Architecture;

namespace Domain.Logic.Entities.Relatorios.Art
{
    public class ArtRelatorio : Relatorio
    {
        public List<int> Contratantes { get; set; }
    }
}
