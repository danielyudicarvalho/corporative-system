using System.Collections.Generic;
using Domain.Logic.Entities.GestaoPessoal.VetorRH;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal.VetorRH
{
    public interface ICodigoCalculoRepository : IBaseRepositorio<CodigoCalculo>
    {
        IEnumerable<CodigoCalculo> ObterCodigoCalculo(string cpf);
    }
}
