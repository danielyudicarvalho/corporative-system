namespace Test.Logic.Builders.Art
{
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Art.Cub;
    internal class AtividadeTecnicaArtBuilder
    {
        private int _atividadeTecnicaArtID;
        private int _artID;
        private int _atividadeArtID;
        private int? _tipoObraServicoArtID;
        private int? _tipoObraServicoComplementoArtID;
        private int _unidadeMedidaAtividadeArtID;
        private decimal? _quantidade;
        private int? _cubAtividadeTipoObraServicoArtID;
        private CubAtividadeTipoObraServicoArt _cubAtividadeTipoObraServicoArt;
        private int? nivelOperacaoArtID;
        private Art _art;
        private AtividadeArt _atividadeArt;
        private TipoObraServicoArt _tipoObraServicoArt;
        private TipoObraServicoArt _tipoObraServicoComplementoArt;
        private UnidadeAtividadeArt _unidadeMedidaAtividadeArt;
        private NivelOperacaoArt nivelOperacao;

        internal static AtividadeTecnicaArtBuilder CriarUmaNovAtividadeTecnicaArt()
        {
            return new AtividadeTecnicaArtBuilder();
        }

        internal AtividadeTecnicaArtBuilder ComAtividadeTecnicaArtID(int atividadeTecnicaArtID)
        {
            _atividadeTecnicaArtID = atividadeTecnicaArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComArtID(int artID)
        {
            _artID = artID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComArt(Art art)
        {
            _art = art;
            _artID = art.ArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComAtividadeArtID(int atividadeArtID)
        {
            _atividadeArtID = atividadeArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComNivelOperacaoArtID(int nivelOperacaoArtID)
        {
            this.nivelOperacaoArtID = nivelOperacaoArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComAtividadeArt(AtividadeArt atividadeArt)
        {
            _atividadeArt = atividadeArt;
            _atividadeArtID = atividadeArt.AtividadeArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComTipoObraServicoArtID(int tipoObraServicoArtID)
        {
            _tipoObraServicoArtID = tipoObraServicoArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComTipoObraServicoArt(TipoObraServicoArt tipoObraServicoArt)
        {
            _tipoObraServicoArt = tipoObraServicoArt;
            _tipoObraServicoArtID = tipoObraServicoArt.TipoObraServicoArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComTipoObraServicoComplementoArtID(int tipoObraServicoComplementoArtID)
        {
            _tipoObraServicoComplementoArtID = tipoObraServicoComplementoArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComTipoObraServicoComplementoArt(TipoObraServicoArt tipoObraServicoComplementoArt)
        {
            _tipoObraServicoComplementoArt = tipoObraServicoComplementoArt;
            _tipoObraServicoComplementoArtID = tipoObraServicoComplementoArt.TipoObraServicoArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComUnidadeMedidaAtividadeArtID(int unidadeMedidaAtividadeArtID)
        {
            _unidadeMedidaAtividadeArtID = unidadeMedidaAtividadeArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComUnidadeMedidaAtividadeArt(UnidadeAtividadeArt unidadeMedidaAtividadeArt)
        {
            _unidadeMedidaAtividadeArt = unidadeMedidaAtividadeArt;
            _unidadeMedidaAtividadeArtID = unidadeMedidaAtividadeArt.UnidadeAtividadeArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComNivelOperacaoArt(NivelOperacaoArt nivelOperacaoArt)
        {
            nivelOperacaoArtID = nivelOperacaoArt.NivelOperacaoArtID;
            nivelOperacao = nivelOperacaoArt;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComQuantidade(decimal quantidade)
        {
            _quantidade = quantidade;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComCubAtividadeTipoObraServicoArtID(int cubAtividadeTipoObraServicoArtID)
        {
            _cubAtividadeTipoObraServicoArtID = cubAtividadeTipoObraServicoArtID;
            return this;
        }

        internal AtividadeTecnicaArtBuilder ComCubAtividadeTipoObraServicoArt(CubAtividadeTipoObraServicoArt cubAtividadeTipoObraServicoArt)
        {
            _cubAtividadeTipoObraServicoArt = cubAtividadeTipoObraServicoArt;
            return this;
        }

        internal AtividadeTecnicaArt Criar()
        {
            return new AtividadeTecnicaArt
            {
                AtividadeTecnicaArtID = _atividadeTecnicaArtID,
                ArtID = _artID,
                AtividadeArtID = _atividadeArtID,
                TipoObraServicoArtID = _tipoObraServicoArtID,
                TipoObraServicoComplementoArtID = _tipoObraServicoComplementoArtID,
                UnidadeMedidaAtividadeArtID = _unidadeMedidaAtividadeArtID,
                Quantidade = _quantidade,
                CubAtividadeTipoObraServicoArtID = _cubAtividadeTipoObraServicoArtID,
                CubAtividadeTipoObraServicoArt = _cubAtividadeTipoObraServicoArt,
                Art = _art,
                TipoObraServicoArt = _tipoObraServicoArt,
                AtividadeArt = _atividadeArt,
                UnidadeMedidaAtividadeArt = _unidadeMedidaAtividadeArt,
                TipoObraServicoArtComplemento = _tipoObraServicoComplementoArt,
                NivelOperacaoArtID = nivelOperacaoArtID,
                NivelOperacaoArt =  nivelOperacao
            };
        }
    }
}