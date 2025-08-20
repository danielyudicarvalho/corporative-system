namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro
{
    using Architecture;
    using Entities.Fiscalizacao;
    using System.Linq;

    public interface IPenalidadeRepository : IBaseRepositorio<Penalidade>
    {
        IQueryable<Penalidade> ObterAtivas();
    }
}