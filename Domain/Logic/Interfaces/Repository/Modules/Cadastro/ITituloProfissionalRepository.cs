namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using System.Linq;
    using Domain.Logic.Entities.Cadastro;
    using Architecture;
    public interface ITituloProfissionalRepository : IBaseRepositorio<TituloProfissional>
    {
        IQueryable<TituloProfissional> ObterAtvios();
    }
}
