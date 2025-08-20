namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using ConstantTypes;
    using System.Linq;
    using Domain.Logic.Entities.Cadastro;
    using Architecture;
    public interface IValorRepository : IBaseRepositorio<Valor>
    {
        IQueryable<Valor> ObterPorTipo(ETipo tipoID);
        IQueryable<Valor> ObterPorTipo(int tipoID);
    }

}
