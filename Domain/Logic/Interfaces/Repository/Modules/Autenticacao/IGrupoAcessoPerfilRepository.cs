namespace Domain.Logic.Interfaces.Repository.Modules.Autenticacao
{
    using Architecture;
    using ConstantTypes.Autenticacao;
    using Entities.Autenticacao;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes.Administracao;
    public interface IGrupoAcessoPerfilRepository : IBaseRepositorio<GrupoAcessoPerfil>
    {
        GrupoAcessoPerfil ObterGrupoAcessoPerfilLeigo();
        GrupoAcessoPerfil ObterGrupoAcessoPerfilDoProfissionalDoSistema();
        GrupoAcessoPerfil ObterGrupoAcessoPerfiPorPerfilEGrupoAcesso(EPerfil perfilID, EGrupoAcesso grupoAcessoID);
        List<GrupoAcessoPerfil> ObterPerfisAtivosPorGrupoAcesso(EGrupoPerfil grupoPerfilValorID);
    }
}