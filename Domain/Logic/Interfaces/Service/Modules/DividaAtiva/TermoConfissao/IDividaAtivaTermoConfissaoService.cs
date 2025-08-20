namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao
{
    using System;
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.Poco.DividaAtiva;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Poco.DividaAtiva.TermoConfissao;
    public interface IDividaAtivaTermoConfissaoService : IBaseService<DividaAtivaTermoConfissao>
    {
        DividaAtivaTermoConfissao ObterParaVisualizar(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado);
        DividaAtivaTermoConfissao ValidarProcessosParaGerarTermoConfissao(List<int> idsProcessos);
        DividaAtivaTermoConfissao ValidarProcessosParaGerarTermoConfissaoRecuperacaoCredito(List<int> idsProcessos);
        DividaAtivaTermoConfissao Gerar(GerarDividaAtivaTermoConfissaoPoco gerarDividaAtivaTermoConfissao, UsuarioLogado usuarioLogado);
        DividaAtivaTermoConfissao GerarRecuperacaoCredito(GerarDividaAtivaTermoConfissaoPoco gerarDividaAtivaTermoConfissao, UsuarioLogado usuarioLogado);
        DividaAtivaTermoConfissao CalcularParcelamentoConfissaoDivida(List<int> dividasIDs, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela, UsuarioLogado usuarioLogado);
        DividaAtivaTermoConfissao CalcularParcelamentoConfissaoDividaRecuperacaoCredito(List<int> dividasIDs, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela, UsuarioLogado usuarioLogado);
        List<ResumoValorRecuperacaoCreidito> ObterResumoValorRecuperacaoCredito(List<int> dividasIDs, UsuarioLogado usuarioLogado);
        int ObterQuantidadeMaximaDeParcelas(List<int> dividasIDs);
    }
}