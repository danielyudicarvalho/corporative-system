namespace MVC.Controllers.Processo.Administrativo.Postagem
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Processo.Administrativo.Postagem.AR;
    using Architecture;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ProcessoAdmPostagemController
    {
        [PermissaoAcesso("ReceberAR", controller)]
        public ActionResult ReceberAR(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAdmPostagemApp.ObterParaReceberAR(id, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Visualizar", new { id });
            }

            viewModel.Motivos = _motivoDevolucaoArApp.ObterMotivosSelectListItem();
            return View("~/Views/Processo/Administrativo/Postagem/ReceberAR/ReceberAR.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("ReceberAR", controller)]
        public ActionResult ReceberAR(ReceberARProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexo = Anexo;
            viewModel = _processoAdmPostagemApp.ReceberAR(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAdmPostagemID });

            viewModel.Motivos = _motivoDevolucaoArApp.ObterMotivosSelectListItem();
            return View("~/Views/Processo/Administrativo/Postagem/ReceberAR/ReceberAR.cshtml", viewModel);
        }

        [PermissaoAcesso("InformarDevolucaoARRecebido", controller)]
        public ActionResult InformarDevolucaoARRecebido(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Anexo = null;
            var viewModel = _processoAdmPostagemApp.ObterParaInformarDevolucaoARRecebido(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id });

            return View("~/Views/Processo/Administrativo/Postagem/ReceberAR/InformarDevolucaoARRecebido.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("InformarDevolucaoARRecebido", controller)]
        public ActionResult InformarDevolucaoARRecebido(ReceberARProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexo = Anexo;
            viewModel = _processoAdmPostagemApp.InformarDevolucaoARRecebido(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return View("~/Views/Processo/Administrativo/Postagem/ReceberAR/InformarDevolucaoARRecebido.cshtml", viewModel);

            Anexo = null;
            return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAdmPostagemID });
        }

        [HttpPost, PermissaoAcesso("ReceberAR", controller)]
        public ActionResult UploadAnexoReceberAR()
        {
            var arquivos = Request.Files;
            if (arquivos != null && arquivos.Count > 0)
            {
                var arquivo = arquivos[0];
                if (arquivo != null)
                    using (var inputStream = arquivo.InputStream)
                    {
                        var memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }
                        var nomes = arquivo.FileName.Split('\\');
                        Anexo = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() };
                    }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet, PermissaoAcesso("ReceberAR", controller)]
        public JsonResult RemoverAnexo()
        {
            Anexo = null;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        private NovoAnexoViewModel Anexo
        {
            get
            {
                var anexoSessao = TempData["AnexosReceberAR"] as NovoAnexoViewModel;
                if (anexoSessao == null)
                {
                    anexoSessao = new NovoAnexoViewModel();
                    TempData["AnexosReceberAR"] = anexoSessao;
                }

                return anexoSessao;
            }
            set { TempData["AnexosReceberAR"] = value; }
        }
    }
}