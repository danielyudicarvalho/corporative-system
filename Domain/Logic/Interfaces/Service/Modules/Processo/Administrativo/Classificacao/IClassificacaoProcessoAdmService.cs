using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo.Classificacao;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.Classificacao
{
    public interface IClassificacaoProcessoAdmService : IBaseService<ClassificacaoProcessoAdm>
    {
        ClassificacaoProcessoAdm Nova(ClassificacaoProcessoAdm classificacaoProcessoAdm, UsuarioLogado usuarioLogado);

    }
}
