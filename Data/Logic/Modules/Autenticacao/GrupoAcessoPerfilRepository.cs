namespace Data.Logic.Modules.Autenticacao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using System.Collections.Generic;
    using System.Linq;

    public class GrupoAcessoPerfilRepository : BaseRepositorio<GrupoAcessoPerfil, ECreaContext>, IGrupoAcessoPerfilRepository
    {
        public GrupoAcessoPerfil ObterGrupoAcessoPerfilLeigo()
        {
            return Obter(x => x.SituacaoValorID == ESituacao.ATIVO && x.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO && x.PerfilID == (int)EPerfil.LEIGO);
        }

        public GrupoAcessoPerfil ObterGrupoAcessoPerfilDoProfissionalDoSistema()
        {
            return Obter(x => x.SituacaoValorID == ESituacao.ATIVO && x.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO && x.PerfilID == (int)EPerfil.PROFISSIONAL_DO_SISTEMA);
        }

        public GrupoAcessoPerfil ObterGrupoAcessoPerfiPorPerfilEGrupoAcesso(EPerfil perfilID, EGrupoAcesso grupoAcessoID)
        {
            return Obter(x => x.SituacaoValorID == ESituacao.ATIVO && x.GrupoAcessoID == (int)grupoAcessoID && x.PerfilID == (int)perfilID);
        }

        public List<GrupoAcessoPerfil> ObterPerfisAtivosPorGrupoAcesso(EGrupoPerfil grupoPerfilValorID)
        {
            return ObterSomente(x => x.Perfil.GrupoPerfilID == grupoPerfilValorID && x.SituacaoValorID == ESituacao.ATIVO).ToList();
        }
    }
}