namespace Application.Interfaces.Modules.Autenticacao
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface IGrupoAcessoPerfilApplication : IBaseApplication<GrupoAcessoPerfil>
    {
        List<SelectListItem> ObterPerfisAtivosPorGrupoAcesso(EGrupoPerfil grupoPerfilValorID);
    }
}