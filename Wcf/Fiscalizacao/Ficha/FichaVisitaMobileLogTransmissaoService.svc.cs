namespace Wcf.Fiscalizacao.Ficha
{
    using Application.Interfaces.Modules.Fiscalizacao.Ficha;
    using AutoMapper;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Architecture;
    using DataContract.Fiscalizacao.Ficha;

    public class FichaVisitaMobileLogTransmissaoService : ServicoBase, IFichaVisitaMobileLogTransmissaoService
    {
        private const string tagServico = "FichaVisitaMobileLogTransmissaoService";
        private readonly IFichaVisitaMobileLogTransmissaoApplication _fichaVisitaMobileLogTransmissaoApp;

        public FichaVisitaMobileLogTransmissaoService(IFichaVisitaMobileLogTransmissaoApplication fichaVisitaMobileLogTransmissaoApp)
        {
            _fichaVisitaMobileLogTransmissaoApp = fichaVisitaMobileLogTransmissaoApp;
        }

        public bool CadastrarLog(FichaVisitaMobileLogTransmissaoMobile fichaVisitaMobileLogTransmissaoMobile)
        {
            if (ValidarSysKey(tagServico, fichaVisitaMobileLogTransmissaoMobile.SysKey))
            {
                _fichaVisitaMobileLogTransmissaoApp.Entidade = Mapper.Map<FichaVisitaMobileLogTransmissao>(fichaVisitaMobileLogTransmissaoMobile);
                var fichaVisitaMobileLogTransmissaoViewModel = _fichaVisitaMobileLogTransmissaoApp.GravarLog();

                return fichaVisitaMobileLogTransmissaoViewModel.EhValido;
            }

            return false;
        }
    }
}
