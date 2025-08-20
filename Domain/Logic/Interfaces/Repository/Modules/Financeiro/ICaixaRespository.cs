namespace Domain.Logic.Interfaces.Repository.Modules.Financeiro
{
    using Entities.Financeiro;
    using Architecture;

    public interface ICaixaRepository : IBaseRepositorio<Caixa>
    {
        Caixa ObterCaixaAtivoBoleto();
    }
}