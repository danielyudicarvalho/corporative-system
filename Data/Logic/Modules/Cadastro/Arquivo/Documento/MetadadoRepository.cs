using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.Entities.Cadastro.Arquivo;
using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;

namespace Data.Logic.Modules.Cadastro.Arquivo.Documento
{
    public class MetadadoRepository : BaseRepositorio<Metadado,ECreaContext>, IMetadadoRepository
    {
    }
}
