namespace Domain.Logic.Interfaces.Repository.Modules.DividaAtiva
{
    using Architecture;
    using ConstantTypes.DividaAtiva;
    using Entities.DividaAtiva;
    using System.Collections.Generic;
    using System.Linq;
    public interface IDividaAtivaRepository : IBaseRepositorio<DividaAtiva>
    {
        bool ExisteDividaParaOProcessoAdm(string protocolo);
        DividaAtiva ObterPorIDComSituacaoPreCadastro(int dividaAtivaID);
        DividaAtiva ObterPorCpfCnpjInteressadoENumeroProcesso(string cpfCnpjInteressado, string numeroProtocolo);
        DividaAtiva ObterPorNumeroProtocolo(string numeroProtocolo);
        bool JaCadastrouOSegundoPasso(int dividaAtivaID);
        bool NumeroCDAJaFoiUtilizado(int dividaAtivaID, string numeroCDA);
        bool NumeroProcessoJudicialJaFoiCadastrado(string numeroProcessoJudicial, int dividaAtivaCobrancaExecucaoFiscalID);
        IQueryable<DividaAtiva> ObterComSituacaoCDAGeradaPorCpfCnpj(string cpfCnpj);
        IQueryable<DividaAtiva> ObterPorIds(List<int> ids);
        IQueryable<DividaAtiva> ObterProcessosPorDividaAtivaCobrancaExecucaoFiscalID(int dividaAtivaCobrancaExecucaoFiscalID);
        IEnumerable<DividaAtiva> ObterProcessosPorCpfCnpjOuNomeOuNumeroProcessoOuTipoProcessoParaGerarTermoConfissao(string numeroProtocolo, string cpfCnpjInteressado, string nomeInteressado, ETipoProcessoDividaAtivaFisica? tipoProcessoValorID);
        IQueryable<DividaAtiva> ObterDividasAguardandoAssinaturaCDAOuAguardandoPrazoCADIN();
        IQueryable<DividaAtiva> ObterDividasComCartaDeCobrancaGeradaParaAtualizarDataVencimentoDaCarta();
        IQueryable<DividaAtiva> ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida();
        IQueryable<DividaAtiva> ObterDividasEmPagamentoComBaixaAutomatica();
        IQueryable<DividaAtiva> ObterDividasPagasEmCartorioParaAtualizarAnuidade();
        IQueryable<DividaAtiva> ObterDividasQueEstaoAguardandoAssinaturaTermoJaAssinadas();
        IQueryable<DividaAtiva> ObterDividasEmPagamentoComBoletoVencido();
        IQueryable<DividaAtiva> ObterDividasInadimplenteComBaixaAutomatica();
        IQueryable<DividaAtiva> ObterDividasDeAnuidadeQueEstaoComSituacaoDoPagamentoPagoEAnuidaeEmAberto();
        IQueryable<DividaAtiva> ObterDividasAdmEmAbertoQueNaoEstaoParceladasPorPessoaID(int pessoaID);

    }
}