namespace Application.Logic.Fiscalizacao.Comunicado
{
    using Architecture;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Interfaces.Modules.Fiscalizacao.Comunicado;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Comunicado;

    public class ConsultaPublicaComunicadoFiscalizacaoApplication : BaseConsultaApplication<ConsultaComunicadoFiscalizacao>, IConsultaPublicaComunicadoFiscalizacaoApplication
    {
        private readonly IComunicadoFiscalizacaoService service;

        public ConsultaPublicaComunicadoFiscalizacaoApplication(IComunicadoFiscalizacaoService service)
        {
            this.service = service;
        }

        public override void ConsultarPaginacao()
        {
            throw new System.NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new System.NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new System.NotImplementedException();
        }

        public void ObterComunicadoPorNumeroProtocoloECpfCnpj()
        {
            service.ObterComunicadoPorNumeroProtocoloECpfCnpj(Entidade);
        }
    }
}