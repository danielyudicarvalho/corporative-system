using Domain.Logic.Entities.Anuidade;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional
{
    public interface IValidaAnuidadeProfissionalService: IBaseService<AnuidadeProfissional>
    {
        AnuidadeProfissional Validar(int profissionalID);
    }
}
