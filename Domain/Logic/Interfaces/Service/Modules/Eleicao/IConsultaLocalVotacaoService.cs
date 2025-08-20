using Domain.Logic.Entities.Eleicao;
using Domain.Logic.Entities.Poco.Eleicao;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Eleicao
{
    public interface IConsultaLocalVotacaoService : IBaseService<CadernoVotacao>
    {
        CadernoVotacao ConsultaPulicaLocalVotacao(ConsultaLocalVotacao consultaLocalVotacao);
    }
}
