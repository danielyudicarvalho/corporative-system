using Application.Architecture;
using Application.Interfaces.Modules.Eleicao;
using Domain.Logic.Entities.Eleicao;
using Domain.Logic.Entities.Poco.Eleicao;
using Domain.Logic.Interfaces.Service.Modules.Eleicao;

namespace Application.Logic.Eleicao
{
    public class ConsultaLocalVotacaoApplication : BaseApplication<CadernoVotacao>, IConsultaLocalVotacaoApplication
    {
        private readonly IConsultaLocalVotacaoService consultaLocalVotacaoService;

        public ConsultaLocalVotacaoApplication(IConsultaLocalVotacaoService consultaLocalVotacaoService)
        {
            this.consultaLocalVotacaoService = consultaLocalVotacaoService;
        }

        public CadernoVotacao ConsultaPulicaLocalVotacao(ConsultaLocalVotacao consultaLocalVotacao)
        {
            return  consultaLocalVotacaoService.ConsultaPulicaLocalVotacao(consultaLocalVotacao);
        }
    }
}
