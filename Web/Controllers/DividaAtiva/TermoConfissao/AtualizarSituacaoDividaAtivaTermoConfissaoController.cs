namespace MVC.Controllers.DividaAtiva.TermoConfissao
{
    using Application.ViewModel.Processo.Administrativo.Documento;
    using Architecture;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Helpers.ProcessoAdministrativo;
    using Hubs.DividaAtiva;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Web.Mvc;

    public partial class DividaAtivaTermoConfissaoController
    {
        [PermissaoAcesso("AtualizarSituacao", controller)]
        public ActionResult AtualizarSituacao()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

            return View("~/Views/DividaAtiva/TermoConfissao/AtualizarSituacao.cshtml");
        }

        [PermissaoAcesso("AtualizarSituacao", controller)]
        public void ProcessarAtualizarSituacao()
        {
            if (!UsuarioEstaLogado) return;

            var atualizarSituacaoTermoConfissaoHub = new AtualizarSituacaoTermoConfissaoHub();
            atualizarSituacaoTermoConfissaoHub.IniciandoAtualizacao();
            Thread.Sleep(500);

            var documentos = dividaAtivaTermoConfissaoApp.ObterProcessoAdmDocumentoDosTermosAguardandoAssinatura();
            var relatorios = new List<KeyValuePair<int, byte[]>>();

            foreach (var documentoAssinado in documentos)
            {
                var viewModel = new ProcessoAdmLogGeracaoPdfViewModel { DocumentosSelecionados = new List<int> { documentoAssinado.ProcessoAdmDocumentoID } };
                var documentoPDf = new DocumentoPdf
                {
                    CodigoVerificador = documentoAssinado.CodigoVerificador,
                    Arquivo = anexoApp.ObterPorArquivoID(documentoAssinado.SumarioAnexo.ArquivoID)?.Arquivo,
                    Data = documentoAssinado.DataCadastro,
                    Usuario = documentoAssinado.UsuarioFinalizacao?.Nome ?? documentoAssinado.UsuarioCadastro.Nome,
                    TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF,
                    DocumentoID = documentoAssinado.ProcessoAdmDocumentoID,
                    DocumentoOriginalID = documentoAssinado.ObterProcessoAdmDocumentoOrigemID(),
                    PossuiCompleto = documentoAssinado.AssinaturasAtivasAssinadas.Any() || documentoAssinado.CienciasAtivasVistadas.Any(),
                    NumeroProtocoloFormatado = documentoAssinado.Processo.NumeroProtocoloFormatado
                };

                viewModel = ProcessoAdministrativoHelper.GerarCapaAssinaturasCienciasDocumentosTexto(viewModel, processoAdmLogGeracaoPdfApp, UsuarioLogado);
                viewModel = processoAdmLogGeracaoPdfApp.MergeDoPDf(viewModel, new List<DocumentoPdf> { documentoPDf }, string.Empty);
                relatorios.Add(new KeyValuePair<int, byte[]>(documentoAssinado.ProcessoAdmDocumentoID, viewModel.NovoPdf));
            }

            dividaAtivaTermoConfissaoApp.AtualizarSituacao(atualizarSituacaoTermoConfissaoHub.Atualizacao, atualizarSituacaoTermoConfissaoHub.FimAtualizacao, relatorios, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
        }
    }
}