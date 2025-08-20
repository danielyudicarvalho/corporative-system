using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;

namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;

    public interface IAssociarProcessoTipoPublicacaoService : IBaseProcessoAdministrativoService
    {
        ProcessoAdministrativo AssociarTipoPublicacao(ProcessoAdmTipoPublicacao processoAdmTipoPublicacao, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo AtivarTipoPublicacao(ProcessoAdmTipoPublicacao processoAdmTipoPublicacao, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo ExcluirTipoPublicacao(ProcessoAdmTipoPublicacao processoAdmTipoPublicacao, UsuarioLogado usuarioLogado);
    }
}