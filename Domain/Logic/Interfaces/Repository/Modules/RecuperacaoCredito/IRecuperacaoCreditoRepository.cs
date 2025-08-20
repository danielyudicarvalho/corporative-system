namespace Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito
{
    using Architecture;
    using Entities.RecuperacaoCredito;
    using System.Linq;
    public interface IRecuperacaoCreditoRepository : IBaseRepositorio<RecuperacaoCredito>
    {
        bool ExisteRecuperacaoCreditoComDividaAtivaValidaPorNumeroProcesso(int recuperacaoCreditoID, string numeroProcesso);
        bool ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(int recuperacaoCreditoID, string numeroProcesso);
        IQueryable<RecuperacaoCredito> ObterRecuperacoesAguardandoAssinaturaTermoConfissao();
        IQueryable<RecuperacaoCredito> ObterRecuperacoesParaRealizarBaixaAutomatica();
        IQueryable<RecuperacaoCredito> ObterTodasComSituacaoEncaminharParaDividaAtiva();
        IQueryable<RecuperacaoCredito> ObterRecuperacoesParaRealizarBaixaPorRetornoOnline();
        IQueryable<RecuperacaoCredito> ObterRecuperacoesDeAnuidadeProfissionalEmpresaQuitesParaInserirNaTabelaAnuidade();
        IQueryable<RecuperacaoCredito> ObterRecuperacoesEmPagamentoQueEstaoEmAtraso();
    }
}