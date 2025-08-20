namespace Domain.Logic.Interfaces.Repository.Modules.Art.Tos
{
    using Architecture;
    using Entities.Art.Tos;
    using System.Collections.Generic;
    using System.Linq;

    public interface IGrupoArtRepository : IBaseRepositorio<GrupoArt>
    {
        IQueryable<GrupoArt> ObtemGrupoArtPorDescricao(string descricao);
        IQueryable<GrupoArt> ObterTodosGrupos();
        IQueryable<GrupoArt> ObterSubGrupos(int grupoArtID);
        IEnumerable<GrupoArt> ObterNovoGrupoTOSDePara();
        IEnumerable<GrupoArt> ObterNovoSubGrupoTOSDePara(int grupoArtID);
        IQueryable<GrupoArt> ObterTodosGruposQueNaoPossuamCodigoDoConfea();
        IQueryable<GrupoArt> ObterTodosGruposComCogidoDoConfea();
    }
}