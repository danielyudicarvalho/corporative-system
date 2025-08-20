namespace Domain.Logic.Services.Fiscalizacao.Comunicado
{
    using Architecture;
    using Entities.Fiscalizacao.Comunicado;
    using Interfaces.Service.Modules.Fiscalizacao.Comunicado;
    using Interfaces.Repository.Modules.Fiscalizacao.Comunicado;
    using Commons.Util;

    public class ComunicadoFiscalizacaoService : BaseService<ComunicadoFiscalizacao>, IComunicadoFiscalizacaoService
    {
        private readonly IComunicadoFiscalizacaoRepository repository;

        public ComunicadoFiscalizacaoService(IComunicadoFiscalizacaoRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public void ObterComunicadoPorNumeroProtocoloECpfCnpj(ConsultaComunicadoFiscalizacao consultaComunicadoFiscalizacao)
        {
            consultaComunicadoFiscalizacao.ValidarCaptcha();
            consultaComunicadoFiscalizacao.ValidarConsultaPublica();

            if (!consultaComunicadoFiscalizacao.EhValido) return;

            consultaComunicadoFiscalizacao.ComunicadoFiscalizacao = repository.ObterComunicadoPorNumeroProtocoloECpfCnpj(consultaComunicadoFiscalizacao.NumeroProtocolo, consultaComunicadoFiscalizacao.CpfCnpjResponsavel);

            if (consultaComunicadoFiscalizacao.ComunicadoFiscalizacao == null)
            {
                consultaComunicadoFiscalizacao.EhValido = false;
                consultaComunicadoFiscalizacao.AdicionarMensagem($"Não foi encontrado o comunicado com o protocolo {consultaComunicadoFiscalizacao.NumeroProtocolo} e cpf/cnpj {consultaComunicadoFiscalizacao.CpfCnpjResponsavel.FormatarIeCpfCnpj()}!", ETipoMensagem.INFORMATIVO);
            }
        }
    }
}