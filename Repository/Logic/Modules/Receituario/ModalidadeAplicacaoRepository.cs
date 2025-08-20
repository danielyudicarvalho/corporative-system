using Domain.Logic.Entities.Receituario;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IReceiturario;

namespace Repository.Logic.Modules.Receituario
{
    public class ModalidadeAplicacaoRepository :RepositorioGenerico<ModalidadeAplicacao,ReceituarioContext>, IModalidadeAplicacaoRepository
    {
    }
}
