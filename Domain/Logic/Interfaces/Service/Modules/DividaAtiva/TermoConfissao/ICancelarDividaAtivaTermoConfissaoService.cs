namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.TermoConfissao;

    public interface ICancelarDividaAtivaTermoConfissaoService : IBaseService<DividaAtivaTermoConfissao>
    {
        DividaAtivaTermoConfissao Cancelar(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado);
    }
}