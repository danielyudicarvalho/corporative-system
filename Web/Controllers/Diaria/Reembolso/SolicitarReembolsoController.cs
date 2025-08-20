using Application.ViewModel.Relatorios;

namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Diaria.Reembolso;
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("SolicitarReembolso", Controller)]
        public ActionResult SolicitarReembolso(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            AnexosReembolso = null;
            var viewModel = _reembolsoApp.ObterParaSolicitarReembolso(id);
            if (viewModel.EhValido) return View("~/Views/Diaria/Reembolso/Solicitar.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Reembolso });
        }

        [HttpPost, PermissaoAcesso("SolicitarReembolso", Controller)]
        public ActionResult SolicitarReembolso(SolicitarReembolsoDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexos = AnexosReembolso;
            viewModel = _reembolsoApp.SolicitarReembolso(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Diaria/Reembolso/Solicitar.cshtml", viewModel);

            AnexosReembolso = null;
            return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id = viewModel.Codigo, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Reembolso });
        }

        [PermissaoAcesso("SolicitarReembolso", Controller)]
        public virtual JsonResult UploadAnexoReembolso()
        {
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
                var anexo = new NovoAnexoViewModel
                {
                    NomeArquivo = nomes.Last(),
                    Arquivo = stream.ToArray(),
                    ArquivoID = Guid.NewGuid()
                };
                AnexosReembolso.Add(anexo);
                return Json(new { arquivoID = anexo.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("SolicitarReembolso", Controller)]
        public JsonResult RemoverAnexoReembolso(Guid id)
        {
            AnexosReembolso.Remove(AnexosReembolso.FirstOrDefault(a => a.ArquivoID == id));
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("SolicitarReembolso", Controller)]
        public ActionResult PdfReembolsoPorArquivoID(Guid id)
        {
            return PartialView("_Imprimir",new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao,Url.Action("ImprimirPdfReembolsoPorArquivoID", new{id})));
        }

        [PermissaoAcesso("SolicitarReembolso", Controller)]
        public ActionResult ImprimirPdfReembolsoPorArquivoID(Guid id)
        {
            var anexo = AnexosReembolso.FirstOrDefault(z => z.ArquivoID == id);
            if (anexo?.Arquivo == null || !anexo.EhPdf)
                return ObterImagemInexistente();

            return File(new MemoryStream(anexo.Arquivo).ToArray(), "application/pdf");
        }

        [PermissaoAcesso("SolicitarReembolso", Controller)]
        public FileResult DownloadArquivoReembolso(Guid id)
        {
            var anexo = AnexosReembolso.FirstOrDefault(z => z.ArquivoID == id);
            if (anexo == null) return null;

            var fileDownloadName = anexo.NomeArquivo;
            var contentType = GetContentType(fileDownloadName);
            return contentType != null ? File(anexo.Arquivo, contentType, fileDownloadName) : File(anexo.Arquivo, anexo.NomeArquivo);
        }

        private List<NovoAnexoViewModel> AnexosReembolso
        {
            get
            {
                var lista = Session["AnexosSolicitarReembolso"] as List<NovoAnexoViewModel>;
                if (lista == null)
                {
                    lista = new List<NovoAnexoViewModel>();
                    Session["AnexosSolicitarReembolso"] = lista;
                }

                return lista;
            }
            set { Session["AnexosSolicitarReembolso"] = value; }
        }
    }
}