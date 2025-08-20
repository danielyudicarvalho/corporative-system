namespace Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.RecuperacaoCredito;

    public interface ICancelarRecuperacaoCreditoService : IBaseService<RecuperacaoCredito>
    {
        RecuperacaoCredito Cancelar(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
    }
}