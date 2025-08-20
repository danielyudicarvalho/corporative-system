namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.Poco.DividaAtiva.TermoConfissao;

    public interface ISolicitarAssinaturaDividaAtivaTermoConfissaoService : IBaseService<DividaAtivaTermoConfissao>
    {
        DividaAtivaTermoConfissao ObterParaSolicitarAssinatura(int dividaAtivaTermoConfissaoID);

        DividaAtivaTermoConfissao InformarAssinadores(SolicitarAssinaturaDividaAtivaTermoConfissaoPoco solicitarAssinaturaTermoConfissaoPoco,  UsuarioLogado usuarioLogado);

        DividaAtivaTermoConfissao AnexarTermo(SolicitarAssinaturaDividaAtivaTermoConfissaoPoco solicitarAssinaturaTermoConfissaoPoco, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
    }
}