using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Financeiro;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Anuidade
{
    public interface IAtualizarAnuidadeService : IBaseService<Titulo>
    {
        Titulo AtualizarAnuidade(int tituloID, UsuarioLogado usuarioLogado);
    }
}