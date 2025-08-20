namespace Domain.Logic.Interfaces.Repository.Modules.Art.Tos
{
    using Architecture;
    using Entities;
    using Entities.Art.Tos;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Art;
    public interface ITipoObraServicoArtRepository : IBaseRepositorio<TipoObraServicoArt>
    {
        IQueryable<TipoObraServicoArt> ObtemTipoObraServicoArtPorDescricao(string descricao);
        IQueryable<TipoObraServicoArt> ObterAtivasPorAtividadeTipoArt(int atividadeArtID, ETipoArt tipoArt);
        TipoObraServicoArt ObterPorTipo(int tipoObraServicoArtID);
        IQueryable<TipoObraServicoArt> ObterTodosTiposObraServicoPorGrupo(int grupoArtID);
        IQueryable<TipoObraServicoArt> ObterTodosComplementosPorTipo(int tipoObraServicoArtID);
        IQueryable<TipoObraServicoArt> ObterTodosComplementares();
        IQueryable<TipoObraServicoArt> ObterTodosNaoComplementares();
        bool TipoObraServicoPossuiComplemento(int tipoObraServicoArtID);
        IEnumerable<TipoObraServicoArt> ObterObraServicoOuComplementoTOSVigenteDeParaSelect2(Select2Query select2Query);
        IEnumerable<TipoObraServicoArt> ObterNovaObraServicoOuComplementoTOSDeParaSelect2(Select2Query select2Query);
        IQueryable<TipoObraServicoArt> ObterTodosTiposObraServicoPorGrupoQueAindaNaoPossuamDePara(int grupoArtID, bool utilizadoEmART);
        IQueryable<TipoObraServicoArt> ObterTodosTiposObraServicoPorGrupoComCogidoDoConfea(int grupoArtID);
        List<TipoObraServicoArt> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros);
    }
}