namespace MVC.Controllers.GestaoDocumento
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.GestaoDocumento.Passo;
    using Architecture;
    using System;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class GeDocController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo1(Guid? id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!id.HasValue) return View("~/Views/GestaoDocumento/Novo/Passo/DadosDocumento.cshtml", ConfigurarViewModelPasso1(new Passo1DadosGeDocViewModel()));

            var viewModel = _geDocApp.ObterParaAlterarDadosDocumento(id.Value);
            if (viewModel.EhValido)
            {
                AnexoOriginal = viewModel.AnexoOriginal;
                AnexoVisualizacao = viewModel.AnexoVisualizacao;
                return View("~/Views/GestaoDocumento/Novo/Passo/DadosDocumento.cshtml", ConfigurarViewModelPasso1(viewModel));
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo1(Passo1DadosGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.AnexoOriginal = AnexoOriginal;
            viewModel.AnexoVisualizacao = AnexoVisualizacao;
            viewModel = _geDocApp.InformarDadosDocumento(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Passo2", new { id = viewModel.Codigo });

            return View("~/Views/GestaoDocumento/Novo/Passo/DadosDocumento.cshtml", ConfigurarViewModelPasso1(viewModel));
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterServicosAtivosPorArea(int areaID)
        {
            return Json(_servicoApp.ObterServicosAtivosPorAreaIDSelect2(areaID, UsuarioLogado), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult UploadAnexoDocumento(bool original)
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
                    AnexoOriginal = anexo;
                else
                    AnexoVisualizacao = anexo;

                return Json(new { arquivoID = anexo.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult RemoverAnexoDocumento(bool original)
        {
            if (original)
                AnexoOriginal = null;
            else
                AnexoVisualizacao = null;

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult PdfAnexoDocumentoVisualizacao()
        {
            if (AnexoVisualizacao?.Arquivo == null) return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var stream = new MemoryStream(AnexoVisualizacao.Arquivo);
            return File(stream.ToArray(), "application/pdf");
        }

        private Passo1DadosGeDocViewModel ConfigurarViewModelPasso1(Passo1DadosGeDocViewModel viewModel)
        {
            viewModel.Areas = _areaApp.ObterAreasAtivasSelectList();

            if (viewModel.AreaID.HasValue)
                viewModel.Servicos = _servicoApp.ObterServicosAtivosPorAreaIDSelectList(viewModel.AreaID.Value);

            return viewModel;
        }
        private NovoAnexoViewModel AnexoOriginal
        {
            get
            {
                var anx = Session["AnexoOriginalGeDoc"];
                return (anx != null ? (NovoAnexoViewModel)Session["AnexoOriginalGeDoc"] : null);
            }
            set { Session["AnexoOriginalGeDoc"] = value; }
        }
        private NovoAnexoViewModel AnexoVisualizacao
        {
            get
            {
                var anx = Session["AnexoVisualizacaoGeDoc"];
                return (anx != null ? (NovoAnexoViewModel)Session["AnexoVisualizacaoGeDoc"] : null);
            }
            set { Session["AnexoVisualizacaoGeDoc"] = value; }
        }
    }
}