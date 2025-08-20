namespace Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.RecuperacaoCredito;

    public interface IParcelamentoRecuperacaoCreditoService : IBaseService<RecuperacaoCredito>
    {
        RecuperacaoCredito ObterParaInformarDadosParcelamento(int recuperacaoCreditoID);
        RecuperacaoCredito CarregarParcelamento(RecuperacaoCredito recuperacaoCreditoTela, UsuarioLogado usuarioLogado);
        RecuperacaoCredito SalvarDadosPasso3(RecuperacaoCredito recuperacaoCreditoTela, UsuarioLogado usuarioLogado);
        RecuperacaoCredito GerarBoletoPorParcela(int recuperacaoCreditoID, int numeroParcela, UsuarioLogado usuarioLogado);
    }
}