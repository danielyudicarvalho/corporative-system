using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Cadastro.Judicial;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.Judicial
{
    public interface IOrgaoJulgadorService : IBaseService<OrgaoJulgador>
    {
        OrgaoJulgador Inserir(OrgaoJulgador orgaoJulgador, UsuarioLogado usuarioLogado);
        OrgaoJulgador Cancelar(int orgaoJulgadorID, UsuarioLogado usuarioLogado);
    }
}
