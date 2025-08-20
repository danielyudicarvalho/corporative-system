using Domain.Logic.Entities.GestaoPessoal;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Holerite
{
    using Entities.Poco.GestaoPessoal;
    public interface IHoleriteService : IBaseService<FolhaPagamento>
    {
        Holerite ValidarImpressaoHolerite(Holerite holerite);
    }
}
