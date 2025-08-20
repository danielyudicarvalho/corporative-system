using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
using Domain.Logic.Interfaces.Repository.Architecture;
using System.Linq;

namespace Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal
{
    public interface ITipoAfastamentoColaboradorRepository : IBaseRepositorio<TipoAfastamentoColaborador>
    {
        IQueryable<TipoAfastamentoColaborador> ObterAtivos();
    }
}
