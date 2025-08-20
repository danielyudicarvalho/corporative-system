namespace Test.Logic.Builders.GestaoDocumento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.GestaoDocumento;
    using System;
    using System.Collections.Generic;

    internal class GeDocBuilder
    {
        private int _geDocID;
        private Guid _id;
        private int? _geDocSubstitutoID;
        private int? _geDocSubstituidoID;
        private int _areaID;
        private int _servicoID;
        private string _descricao;
        private bool _permiteConsultaExterna;
        private bool _exibirNoAcessoRapido;
        private int _sumarioAnexoOriginalID;
        private int _sumarioAnexoVisualizacaoID;
        private DateTime? _dataProximaRevisao;
        private int? _versao;
        private EAcaoGeDoc _ultimaAcaoValorID;
        private ESituacaoGeDoc _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private DateTime? _dataAtualizacao;
        private int? _usuarioAtualizacaoID;
        private GeDoc _documentoSubstituto;
        private GeDoc _documentoSubstituido;
        private Area _area;
        private Servico _servico;
        private SumarioAnexo _documentoOriginal;
        private SumarioAnexo _documentoVisualizacao;
        private Anexo _anexoOriginal;
        private Anexo _anexoVisualizacao;
        private readonly List<GeDocHistorico> _historicos = new List<GeDocHistorico>();
        private readonly List<GeDocNivelAcesso> _niveis = new List<GeDocNivelAcesso>();
        private readonly List<GeDocPalavra> _palavras = new List<GeDocPalavra>();
        private readonly List<GeDocAcessoRapido> _acessosRapidos = new List<GeDocAcessoRapido>();

        internal static GeDocBuilder CriarUmNovoGeDoc()
        {
            return new GeDocBuilder();
        }

        internal GeDocBuilder ComGeDocID(int geDocID)
        {
            _geDocID = geDocID;
            return this;
        }

        internal GeDocBuilder ComId(Guid id)
        {
            _id = id;
            return this;
        }

        internal GeDocBuilder ComGeDocSubstitutoID(int geDocSubstitutoID)
        {
            _geDocSubstitutoID = geDocSubstitutoID;
            return this;
        }

        internal GeDocBuilder ComDocumentoSubstituto(GeDoc documentoSubstituto)
        {
            _documentoSubstituto = documentoSubstituto;
            _geDocSubstitutoID = documentoSubstituto.GeDocID;
            return this;
        }

        internal GeDocBuilder ComGeDocSubstituidoID(int geDocSubstituidoID)
        {
            _geDocSubstituidoID = geDocSubstituidoID;
            return this;
        }

        internal GeDocBuilder ComDocumentoSubstituido(GeDoc documentoSubstituido)
        {
            _documentoSubstituido = documentoSubstituido;
            _geDocSubstituidoID = documentoSubstituido.GeDocID;
            return this;
        }

        internal GeDocBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal GeDocBuilder ComArea(Area area)
        {
            _areaID = area.AreaID;
            _area = area;
            return this;
        }

        internal GeDocBuilder ComServicoID(int servicoID)
        {
            _servicoID = servicoID;
            return this;
        }

        internal GeDocBuilder ComServico(Servico servico)
        {
            _servico = servico;
            _servicoID = servico.ServicoID;
            return this;
        }

        internal GeDocBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal GeDocBuilder PermitindoConsultaExterna()
        {
            _permiteConsultaExterna = true;
            return this;
        }

        internal GeDocBuilder ExibidoNoAcessoRapido()
        {
            _exibirNoAcessoRapido = true;
            return this;
        }

        internal GeDocBuilder ComSumarioAnexoOriginalID(int sumarioAnexoOriginalID)
        {
            _sumarioAnexoOriginalID = sumarioAnexoOriginalID;
            return this;
        }

        internal GeDocBuilder ComDocumentoOriginal(SumarioAnexo anexoOriginal)
        {
            _documentoOriginal = anexoOriginal;
            _sumarioAnexoOriginalID = anexoOriginal.SumarioAnexoID;
            return this;
        }

        internal GeDocBuilder ComSumarioAnexoVisualizacaoID(int sumarioAnexoVisualizacaoID)
        {
            _sumarioAnexoVisualizacaoID = sumarioAnexoVisualizacaoID;
            return this;
        }

        internal GeDocBuilder ComDocumentoVisualizacao(SumarioAnexo anexoVisualizacao)
        {
            _documentoVisualizacao = anexoVisualizacao;
            _sumarioAnexoVisualizacaoID = anexoVisualizacao.SumarioAnexoID;
            return this;
        }

        internal GeDocBuilder ComDataProximaRevisao(DateTime dataProximaRevisao)
        {
            _dataProximaRevisao = dataProximaRevisao;
            return this;
        }

        internal GeDocBuilder ComVersao(int versao)
        {
            _versao = versao;
            return this;
        }

        internal GeDocBuilder ComUltimaAcao(EAcaoGeDoc ultimaAcaoValorID)
        {
            _ultimaAcaoValorID = ultimaAcaoValorID;
            return this;
        }

        internal GeDocBuilder ComSituacao(ESituacaoGeDoc situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal GeDocBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal GeDocBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal GeDocBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal GeDocBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal GeDocBuilder ComAnexoOriginal(Anexo documentoOriginal)
        {
            _anexoOriginal = documentoOriginal;
            return this;
        }

        internal GeDocBuilder ComAnexoVisualizacao(Anexo documentoVisualizacao)
        {
            _anexoVisualizacao = documentoVisualizacao;
            return this;
        }

        internal GeDocBuilder AdicionarHistorico(GeDocHistorico historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal GeDocBuilder AdicionarNivelAcesso(GeDocNivelAcesso nivelAcesso)
        {
            _niveis.Add(nivelAcesso);
            return this;
        }

        internal GeDocBuilder AdicionarPalavraChave(GeDocPalavra palavraChave)
        {
            _palavras.Add(palavraChave);
            return this;
        }

        internal GeDocBuilder AdicionarAcessoRapido(GeDocAcessoRapido acessoRapido)
        {
            _acessosRapidos.Add(acessoRapido);
            return this;
        }

        internal GeDoc Criar()
        {
            return new GeDoc
            {
                DocumentoOriginal = _documentoOriginal,
                DocumentoVisualizacao = _documentoVisualizacao,
                AnexoOriginal = _anexoOriginal,
                AnexoVisualizacao = _anexoVisualizacao,
                AreaID = _areaID,
                ServicoID = _servicoID,
                SumarioAnexoOriginalID = _sumarioAnexoOriginalID,
                SumarioAnexoVisualizacaoID = _sumarioAnexoVisualizacaoID,
                SituacaoValorID = _situacaoValorID,
                Servico = _servico,
                Area = _area,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                Descricao = _descricao,
                DataProximaRevisao = _dataProximaRevisao,
                DocumentoSubstituido = _documentoSubstituido,
                DocumentoSubstituto = _documentoSubstituto,
                GeDocID = _geDocID,
                GeDocSubstituidoID = _geDocSubstituidoID,
                GeDocSubstitutoID = _geDocSubstitutoID,
                Historicos = _historicos,
                Niveis = _niveis,
                Palavras = _palavras,
                UltimaAcaoValorID = _ultimaAcaoValorID,
                PermiteConsultaExterna = _permiteConsultaExterna,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID,
                Versao = _versao,
                Id = _id,
                AcessosRapidos = _acessosRapidos,
                ExibirNoAcessoRapido = _exibirNoAcessoRapido
            };
        }
    }
}