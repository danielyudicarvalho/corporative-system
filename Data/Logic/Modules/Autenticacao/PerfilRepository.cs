namespace Data.Logic.Modules.Autenticacao
{
    using Domain.Logic.ConstantTypes;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using System.Linq;

    public class PerfilRepository : BaseRepositorio<Perfil, ECreaContext>, IPerfilRepository
    {
        public IQueryable<Perfil> ObterPerfisComPermissaoVisualizarNoticiaPorGrupoAcesso(int grupoAcessoID)
        {
            return ObterSomente(x => x.Metodos.Any(m => m.Metodo.Controle.Equals("Noticia") && m.Metodo.OperacaoID == EOperacao.VISUALIZAR) && x.GrupoAcessoPerfils.Any(g => g.GrupoAcessoID == grupoAcessoID)).Distinct();
        }

        public IQueryable<Perfil> ObterAtivos()
        {
            return ObterSomente(x => x.SituacaoID == ESituacaoPerfil.ATIVO);
        }
    }
}