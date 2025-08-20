namespace Test.Logic.Builders.SistemaLegado.Art
{
    using Domain.Logic.Entities.Galera;

    internal class ArtAtividadeSistemaLegadoBuilder
    {
        private long _atividadeArtID;
        private long _artID;
        private int _nivel;
        private int _atividade;
        private string _codigo;
        private decimal? _quantidade;
        private int _unidade;
        private string _gapAtividade2;
        private string _gapNumeroArt;
        private ArtSistemaLegado _art;
        private AtividadeArtSistemaLegado _atividadeArt;
        private ClassificacaoArtSistemaLegado _classificacao;
        private ClassificacaoArtWebSistemaLegado _classificacaoArtWeb;
        private NivelArtSistemaLegado _nivelArt;
        private UnidadeMedidaArtSistemaLegado _unidadeMedida;

        internal static ArtAtividadeSistemaLegadoBuilder CriarUmaNovaAtividadeTecnica()
        {
            return new ArtAtividadeSistemaLegadoBuilder();
        }

        internal ArtAtividadeSistemaLegadoBuilder ComAtividadeArtID(long atividadeArtID)
        {
            _atividadeArtID = atividadeArtID;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComArtID(long artID)
        {
            _artID = artID;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComNivel(int nivel)
        {
            _nivel = nivel;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComAtividade(int atividade)
        {
            _atividade = atividade;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComCodigo(string codigo)
        {
            _codigo = codigo;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComQuantidade(decimal quantidade)
        {
            _quantidade = quantidade;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComUnidade(int unidade)
        {
            _unidade = unidade;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComGapAtividade2(string gapAtividade2)
        {
            _gapAtividade2 = gapAtividade2;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComGapNumeroArt(string gapNumeroArt)
        {
            _gapNumeroArt = gapNumeroArt;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComArt(ArtSistemaLegado art)
        {
            _art = art;
            _artID = art.ArtID;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComAtividadeArt(AtividadeArtSistemaLegado atividadeArt)
        {
            _atividadeArt = atividadeArt;
            _atividade = atividadeArt.Codigo;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComClassificacao(ClassificacaoArtSistemaLegado classificacao)
        {
            _classificacao = classificacao;
            _codigo = classificacao.Codigo;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComClassificacaoArtWeb(ClassificacaoArtWebSistemaLegado classificacaoArtWeb)
        {
            _classificacaoArtWeb = classificacaoArtWeb;
            _codigo = classificacaoArtWeb.CodigoClassificacao;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComNivelArt(NivelArtSistemaLegado nivelArt)
        {
            _nivelArt = nivelArt;
            _nivel = nivelArt.Codigo;
            return this;
        }

        internal ArtAtividadeSistemaLegadoBuilder ComUnidadeMedida(UnidadeMedidaArtSistemaLegado unidadeMedida)
        {
            _unidadeMedida = unidadeMedida;
            _unidade = unidadeMedida.Codigo;
            return this;
        }

        internal ArtAtividadeSistemaLegado Criar()
        {
            return new ArtAtividadeSistemaLegado
            {
                ArtID = _artID,
                Codigo = _codigo,
                Art = _art,
                Atividade = _atividade,
                AtividadeArt = _atividadeArt,
                AtividadeArtID = _atividadeArtID,
                Classificacao = _classificacao,
                ClassificacaoArtWeb = _classificacaoArtWeb,
                GapAtividade2 = _gapAtividade2,
                GapNumeroArt = _gapNumeroArt,
                Nivel = _nivel,
                NivelArt = _nivelArt,
                Quantidade = _quantidade,
                Unidade = _unidade,
                UnidadeMedida = _unidadeMedida
            };
        }
    }
}