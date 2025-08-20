namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Diaria.DevolucaoValor;
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using System;
    using System.IO;
    using System.Linq;
    using System.Web.Helpers;
    using System.Web.Mvc;
    using Application.ViewModel.Relatorios;
    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("RealizarDevolucaoValor", Controller)]
        public ActionResult RealizarDevolucaoValor(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _devolucaoValorApp.ObterParaRealizarDevolucaoValor(id);
            if (viewModel.EhValido)
            {
                AnexoComprovantePagamento = null;
                return View("~/Views/Diaria/DevolucaoValor/Realizar.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Devolução_De_Valor });
        }

        [HttpPost, PermissaoAcesso("RealizarDevolucaoValor", Controller)]
        public ActionResult RealizarDevolucaoValor(RealizarDevolucaoValorDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.ComprovantePagamento = AnexoComprovantePagamento;
            viewModel = _devolucaoValorApp.RealizarDevolucaoValor(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Diaria/DevolucaoValor/Realizar.cshtml", viewModel);

            AnexoComprovantePagamento = null;
            return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id = viewModel.Codigo, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Devolução_De_Valor });
        }

        [PermissaoAcesso("RealizarDevolucaoValor", Controller)]
        public virtual JsonResult UploadAnexoComprovantePagamento()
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
                AnexoComprovantePagamento = new NovoAnexoViewModel
                {
                    NomeArquivo = nomes.Last(),
                    Arquivo = stream.ToArray(),
                    ArquivoID = Guid.NewGuid()
                };
                return Json(new { arquivoID = AnexoComprovantePagamento.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("RealizarDevolucaoValor", Controller)]
        public JsonResult RemoverAnexoComprovantePagamento()
        {
            AnexoComprovantePagamento = null;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("RealizarDevolucaoValor", Controller)]
        public ActionResult ImagemOuPdfComprovantePagamentoPorArquivoID()
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao,Url.Action("ImprimirImagemOuPdfComprovantePagamentoPorArquivo")));
        }


        [PermissaoAcesso("RealizarDevolucaoValor", Controller)]
        public ActionResult ImprimirImagemOuPdfComprovantePagamentoPorArquivo()
        {
            if (AnexoComprovantePagamento?.Arquivo == null)
                return ObterImagemInexistente();

            if (AnexoComprovantePagamento.EhPdf)
            {
                var ms = new MemoryStream(AnexoComprovantePagamento.Arquivo);
                return File(ms.ToArray(), "application/pdf");
            }

            if (AnexoComprovantePagamento.ObterTipoExtensaoDocumento() == ETipoExtensaoDocumento.IMAGEM)
            {
                var wi = new WebImage(AnexoComprovantePagamento.Arquivo);
                return File(wi.GetBytes(), wi.ImageFormat);
            }

            return ObterImagemInexistente();
        }

        [PermissaoAcesso("RealizarDevolucaoValor", Controller)]
        public FileResult DownloadArquivoComprovantePagamento()
        {
            if (AnexoComprovantePagamento == null) return null;

            var fileDownloadName = AnexoComprovantePagamento.NomeArquivo;
            var contentType = GetContentType(fileDownloadName);
            return contentType != null ? File(AnexoComprovantePagamento.Arquivo, contentType, fileDownloadName) : File(AnexoComprovantePagamento.Arquivo, AnexoComprovantePagamento.NomeArquivo);
        }

        private NovoAnexoViewModel AnexoComprovantePagamento
        {
            get
            {
                var anx = Session["AnexoRealizarDevolucaoValor"];
                return (anx != null ? (NovoAnexoViewModel)Session["AnexoRealizarDevolucaoValor"] : null);
            }
            set { Session["AnexoRealizarDevolucaoValor"] = value; }
        }
    }
}