namespace Application.Logic.Fiscalizacao.Comunicado
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Comunicado;
    using Interfaces.Modules.Fiscalizacao.Comunicado;

    public class DefesaComunicadoFiscalizacaoApplication : BaseApplication<DefesaComunicadoFiscalizacao>, IDefesaComunicadoFiscalizacaoApplication
    {
        private readonly IDefesaComunicadoFiscalizacaoService _service;

        public DefesaComunicadoFiscalizacaoApplication(IDefesaComunicadoFiscalizacaoService defesaComunicadoFiscalizacaoService)
        {
            _service = defesaComunicadoFiscalizacaoService;
        }

        public void ObterPorID(int defesaRecursoComunicadoFiscalizacaoID)
        {
            Entidade = _service.ObterPorID(defesaRecursoComunicadoFiscalizacaoID);
        }

        public bool PodeAnalisarDefesa(DefesaComunicadoFiscalizacao defesaComunicadoFiscalizacao)
        {
            return _service.PodeAnalisarDefesa(defesaComunicadoFiscalizacao);
        }

        public void AnalisarDefesa(AnalisarDefesaComunicadoFiscalizacao analisarDefesa, string enderecoDaAplicacao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            _service.AnalisarDefesa(analisarDefesa, enderecoDaAplicacao, nomeDoBancoArquivoAtivo, usuarioLogado);
        }
    }
}