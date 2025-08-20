namespace Domain.Logic.Services.RecuperacaoCredito
{
    using Architecture;
    using Entities.RecuperacaoCredito;
    using Interfaces.Repository.Modules.RecuperacaoCredito;

    public abstract class BaseRecuperacaoCreditoService : BaseService<RecuperacaoCredito>
    {
        protected new readonly IRecuperacaoCreditoRepository _repository;

        protected BaseRecuperacaoCreditoService(IRecuperacaoCreditoRepository repository) : base(repository)
        {
            _repository = repository;
        }

        protected RecuperacaoCredito ObterPorID(int recuperacaoCreditoID)
        {
            var recuperacaoCredito = _repository.ObterPorID(recuperacaoCreditoID);
            if (recuperacaoCredito != null) return recuperacaoCredito;

            recuperacaoCredito = new RecuperacaoCredito();
            recuperacaoCredito.AdicionarQuebraDeRegra("Não foi possível localizar a recuperação de crédito!");
            return recuperacaoCredito;
        }
    }
}