namespace Application.Logic.Processo.Administrativo.ConsultaPublica.Documento
{
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.ConsultaPublica;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo.ConsultaPublica.Documento;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Administrativo.Documento;

    public class ConsultaPublicaDocumentoProcessoAdministrativoApplication : IConsultaPublicaDocumentoProcessoAdministrativoApplication
    {
        private readonly IDocumentoProcessoAdministrativoService _service;
        private readonly IAnexoService _anexoService;
        private readonly IConsultaPublicaProcessoAdministrativoService _consultaPublicaProcessoAdministrativoService;

        public ConsultaPublicaDocumentoProcessoAdministrativoApplication(IDocumentoProcessoAdministrativoService service, IAnexoService anexoService, IConsultaPublicaProcessoAdministrativoService consultaPublicaProcessoAdministrativoService)
        {
            _service = service;
            _anexoService = anexoService;
            _consultaPublicaProcessoAdministrativoService = consultaPublicaProcessoAdministrativoService;
        }

        public ProcessoAdmLogGeracaoPdfViewModel GerarMergeDocumentos(ProcessoAdmLogGeracaoPdfViewModel viewModel, List<ProcessoAdmDocumentoViewModel> documentos, string urlConsultaDocumento)
        {
            foreach (var documento in documentos)
            {
                var documentoPdf = new DocumentoPdf
                {
                    CodigoVerificador = documento.CodigoVerificador,
                    Data = documento.DataCadastro,
                    Usuario = documento.UsuarioFinalizacao?.Nome ?? documento.UsuarioCadastro.Nome,
                    DocumentoID = documento.ProcessoAdmDocumentoID,
                    DocumentoOriginalID = documento.ProcessoAdmDocumentoOrigemID,
                    NumeroProtocoloFormatado = documento.NumeroProtocoloFormatado

                };

                if (documento.SumarioAnexoID.HasValue && documento.DocumentoID.HasValue)
                {
                    var anexo = _anexoService.ObterPorArquivoID(documento.SumarioAnexo.ArquivoID);
                    documentoPdf.TipoExtensaoDocumento = (ETipoExtensaoDocumentoMergePdf)anexo.ObterTipoExtensaoDocumento();
                    documentoPdf.Arquivo = anexo.Arquivo;
                }
                else
                {
                    var documentoTexto = viewModel.DocumentosPDF.First(d => d.DocumentoID == documento.ProcessoAdmDocumentoID);

                    //troca os bytes do texto pelo do pdf com layout
                    documentoPdf.Arquivo = documentoTexto.Arquivo;
                    documentoPdf.TipoExtensaoDocumento = documentoTexto.TipoExtensaoDocumento;
                    if (documentoTexto.Complementares.Any())
                    {
                        documentoPdf.PossuiCompleto = true;
                        documentoPdf.Complementares.AddRange(documentoTexto.Complementares);
                    }
                    viewModel.DocumentosPDF.Remove(viewModel.DocumentosPDF.First(d => d.DocumentoID == documento.ProcessoAdmDocumentoID));
                }

                if (viewModel.DocumentosPDF.Any(d => d.DocumentoID == documento.ProcessoAdmDocumentoID))
                {
                    documentoPdf.PossuiCompleto = true;
                    var documentoComplementar = viewModel.DocumentosPDF.Last(d => d.DocumentoID == documento.ProcessoAdmDocumentoID);
                    documentoPdf.Complementares.Add(documentoComplementar);
                    viewModel.DocumentosPDF.Remove(documentoComplementar);
                }

                viewModel.DocumentosPDF.Add(documentoPdf);
            }

            viewModel.NovoPdf = PdfHelper.MergePdfs(urlConsultaDocumento, viewModel.DocumentosPDF);
            if (viewModel.NovoPdf == null)
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o pdf!");

            return viewModel;
        }

        public List<ProcessoAdmDocumentoViewModel> ObterDocumentosProcessoPublicoExternoValidosParaMergePDF(string numeroProtocolo)
        {
            var processoAdministrativo = _consultaPublicaProcessoAdministrativoService.ConsultaProcessoPublicoExterno(numeroProtocolo);
            return !processoAdministrativo.EhValido ? new List<ProcessoAdmDocumentoViewModel>() : Mapper.Map<List<ProcessoAdmDocumentoViewModel>>(processoAdministrativo.ObterDocumentosValidosParaMergePDF());
        }

        public List<ProcessoAdmDocumentoViewModel> ObterDocumentosProcessoPublicoInternoValidosParaMergePDF(string numeroProtocolo, string cpfCnpj)
        {
            var processoAdministrativo = _consultaPublicaProcessoAdministrativoService.ConsultaProcessoPublicoInterno(numeroProtocolo, cpfCnpj);
            return !processoAdministrativo.EhValido ? new List<ProcessoAdmDocumentoViewModel>() : Mapper.Map<List<ProcessoAdmDocumentoViewModel>>(processoAdministrativo.ObterDocumentosValidosParaMergePDF());
        }

        public ProcessoAdmDocumentoViewModel ObterDocumentoPorCodigoVerificador(string codigoVerificador)
        {
            var documento = _service.ObterDocumentoPorCodigoVerificador(codigoVerificador);

            var viewModel = Mapper.Map<ProcessoAdmDocumentoViewModel>(documento);
            viewModel.EhValido = documento.EhValido;
            viewModel.AdicionarMensagens(documento.ObterMensagens());
            return viewModel;
        }
    }
}