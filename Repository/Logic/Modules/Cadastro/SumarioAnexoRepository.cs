using Domain.Logic.Entities.Cadastro.Arquivo;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro;

namespace Repository.Logic.Modules.Cadastro
{
    public class SumarioAnexoRepository : RepositorioGenerico<SumarioAnexo,CadastroContext> , ISumarioAnexoRepository
    {
    }
}
