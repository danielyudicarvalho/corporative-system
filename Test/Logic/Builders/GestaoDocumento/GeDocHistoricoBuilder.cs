namespace Test.Logic.Builders.GestaoDocumento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.GestaoDocumento;
    using System;

    internal class GeDocHistoricoBuilder
    {
        private int _geDocHistoricoID;
        private int _geDocID;
        private int _areaID;
        private int _servicoID;
        private string _descricao;
        private bool? _permiteConsultaExterna;
        private bool _exibirNoAcessoRapido;
        private int? _sumarioAnexoOriginalID;
        private int? _sumarioAnexoVisualizacaoID;
        private EAcaoGeDoc _acaoValorID;
        private ESituacaoGeDoc? _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private GeDoc _documento;
        private Area _area;
        private Servico _servico;
        private SumarioAnexo _documentoOriginal;
        private SumarioAnexo _documentoVisualizacao;

        internal static GeDocHistoricoBuilder CriarUmNovoGeDocHistorico()
        {
            return new GeDocHistoricoBuilder();
        }

        internal GeDocHistoricoBuilder ComGeDocHistoricoID(int geDocHistoricoID)
        {
            _geDocHistoricoID = geDocHistoricoID;
            return this;
        }

        internal GeDocHistoricoBuilder ComGeDocID(int geDocID)
        {
            _geDocID = geDocID;
            return this;
        }

        internal GeDocHistoricoBuilder ComDocumento(GeDoc documento)
        {
            _documento = documento;
            _geDocID = documento.GeDocID;
            return this;
        }

        internal GeDocHistoricoBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal GeDocHistoricoBuilder ComArea(Area area)
        {
            _areaID = area.AreaID;
            _area = area;
            return this;
        }

        internal GeDocHistoricoBuilder ComServicoID(int servicoID)
        {
            _servicoID = servicoID;
            return this;
        }

        internal GeDocHistoricoBuilder ComServico(Servico servico)
        {
            _servico = servico;
            _servicoID = servico.ServicoID;
            return this;
        }

        internal GeDocHistoricoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal GeDocHistoricoBuilder PermitindoConsultaExterna()
        {
            _permiteConsultaExterna = true;
            return this;
        }

        internal GeDocHistoricoBuilder ExibidoNoAcessoRapido()
        {
            _exibirNoAcessoRapido = true;
            return this;
        }

        internal GeDocHistoricoBuilder ComSumarioAnexoOriginalID(int sumarioAnexoOriginalID)
        {
            _sumarioAnexoOriginalID = sumarioAnexoOriginalID;
            return this;
        }

        internal GeDocHistoricoBuilder ComDocumentoOriginal(SumarioAnexo anexoOriginal)
        {
            _documentoOriginal = anexoOriginal;
            _sumarioAnexoOriginalID = anexoOriginal.SumarioAnexoID;
            return this;
        }

        internal GeDocHistoricoBuilder ComSumarioAnexoVisualizacaoID(int sumarioAnexoVisualizacaoID)
        {
            _sumarioAnexoVisualizacaoID = sumarioAnexoVisualizacaoID;
            return this;
        }

        internal GeDocHistoricoBuilder ComDocumentoVisualizacao(SumarioAnexo anexoVisualizacao)
        {
            _documentoVisualizacao = anexoVisualizacao;
            _sumarioAnexoVisualizacaoID = anexoVisualizacao.SumarioAnexoID;
            return this;
        }

        internal GeDocHistoricoBuilder ComAcao(EAcaoGeDoc acaoValorID)
        {
            _acaoValorID = acaoValorID;
            return this;
        }

        internal GeDocHistoricoBuilder ComSituacao(ESituacaoGeDoc situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal GeDocHistoricoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal GeDocHistoricoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal GeDocHistorico Criar()
        {
            return new GeDocHistorico
            {
                GeDocHistoricoID = _geDocHistoricoID,
                DocumentoOriginal = _documentoOriginal,
                DocumentoVisualizacao = _documentoVisualizacao,
                AreaID = _areaID,
                ServicoID = _servicoID,
                SumarioAnexoOriginalID = _sumarioAnexoOriginalID,
                SumarioAnexoVisualizacaoID = _sumarioAnexoVisualizacaoID,
                SituacaoValorID = _situacaoValorID,
                Servico = _servico,
                Area = _area,
                DataCadastro = _dataCadastro,
                Descricao = _descricao,
                PermiteConsultaExterna = _permiteConsultaExterna,
                UsuarioCadastroID = _usuarioCadastroID,
                Documento = _documento,
                AcaoValorID = _acaoValorID,
                GeDocID = _geDocID,
                ExibirNoAcessoRapido = _exibirNoAcessoRapido
            };
        }
    }
}