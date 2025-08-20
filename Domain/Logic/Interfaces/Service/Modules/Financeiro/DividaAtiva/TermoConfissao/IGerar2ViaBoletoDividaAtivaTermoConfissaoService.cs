namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.TermoConfissao;
    using System;

    public interface IGerar2ViaBoletoDividaAtivaTermoConfissaoService :IBaseService<DividaAtivaTermoConfissao>
    {
        DividaAtivaTermoConfissao Gerar(int dividaAtivaTermoConfissaoID, int numeroParcela, DateTime dataVencimento, UsuarioLogado usuarioLogado);
        DividaAtivaTermoConfissao GerarUnificado(int dividaAtivaTermoConfissaoID, int mariorNumeroParcela, DateTime dataVencimento, UsuarioLogado usuarioLogado);
    }
}