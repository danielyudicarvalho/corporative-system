namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.TermoConfissao;
    
    public interface IGerarBoletoDividaAtivaTermoConfissaoService :IBaseService<DividaAtivaTermoConfissao>
    {
        DividaAtivaTermoConfissao Gerar(int dividaAtivaTermoConfissaoID, int numeroParcela, UsuarioLogado usuarioLogado);
        DividaAtivaTermoConfissao GerarIndependenteDaParcelaAnterior(int dividaAtivaTermoConfissaoID, int numeroParcela, UsuarioLogado usuarioLogado);        
    }
}