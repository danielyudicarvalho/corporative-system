using System.Linq;
using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Art.Cub;
using Domain.Logic.Interfaces.Repository.Modules.Art.Cub;

namespace Data.Logic.Modules.Art.Cub
{
    public class CubAtividadeTipoObraServicoArtRepository : BaseRepositorio<CubAtividadeTipoObraServicoArt, ECreaContext>, ICubAtividadeTipoObraServicoArtRepository
    {
        public CubAtividadeTipoObraServicoArt ObterCubAtividadeTipoObraServicoArtAtivo(int atividadeArtID, int tipoObraServicoID,
            int? tipoObraServicoComplementoID)
        {
            return ObterUltimo(x =>
                x.AtividadeArtID == atividadeArtID &&
                x.SituacaoValorID == ESituacaoCubAtividadeTipoObraServicoArt.ATIVO && x.TipoObraServicoArtID == tipoObraServicoID &&
                x.TipoObraServicoComplementoArtID == tipoObraServicoComplementoID);
        }

        public IQueryable<CubAtividadeTipoObraServicoArt> ObterAssociadosAtivosPorAtividadeArt(int atividadeArtID)
        {
            return ObterSomente(x => x.AtividadeArtID == atividadeArtID && x.SituacaoValorID == ESituacaoCubAtividadeTipoObraServicoArt.ATIVO);
        }

        public bool ExisteAssociacaoAtivaParaAtividadeObraServico(int atividadeArtID, int tipoObraServicoID, int? tipoObraServicoComplementoID)
        {
            return Existe(x =>
                                x.AtividadeArtID == atividadeArtID &&
                        x.SituacaoValorID == ESituacaoCubAtividadeTipoObraServicoArt.ATIVO && x.TipoObraServicoArtID == tipoObraServicoID &&
                x.TipoObraServicoComplementoArtID == tipoObraServicoComplementoID);
        }
    }
}
