using System.Linq;
using Domain.Logic.Entities.Art.Cub;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Art.Cub
{
    public interface ICubAtividadeTipoObraServicoArtRepository : IBaseRepositorio<CubAtividadeTipoObraServicoArt>
    {
        CubAtividadeTipoObraServicoArt ObterCubAtividadeTipoObraServicoArtAtivo(int atividadeArtID,
            int tipoObraServicoID, int? tipoObraServicoComplementoID);

        IQueryable<CubAtividadeTipoObraServicoArt> ObterAssociadosAtivosPorAtividadeArt(int atividadeArtID);

        bool ExisteAssociacaoAtivaParaAtividadeObraServico(int atividadeArtID, int tipoObraServicoID,int? tipoObraServicoComplementoID);
    }
}
