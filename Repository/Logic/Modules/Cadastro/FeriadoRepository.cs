using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro;
using Domain.Logic.Entities.Cadastro;

namespace Repository.Logic.Modules.Cadastro
{
    public class FeriadoRepository :RepositorioGenerico<Feriado,CadastroContext>, IFeriadoRepository
    {
    }
}
