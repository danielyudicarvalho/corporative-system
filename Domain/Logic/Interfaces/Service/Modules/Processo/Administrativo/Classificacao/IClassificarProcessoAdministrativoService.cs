using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.Classificacao
{
    public interface IClassificarProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo Classificar(int processoAdministrativoID, int? classificacaoProcessoAdmID,UsuarioLogado usuarioLogado);
    }
}
