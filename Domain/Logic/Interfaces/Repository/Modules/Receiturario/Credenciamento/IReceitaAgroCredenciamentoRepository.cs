namespace Domain.Logic.Interfaces.Repository.Modules.Receiturario.Credenciamento
{
    using Architecture;
    using Entities.Receituario.Credenciamento;
    using System.Linq;

    public interface IReceitaAgroCredenciamentoRepository : IBaseRepositorio<ReceitaAgroCredenciamento>
    {
        bool ExisteCredenciamentoAtivoParaPessoa(int pessoaID);
        IQueryable<ReceitaAgroCredenciamento> ObterCredenciamentosAtivosParaOProfissional(int profissionalID);
        ReceitaAgroCredenciamento ObterUltimoAtivoPorPessoaID(int pessoaID);
        IQueryable<ReceitaAgroCredenciamento> ObterTodosCredenciamentosQueEmitiramReceitas(int? profissionalID);
    }
}