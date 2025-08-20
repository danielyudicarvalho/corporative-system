namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.TermoConfissao;

    public interface IRescindirDividaAtivaTermoConfissaoService : IBaseService<DividaAtivaTermoConfissao>
    {
        DividaAtivaTermoConfissao Rescindir(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado);
    }
}