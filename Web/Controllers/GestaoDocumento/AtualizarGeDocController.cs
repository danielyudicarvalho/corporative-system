namespace MVC.Controllers.GestaoDocumento
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.GestaoDocumento;
    using Application.ViewModel.GestaoDocumento.Passo.PalavraChave;
    using Architecture;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class GeDocController
    {
        [PermissaoAcesso("Atualizar", controller)]
        public ActionResult Atualizar(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            AnexoOriginalAtualizacao = null;
            AnexoVisualizacaoAtualizacao = null;
            PalavrasChavesAtualizacao = null;

            var viewModel = _geDocApp.ObterParaAtualizar(id);
            if (viewModel.EhValido)
            {
                AnexoOriginalAtualizacao = viewModel.AnexoOriginal;
                AnexoVisualizacaoAtualizacao = viewModel.AnexoVisualizacao;
                PalavrasChavesAtualizacao = viewModel.Palavras;
                return View("~/Views/GestaoDocumento/Atualizar/Atualizar.cshtml", ConfigurarViewModelAtualizacao(viewModel));
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, PermissaoAcesso("Atualizar", controller)]
        public ActionResult Atualizar(AtualizarOuRevisarGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.AnexoOriginal = AnexoOriginalAtualizacao;
            viewModel.AnexoVisualizacao = AnexoVisualizacaoAtualizacao;
            viewModel.Palavras = PalavrasChavesAtualizacao;
            viewModel = _geDocApp.Atualizar(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/GestaoDocumento/Atualizar/Atualizar.cshtml", ConfigurarViewModelAtualizacao(viewModel));

            AnexoOriginalAtualizacao = null;
            AnexoVisualizacaoAtualizacao = null;
            PalavrasChavesAtualizacao = null;
            return RedirectToAction("Visualizar", new { id = viewModel.Codigo });
        }

        [PermissaoAcesso("Atualizar", controller)]
        public JsonResult ObterServicosAtivosPorAreaAtualizacao(int areaID)
        {
            return Json(_servicoApp.ObterServicosAtivosPorAreaIDSelect2(areaID, UsuarioLogado), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Atualizar", controller)]
        public virtual JsonResult UploadAnexoDocumentoAtualizacao(bool original)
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
                    AnexoOriginalAtualizacao = anexo;
                else
                    AnexoVisualizacaoAtualizacao = anexo;

                return Json(new { arquivoID = anexo.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("Atualizar", controller)]
        public JsonResult RemoverAnexoDocumentoAtualizacao(bool original)
        {
            if (original)
                AnexoOriginalAtualizacao = null;
            else
                AnexoVisualizacaoAtualizacao = null;

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Atualizar", controller)]
        public ActionResult PdfAnexoDocumentoVisualizacaoAtualizacao()
        {
            if (AnexoVisualizacaoAtualizacao?.Arquivo == null) return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var stream = new MemoryStream(AnexoVisualizacaoAtualizacao.Arquivo);
            return File(stream.ToArray(), "application/pdf");
        }

        [HttpPost, PermissaoAcesso("Atualizar", controller)]
        public ActionResult AdicionarPalavraChaveAtualizacao(AdicionarPalavraChaveGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelAtualizar = new AtualizarOuRevisarGeDocViewModel { Palavras = PalavrasChavesAtualizacao };
            viewModelAtualizar.AdicionarPalavraChave(viewModel);
            EmiteMensagem(viewModelAtualizar.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/Atualizar/_Palavras.cshtml", viewModelAtualizar);
        }

        [PermissaoAcesso("Atualizar", controller)]
        public ActionResult RemoverPalavraChaveAtualizacao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new AtualizarOuRevisarGeDocViewModel { Palavras = PalavrasChavesAtualizacao };
            viewModel.RemoverPalavraChave(id);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/Atualizar/_Palavras.cshtml", viewModel);
        }

        private AtualizarOuRevisarGeDocViewModel ConfigurarViewModelAtualizacao(AtualizarOuRevisarGeDocViewModel viewModel)
        {
            viewModel.Areas = _areaApp.ObterAreasAtivasSelectList();
            viewModel.PalavrasChaves = _palavraChaveApp.ObterPalavrasAtivasSelectList();

            if (viewModel.AreaID.HasValue)
                viewModel.Servicos = _servicoApp.ObterServicosAtivosPorAreaIDSelectList(viewModel.AreaID.Value);

            return viewModel;
        }
        private NovoAnexoViewModel AnexoOriginalAtualizacao
        {
            get
            {
                var anx = Session["AnexoOriginalGeDocAtualizacao"];
                return (anx != null ? (NovoAnexoViewModel)Session["AnexoOriginalGeDocAtualizacao"] : null);
            }
            set { Session["AnexoOriginalGeDocAtualizacao"] = value; }
        }
        private NovoAnexoViewModel AnexoVisualizacaoAtualizacao
        {
            get
            {
                var anx = Session["AnexoVisualizacaoGeDocAtualizacao"];
                return (anx != null ? (NovoAnexoViewModel)Session["AnexoVisualizacaoGeDocAtualizacao"] : null);
            }
            set { Session["AnexoVisualizacaoGeDocAtualizacao"] = value; }
        }
        private List<AdicionarPalavraChaveGeDocViewModel> PalavrasChavesAtualizacao
        {
            get
            {
                var palavras = Session["PalavrasChavesGeDocAtualizacao"];
                return (palavras != null ? (List<AdicionarPalavraChaveGeDocViewModel>)Session["PalavrasChavesGeDocAtualizacao"] : null);
            }
            set { Session["PalavrasChavesGeDocAtualizacao"] = value; }
        }
    }
}