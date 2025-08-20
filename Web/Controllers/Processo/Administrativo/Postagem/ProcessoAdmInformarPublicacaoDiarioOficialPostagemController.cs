namespace MVC.Controllers.Processo.Administrativo.Postagem
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Processo.Administrativo.Postagem;
    using Architecture;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ProcessoAdmPostagemController
    {
        [PermissaoAcesso("InformarPublicacaoDiarioOficial", controller)]
        public ActionResult InformarPublicacaoDiarioOficial(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAdmPostagemApp.ObterParaInformarPublicacaoDiarioOficial(id, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Visualizar", new { id });
            }

            RemoverAnexoPublicacaoDiarioOficial();
            return View("~/Views/Processo/Administrativo/Postagem/InformarPublicacaoDiarioOficial/InformarPublicacaoDiarioOficial.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("InformarPublicacaoDiarioOficial", controller)]
        public ActionResult InformarPublicacaoDiarioOficial(InformarPublicacaoDiarioOficialViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexo = AnexoPublicacaoDiarioOficial;
            viewModel = _processoAdmPostagemApp.InformarPublicacaoDiarioOficial(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Processo/Administrativo/Postagem/InformarPublicacaoDiarioOficial/InformarPublicacaoDiarioOficial.cshtml", viewModel);

            RemoverAnexoPublicacaoDiarioOficial();
            return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAdmPostagemID });
        }

        [PermissaoAcesso("InformarPublicacaoDiarioOficial", controller)]
        public virtual JsonResult UploadAnexoPublicacaoDiarioOficial()
        {
            var arquivos = Request.Files;
            if (arquivos == null || arquivos.Count == 0 || arquivos[0] == null || !UsuarioEstaLogado) return Json(new { status = "error" }, JsonRequestBehavior.AllowGet);

            var arquivo = arquivos[0];
            using (var inputStream = arquivo.InputStream)
            {
                using (var ms = new MemoryStream())
                {
                    inputStream.CopyTo(ms);
                    var nomes = arquivo.FileName.Split('\\');
                    AnexoPublicacaoDiarioOficial = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = ms.ToArray() };
                }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InformarPublicacaoDiarioOficial", controller)]
        public void RemoverAnexoPublicacaoDiarioOficial()
        {
            if (!UsuarioEstaLogado) return;

            AnexoPublicacaoDiarioOficial = null;
        }

        private NovoAnexoViewModel AnexoPublicacaoDiarioOficial
        {
            get
            {
                var anx = TempData["AnexoPublicacaoDiarioOficial"];
                return anx != null ? (NovoAnexoViewModel)TempData["AnexoPublicacaoDiarioOficial"] : null;
            }
            set { TempData["AnexoPublicacaoDiarioOficial"] = value; }
        }
    }
}