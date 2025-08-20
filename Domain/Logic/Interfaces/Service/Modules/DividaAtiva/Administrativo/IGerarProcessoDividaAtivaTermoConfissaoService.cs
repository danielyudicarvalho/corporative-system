namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using System.Collections.Generic;
    using Architecture;
    using Entities.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    public interface IGerarProcessoDividaAtivaTermoConfissaoService : IBaseService<DividaAtiva>
    {
        DividaAtiva Gerar(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado);
        DividaAtivaParcelaRescindida ObterValorCorrigidoDaParcela(decimal valor, DateTime dataVencimento);
        IList<DividaAtivaTermoConfissao> ObterTodosTermosDeConfissaoComSituacaoRescindidoNaFaseAdministrativa();
        DividaAtivaTermoConfissao ObterPorIDParaGerarProcessoDaDivida(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado);

    }
}
