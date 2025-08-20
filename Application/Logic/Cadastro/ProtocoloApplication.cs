namespace Application.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using Interfaces.Modules.Cadastro;

    public class ProtocoloApplication : BaseApplication<Protocolo>, IProtocoloApplication
    {
        private readonly IProtocoloService protocoloService;

        public ProtocoloApplication(IProtocoloService protocoloService)
        {
            this.protocoloService = protocoloService;
        }

        public void ObterPorNumeroParaApresentarDefesaRecurso(string numeroProtocolo, string cpfCnpj)
        {
            Entidade = protocoloService.ObterPorNumeroParaApresentarDefesaRecurso(numeroProtocolo, cpfCnpj);
        }

        public void ObterPorNumeroParaApresentarDefesaRecurso(string numeroProtocolo, string cpfCnpj, string captchaSessao, string valorCaptcha)
        {
            Entidade = protocoloService.ObterPorNumeroParaApresentarDefesaRecurso(numeroProtocolo, cpfCnpj, captchaSessao, valorCaptcha);
        }
    }
}