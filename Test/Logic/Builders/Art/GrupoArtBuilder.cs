namespace Test.Logic.Builders.Art
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Art.Tos;
    using System.Collections.Generic;

    internal class GrupoArtBuilder
    {
        private int _grupoArtID;
        private string _descricao;
        private int? _grupoArtPaiID;
        private string _numeroDecisao;
        private EAreaInstancia? _areaID;
        private ESituacaoGrupoArt _situacaoValorID;
        private GrupoArt _grupoArtPai;
        private readonly List<GrupoArt> _grupoArtFilhas = new List<GrupoArt>();

        internal static GrupoArtBuilder CriarUmNovoGrupoArt()
        {
            return new GrupoArtBuilder();
        }

        internal GrupoArtBuilder ComGrupoArtID(int grupoArtID)
        {
            _grupoArtID = grupoArtID;
            return this;
        }

        internal GrupoArtBuilder ComGrupoArtPaiID(int grupoArtPaiID)
        {
            _grupoArtPaiID = grupoArtPaiID;
            return this;
        }

        internal GrupoArtBuilder ComGrupoArtPai(GrupoArt grupoArtPai)
        {
            _grupoArtPai = grupoArtPai;
            _grupoArtID = grupoArtPai.GrupoArtID;
            return this;
        }

        internal GrupoArtBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal GrupoArtBuilder ComNumeroDecisao(string numeroDecisao)
        {
            _numeroDecisao = numeroDecisao;
            return this;
        }

        internal GrupoArtBuilder ComArea(EAreaInstancia areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal GrupoArtBuilder ComSituacao(ESituacaoGrupoArt situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal GrupoArtBuilder AdicionarTipoObraServico(GrupoArt grupoArt)
        {
            _grupoArtFilhas.Add(grupoArt);
            return this;
        }

        internal GrupoArt Criar()
        {
            return new GrupoArt
            {
                SituacaoValorID = _situacaoValorID,
                AreaID = _areaID,
                Descricao = _descricao,
                GrupoArtFilhas = _grupoArtFilhas,
                GrupoArtID = _grupoArtID,
                GrupoArtPai = _grupoArtPai,
                GrupoArtPaiID = _grupoArtPaiID,
                NumeroDecisao = _numeroDecisao
            };
        }
    }
}