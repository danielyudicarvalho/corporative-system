namespace Test.Logic.Builders.Art
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Art.Tos;
    using System.Collections.Generic;

    internal class TipoObraServicoArtBuilder
    {
        private int _tipoObraServicoArtID;
        private int _grupoArtID;
        private string _descricao;
        private int? _tipoObraServicoArtPaiID;
        private string _numeroDecisao;
        private int? _confeaID;
        private string _codigoCONFEA;
        private int? _novoTipoObraServicoArtID;
        private EAreaInstancia? _areaID;
        private ESituacaoTipoObraServicoArt _situacaoValorID;
        private GrupoArt _grupoArt;
        private TipoObraServicoArt _tipoObraServicoArtPai;
        private TipoObraServicoArt _novoTipoObraServicoArt;
        private readonly List<TipoObraServicoArt> _tipoObraServicoArtFilhos = new List<TipoObraServicoArt>();
        private readonly List<TipoObraServicoArtHistorico> _historicos = new List<TipoObraServicoArtHistorico>();

        internal static TipoObraServicoArtBuilder CriarUmNovoTipoObraServicoArt()
        {
            return new TipoObraServicoArtBuilder();
        }

        internal TipoObraServicoArtBuilder ComTipoObraServicoArtID(int tipoObraServicoArtID)
        {
            _tipoObraServicoArtID = tipoObraServicoArtID;
            return this;
        }

        internal TipoObraServicoArtBuilder ComGrupoArtID(int grupoArtID)
        {
            _grupoArtID = grupoArtID;
            return this;
        }

        internal TipoObraServicoArtBuilder ComGrupoArt(GrupoArt grupoArt)
        {
            _grupoArt = grupoArt;
            _grupoArtID = grupoArt.GrupoArtID;
            return this;
        }

        internal TipoObraServicoArtBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal TipoObraServicoArtBuilder ComTipoObraServicoArtPaiID(int tipoObraServicoArtPaiID)
        {
            _tipoObraServicoArtPaiID = tipoObraServicoArtPaiID;
            return this;
        }

        internal TipoObraServicoArtBuilder ComTipoObraServicoArtPai(TipoObraServicoArt tipoObraServicoArtPai)
        {
            _tipoObraServicoArtPai = tipoObraServicoArtPai;
            _tipoObraServicoArtPaiID = tipoObraServicoArtPai.TipoObraServicoArtID;
            return this;
        }

        internal TipoObraServicoArtBuilder ComNumeroDecisao(string numeroDecisao)
        {
            _numeroDecisao = numeroDecisao;
            return this;
        }

        internal TipoObraServicoArtBuilder ComCodigoCONFEA(string codigoCONFEA)
        {
            _codigoCONFEA = codigoCONFEA;
            return this;
        }

        internal TipoObraServicoArtBuilder ComCONFEAID(int confeaID)
        {
            _confeaID = confeaID;
            return this;
        }

        internal TipoObraServicoArtBuilder ComArea(EAreaInstancia areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal TipoObraServicoArtBuilder ComSituacao(ESituacaoTipoObraServicoArt situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal TipoObraServicoArtBuilder AdicionarTipoObraServico(TipoObraServicoArt tipoObraServicoArt)
        {
            _tipoObraServicoArtFilhos.Add(tipoObraServicoArt);
            return this;
        }

        internal TipoObraServicoArtBuilder ComNovoTipoObraServicoArtID(int novoTipoObraServicoArtID)
        {
            _novoTipoObraServicoArtID = novoTipoObraServicoArtID;
            return this;
        }

        internal TipoObraServicoArtBuilder ComNovoTipoObraServicoArt(TipoObraServicoArt novoTipoObraServicoArt)
        {
            _novoTipoObraServicoArt = novoTipoObraServicoArt;
            _novoTipoObraServicoArtID = novoTipoObraServicoArt.TipoObraServicoArtID;
            return this;
        }

        internal TipoObraServicoArtBuilder AdicionarHistorico(TipoObraServicoArtHistorico tipoObraServicoArtHistorico)
        {
            _historicos.Add(tipoObraServicoArtHistorico);
            return this;
        }

        internal TipoObraServicoArt Criar()
        {
            return new TipoObraServicoArt
            {
                TipoObraServicoArtID = _tipoObraServicoArtID,
                AreaID = _areaID,
                Descricao = _descricao,
                GrupoArt = _grupoArt,
                GrupoArtID = _grupoArtID,
                NumeroDecisao = _numeroDecisao,
                SituacaoValorID = _situacaoValorID,
                TipoObraServicoArtFilhos = _tipoObraServicoArtFilhos,
                TipoObraServicoArtPai = _tipoObraServicoArtPai,
                TipoObraServicoArtPaiID = _tipoObraServicoArtPaiID,
                CONFEAID = _confeaID,
                CodigoCONFEA = _codigoCONFEA,
                NovoTipoObraServicoArtID = _novoTipoObraServicoArtID,
                NovoTipoObraServicoArt = _novoTipoObraServicoArt,
                Historicos = _historicos
            };
        }
    }
}