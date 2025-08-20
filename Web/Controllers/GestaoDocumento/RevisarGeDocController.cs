namespace MVC.Controllers.GestaoDocumento
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.GestaoDocumento;
    using Architecture;
    using System;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class GeDocController
    {
        [PermissaoAcesso("Revisar", controller)]
        public ActionResult Revisar(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            AnexoOriginalRevisao = null;
            AnexoVisualizacaoRevisao = null;

            var viewModel = _geDocApp.ObterParaRevisar(id);
            if (viewModel.EhValido)
            {
                AnexoOriginalRevisao = viewModel.AnexoOriginal;
                AnexoVisualizacaoRevisao = viewModel.AnexoVisualizacao;
                return View("~/Views/GestaoDocumento/Revisar.cshtml", ConfigurarViewModelRevisao(viewModel));
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, PermissaoAcesso("Revisar", controller)]
        public ActionResult Revisar(AtualizarOuRevisarGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.AnexoOriginal = AnexoOriginalRevisao;
            viewModel.AnexoVisualizacao = AnexoVisualizacaoRevisao;
            viewModel = _geDocApp.Revisar(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/GestaoDocumento/Revisar.cshtml", ConfigurarViewModelRevisao(viewModel));

            AnexoOriginalRevisao = null;
            AnexoVisualizacaoRevisao = null;
            return RedirectToAction("Visualizar", new { id = viewModel.Codigo });
        }

        [PermissaoAcesso("Revisar", controller)]
        public JsonResult ObterServicosAtivosPorAreaRevisao(int areaID)
        {
            return Json(_servicoApp.ObterServicosAtivosPorAreaIDSelect2(areaID, UsuarioLogado), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Revisar", controller)]
        public virtual JsonResult UploadAnexoDocumentoRevisao(bool original)
        {
            if (!UsuarioEstaLogado) return Json(new { status = "erro", error = "Usuário não está logado!" }, JsonRequestBehavior.AllowGet);

            if (Request.Files == null || Request.Files.Count == 0 || Request.Files[0] == null || Request.Files[0].ContentLength <= 0)
                return Json(new { status = "erro", error = "Nenhum arquivo informado!" }, JsonRequestBehavior.AllowGet);

            var arquivo = Request.Files[0];
            using (var inputStream = arquivo.InputStream)
            {
                var stream = inputStream as MemoryStream;
                if (stream == null)
                {
                    stream = new MemoryStream();
                    inputStream.CopyTo(stream);
                }

                var nomes = arquivo.FileName.Split('\\');
                var anexo = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = stream.ToArray(), ArquivoID = Guid.NewGuid() };

                if (original)
                    AnexoOriginalRevisao = anexo;
                else
                    AnexoVisualizacaoRevisao = anexo;

                return Json(new { arquivoID = anexo.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("Revisar", controller)]
        public JsonResult RemoverAnexoDocumentoRevisao(bool original)
        {
            if (original)
                AnexoOriginalRevisao = null;
            else
                AnexoVisualizacaoRevisao = null;

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Revisar", controller)]
        public ActionResult PdfAnexoDocumentoVisualizacaoRevisao()
        {
            if (AnexoVisualizacaoRevisao?.Arquivo == null) return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var stream = new MemoryStream(AnexoVisualizacaoRevisao.Arquivo);
            return File(stream.ToArray(), "application/pdf");
        }

        private AtualizarOuRevisarGeDocViewModel ConfigurarViewModelRevisao(AtualizarOuRevisarGeDocViewModel viewModel)
        {
            viewModel.Areas = _areaApp.ObterAreasAtivasSelectList();
            viewModel.PalavrasChaves = _palavraChaveApp.ObterPalavrasAtivasSelectList();

            if (viewModel.AreaID.HasValue)
                viewModel.Servicos = _servicoApp.ObterServicosAtivosPorAreaIDSelectList(viewModel.AreaID.Value);

            return viewModel;
        }
        private NovoAnexoViewModel AnexoOriginalRevisao
        {
            get
            {
                var anx = Session["AnexoOriginalGeDocRevisao"];
                return (anx != null ? (NovoAnexoViewModel)Session["AnexoOriginalGeDocRevisao"] : null);
            }
            set { Session["AnexoOriginalGeDocRevisao"] = value; }
        }
        private NovoAnexoViewModel AnexoVisualizacaoRevisao
        {
            get
            {
                var anx = Session["AnexoVisualizacaoGeDocRevisao"];
                return (anx != null ? (NovoAnexoViewModel)Session["AnexoVisualizacaoGeDocRevisao"] : null);
            }
            set { Session["AnexoVisualizacaoGeDocRevisao"] = value; }
        }
    }
}