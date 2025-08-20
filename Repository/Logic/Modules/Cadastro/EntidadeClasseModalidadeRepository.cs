using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro;

namespace Repository.Logic.Modules.Cadastro
{
    public class EntidadeClasseModalidadeRepository : RepositorioGenerico<EntidadeClasseModalidade,CadastroContext>, IEntidadeClasseModalidadeRepository
    {
    }
}
