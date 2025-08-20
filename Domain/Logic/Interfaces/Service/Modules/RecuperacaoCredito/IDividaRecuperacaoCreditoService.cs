namespace Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Poco.RecuperacaoCredito;
    using Entities.RecuperacaoCredito;

    public interface IDividaRecuperacaoCreditoService : IBaseService<RecuperacaoCredito>
    {
        RecuperacaoCredito ObterParaInformarDadosDivida(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        RecuperacaoCredito AdicionarDividaAtiva(RecuperacaoCreditoDividaAtiva recuperacaoCreditoDividaAtiva, UsuarioLogado usuarioLogado);
        RecuperacaoCredito ExcluirDividaAtiva(int recuperacaoCreditoID, int recuperacaoCreditoDividaAtivaID, UsuarioLogado usuarioLogado);
        RecuperacaoCredito SalvarDadosPasso2(RecuperacaoCredito recuperacaoCreditoTela, UsuarioLogado usuarioLogado);
        RecuperacaoCredito SalvarDadosPasso2TermoConfissao(RecuperacaoCredito recuperacaoCreditoTela, UsuarioLogado usuarioLogado);
        RecuperacaoCreditoParcelaTermo ObterValoresParcelaTermoConfissao(CalcularValoresParcelaTermoRecuperacaoCredito calcularValoresParcelaTermoRecuperacaoCredito);
    }
}