namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Diaria.Solicitacao.Passo;
    using Architecture;
    using System;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo4(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.ObterParaAlterarComplemento(id);
            if (!viewModel.EhValido) return RedirecionarParaIndex();

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return View("~/Views/Diaria/Solicitacao/Passo/Complemento.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo4(Passo4ComplementoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaSolicitacaoApp.InformarComplemento(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Passo5", new { id = viewModel.DiariaSolicitacaoID });

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return View("~/Views/Diaria/Solicitacao/Passo/Complemento.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", Controller)]
        public virtual JsonResult UploadAnexoPasso4(int diariaSolicitacaoID)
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
                var anexo = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = stream.ToArray() };
                var viewModel = new Passo4ComplementoViewModel { DiariaSolicitacaoID = diariaSolicitacaoID };
                anexo = _diariaSolicitacaoApp.AdicionarAnexoComplemento(viewModel, anexo, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

                return viewModel.EhValido ?
                    Json(new { arquivoID = anexo.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet) :
                    Json(new { status = "erro", error = viewModel.ObterMensagensPorExtenso() }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("Inserir", Controller)]
        public virtual JsonResult MarcarAnexoPasso4ParaSerCancelado(int diariaSolicitacaoID, Guid arquivoID)
        {
            if (!UsuarioEstaLogado) return Json(new { status = "erro", error = "Usuário não está logado!" }, JsonRequestBehavior.AllowGet);

            var viewModel = _diariaSolicitacaoApp.MarcarAnexoParaSerCancelado(diariaSolicitacaoID, arquivoID, UsuarioLogado);

            return viewModel.EhValido ?
                Json(new { status = "ok" }, JsonRequestBehavior.AllowGet) :
                Json(new { status = "erro", error = viewModel.ObterMensagensPorExtenso() }, JsonRequestBehavior.AllowGet);
        }
    }
}