namespace Application.Logic.Fiscalizacao.Ficha
{
    using Architecture;
    using Interfaces.Modules.Fiscalizacao.Ficha;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Ficha;
    using ViewModel.Fiscalizacao.FichaVisita;
    using global::AutoMapper;

    public class FichaVisitaMobileLogTransmissaoApplication : BaseApplication<FichaVisitaMobileLogTransmissao>, IFichaVisitaMobileLogTransmissaoApplication
    {
        private readonly IFichaVisitaMobileLogTransmissaoService _service;

        public FichaVisitaMobileLogTransmissaoApplication(IFichaVisitaMobileLogTransmissaoService service)
        {
            _service = service;
        }

        public FichaVisitaMobileLogTransmissaoViewModel GravarLog()
        {
            return Mapper.Map<FichaVisitaMobileLogTransmissaoViewModel>(_service.GravarLog(Entidade));
        }
    }
}