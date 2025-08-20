namespace Application.Logic.Processo.Administrativo
{
    using Architecture;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Administrativo.Documento;

    public class ProcessoAdmLogGeracaoPdfApplication : BaseApplication<ProcessoAdmLogGeracaoPdf>, IProcessoAdmLogGeracaoPdfApplication
    {
        private readonly IProcessoAdmLogGeracaoPdfService _service;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdmService;
        private readonly IProcessoAdmDocumentoRepository _processoAdmDocumentoRepository;

        public ProcessoAdmLogGeracaoPdfApplication(IProcessoAdmLogGeracaoPdfService service, IDocumentoProcessoAdministrativoService documentoProcessoAdmService, IProcessoAdmDocumentoRepository processoAdmDocumentoRepository)
        {
            _service = service;
            _documentoProcessoAdmService = documentoProcessoAdmService;
            _processoAdmDocumentoRepository = processoAdmDocumentoRepository;
        }

        public ProcessoAdmLogGeracaoPdfViewModel ValidarParaGerarPdfDoProcesso(int processoAdministrativoID, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = _documentoProcessoAdmService.ValidarParaGerarPdfDoProcesso(processoAdministrativoID, usuarioLogado);

            var viewModel = Mapper.Map<ProcessoAdmLogGeracaoPdfViewModel>(processoAdministrativo);
            viewModel.EhValido = processoAdministrativo.EhValido;
            viewModel.AdicionarMensagens(processoAdministrativo.ObterMensagens());
            return viewModel;
        }

        public ProcessoAdmLogGeracaoPdfViewModel ObterDocumentosAtivosPorVolume(int processoAdministrativoID, int processoAdmVolumeID, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = _documentoProcessoAdmService.ValidarParaGerarPdfDoProcesso(processoAdministrativoID, usuarioLogado);

            var viewModel = Mapper.Map<ProcessoAdmLogGeracaoPdfViewModel>(processoAdministrativo);
            viewModel.EhValido = processoAdministrativo.EhValido;
            viewModel.AdicionarMensagens(processoAdministrativo.ObterMensagens());
            if (viewModel.EhValido)
                viewModel.DocumentosValidosParaGeracao = Mapper.Map<List<ProcessoAdmLogGeracaoPdfDocumentoViewModel>>(processoAdministrativo.DocumentosValidosParaGerarPdfPorVolume(processoAdmVolumeID));

            return viewModel;
        }

        public ProcessoAdmLogGeracaoPdfViewModel GerarLogGeracaoPdf(ProcessoAdmLogGeracaoPdfViewModel viewModel, string urlConsultaDocumento, UsuarioLogado usuarioLogado)
        {
            var processoAdmLogGeracaoPdf = _service.GerarLog(viewModel.ProcessoAdministrativoID, viewModel.DocumentosSelecionados, usuarioLogado);

            viewModel.EhValido = processoAdmLogGeracaoPdf.EhValido;
            viewModel.AdicionarMensagens(processoAdmLogGeracaoPdf.ObterMensagens());
            if (!viewModel.EhValido) return viewModel;

            viewModel = MergeDoPDf(viewModel, processoAdmLogGeracaoPdf.ObterDocumentosPDF(), urlConsultaDocumento);
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorioCapaProcesso(List<int> documentos, UsuarioLogado usuarioLogado)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "Processo/Administrativo/Capa"
            };
            documentos.ForEach(d => relatorio.AdicionarParametro("ProcessoAdmDocumentos", d.ToString()));
            relatorio.AdicionarParametro("NomeUsuario", usuarioLogado.Nome);
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioHistoricoProcesso(int processoAdministrativoID)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "Processo/Administrativo/Historico/HistoricoProcessoAdm"
            };
            relatorio.AdicionarParametro("id", processoAdministrativoID.ToString());
            return relatorio;
        }

        public bool ProcessoAdmDocumentoPossuiAssinaturasValidasOuCienciasValidas(int processoAdmDocumentoID)
        {
            return _processoAdmDocumentoRepository.ProcessoAdmDocumentoPossuiAssinaturasValidasOuCienciasValidas(processoAdmDocumentoID);
        }

        public bool ProcessoAdmDocumentoEhTexto(int processoAdmDocumentoID)
        {
            return _processoAdmDocumentoRepository.ProcessoAdmDocumentoEhTexto(processoAdmDocumentoID);
        }

        public EmissorDeRelatorio EmitirRelatorioAssinaturasCienciasDocumento(int processoAdmDocumentoID)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "Processo/Administrativo/AssinaturasCienciasDocumento"
            };

            relatorio.AdicionarParametro("ProcessoAdmDocumentoID", processoAdmDocumentoID.ToString());
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioProcessoAdmDocumentoTexto(int processoAdmDocumentoID)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "Processo/Administrativo/ProcessoAdmDocumentoTexto"
            };

            relatorio.AdicionarParametro("ProcessoAdmDocumentoID", processoAdmDocumentoID.ToString());
            return relatorio;
        }

        public ProcessoAdmLogGeracaoPdfViewModel MergeDoPDf(ProcessoAdmLogGeracaoPdfViewModel viewModel, List<DocumentoPdf> documentos, string urlConsultaDocumento)
        {
            foreach (var documento in documentos)
            {
                if (documento.TipoExtensaoDocumento == ETipoExtensaoDocumentoMergePdf.TEXTO)
                {
                    var documentoTexto = viewModel.DocumentosPDF.First(d => d.DocumentoID == documento.DocumentoID);

                    //troca os bytes do texto pelo do pdf com layout
                    documento.TipoExtensaoDocumento = documentoTexto.TipoExtensaoDocumento;
                    documento.Arquivo = documentoTexto.Arquivo;
                    documento.Complementares.AddRange(documentoTexto.Complementares);
                    viewModel.DocumentosPDF.Remove(documentoTexto);
                }
                else
                {
                    if (viewModel.DocumentosPDF.All(d => d.DocumentoID != documento.DocumentoID)) continue;

                    var documentoComplementar = viewModel.DocumentosPDF.First(d => d.DocumentoID == documento.DocumentoID);
                    documento.Complementares.Add(documentoComplementar);
                    viewModel.DocumentosPDF.Remove(documentoComplementar);
                }
            }

            viewModel.DocumentosPDF.AddRange(documentos);
            viewModel.NovoPdf = PdfHelper.MergePdfs(urlConsultaDocumento, viewModel.DocumentosPDF);
            if (viewModel.NovoPdf == null)
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o pdf!");

            return viewModel;
        }
    }
}