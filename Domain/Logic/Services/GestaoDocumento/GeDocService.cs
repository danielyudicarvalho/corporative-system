namespace Domain.Logic.Services.GestaoDocumento
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.GestaoDocumento;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.GestaoDocumento;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.GestaoDocumento;
    using System;

    public partial class GeDocService : BaseService<GeDoc>, IGeDocService
    {
        private new readonly IGeDocRepository _repository;
        private readonly IAreaRepository _areaRepository;
        private readonly IServicoRepository _servicoRepository;
        private readonly IAnexoService _anexoService;
        private readonly IPerfilRepository _perfilRepository;
        private readonly IGeDocPalavraChaveRepository _palavraChaveRepository;

        public GeDocService(IGeDocRepository repository, IAreaRepository areaRepository, IServicoRepository servicoRepository, IAnexoService anexoService, IPerfilRepository perfilRepository,
            IGeDocPalavraChaveRepository palavraChaveRepository) : base(repository)
        {
            _repository = repository;
            _areaRepository = areaRepository;
            _servicoRepository = servicoRepository;
            _anexoService = anexoService;
            _perfilRepository = perfilRepository;
            _palavraChaveRepository = palavraChaveRepository;
        }

        public GeDoc ObterParaAlterar(Guid codigo)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            documento.VerificaSeEstaComSituacao(ESituacaoGeDoc.PENDENTE);
            if (!documento.EhValido) return documento;

            documento.AnexoOriginal = _anexoService.ObterPorArquivoID(documento.DocumentoOriginal.ArquivoID);
            documento.AnexoVisualizacao = _anexoService.ObterPorArquivoID(documento.DocumentoVisualizacao.ArquivoID);
            return documento;
        }

        public GeDoc ObterParaAlterarNivelAcessoOuAlterarPalavraChave(Guid codigo)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            documento.VerificaSeEstaComSituacao(ESituacaoGeDoc.ATIVO);
            return documento;
        }

        private GeDoc ObterPorCodigo(Guid codigo)
        {
            var documento = _repository.ObterPorGuid(codigo);
            if (documento != null) return documento;

            documento = new GeDoc();
            documento.AdicionarQuebraDeRegra("Documento não encontrado!");
            return documento;
        }
        private void AtualizarPasso(GeDoc geDoc)
        {
            if (_repository.Atualizar(geDoc))
                geDoc.AdicionarMensagemDeSucesso($"{geDoc.UltimaAcaoValorID.Descricao()} foi informado com sucesso!");
            else
                geDoc.AdicionarQuebraDeRegra($"Não foi possível atualizar o {geDoc.UltimaAcaoValorID.Descricao()}!");
        }
        private GeDoc ConfigurarAlteracaoDocumentoTela(GeDoc documentoTela, GeDoc geDoc, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            documentoTela.GeDocID = geDoc.GeDocID;
            documentoTela.DocumentoOriginal = geDoc.DocumentoOriginal;
            documentoTela.SumarioAnexoOriginalID = geDoc.SumarioAnexoOriginalID;
            documentoTela = SalvarAnexoOriginal(documentoTela, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!documentoTela.EhValido)
            {
                documentoTela.LimparMensagem(ETipoMensagem.SUCESSO);
                return documentoTela;
            }

            documentoTela.DocumentoVisualizacao = geDoc.DocumentoVisualizacao;
            documentoTela.SumarioAnexoVisualizacaoID = geDoc.SumarioAnexoVisualizacaoID;
            documentoTela = SalvarAnexoVisualizacao(documentoTela, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!documentoTela.EhValido)
            {
                documentoTela.LimparMensagem(ETipoMensagem.SUCESSO);
                return documentoTela;
            }

            documentoTela.Area = _areaRepository.ObterPorID(documentoTela.AreaID);
            documentoTela.Servico = _servicoRepository.ObterPorID(documentoTela.ServicoID);
            return documentoTela;
        }
        private GeDoc SalvarAnexoOriginal(GeDoc documento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (documento.AnexoOriginal?.Arquivo == null || documento.DocumentoOriginal != null && documento.DocumentoOriginal.ArquivoID == documento.AnexoOriginal.ArquivoID) return documento;

            documento.AnexoOriginal.NomeTabela = typeof(GeDoc).FullName;
            documento.AnexoOriginal.ChavePrimariaTabela = documento.GeDocID;
            _anexoService.Inserir(documento.AnexoOriginal, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!documento.AnexoOriginal.EhValido)
            {
                documento.EhValido = false;
                documento.AdicionarMensagens(documento.AnexoOriginal.ObterMensagens());
                return documento;
            }

            documento.DocumentoOriginal = documento.AnexoOriginal.SumarioAnexo;
            documento.SumarioAnexoOriginalID = documento.AnexoOriginal.SumarioAnexo.SumarioAnexoID;
            return documento;
        }
        private GeDoc SalvarAnexoVisualizacao(GeDoc documento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (documento.AnexoVisualizacao?.Arquivo == null || documento.DocumentoVisualizacao != null && documento.DocumentoVisualizacao.ArquivoID == documento.AnexoVisualizacao.ArquivoID) return documento;

            documento.AnexoVisualizacao.NomeTabela = typeof(GeDoc).FullName;
            documento.AnexoVisualizacao.ChavePrimariaTabela = documento.GeDocID;
            _anexoService.Inserir(documento.AnexoVisualizacao, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!documento.AnexoVisualizacao.EhValido)
            {
                documento.EhValido = false;
                documento.AdicionarMensagens(documento.AnexoVisualizacao.ObterMensagens());
                return documento;
            }

            documento.DocumentoVisualizacao = documento.AnexoVisualizacao.SumarioAnexo;
            documento.SumarioAnexoVisualizacaoID = documento.AnexoVisualizacao.SumarioAnexo.SumarioAnexoID;
            return documento;
        }
    }
}