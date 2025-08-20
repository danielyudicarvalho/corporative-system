namespace Domain.Logic.Interfaces.Repository.Modules.Art
{
    using Architecture;
    using Entities.Art;
    using System.Collections.Generic;

    public interface IFinalidadeArtRepository : IBaseRepositorio<FinalidadeArt>
    {
        List<FinalidadeArt> ObterFinalidadesAtivas();
    }
}