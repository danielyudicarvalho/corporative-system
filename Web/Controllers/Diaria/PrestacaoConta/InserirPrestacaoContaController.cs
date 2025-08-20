namespace MVC.Controllers.Diaria.PrestacaoConta
{
    using Application.ViewModel.Diaria.PrestacaoConta;
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaPrestacaoContaController 
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            AnexosRelatorio = null;

            var viewModel = _prestacaoContaApp.ObterParaInserirPrestacaoConta(id);
            if (viewModel.EhValido) return View("~/Views/Diaria/PrestacaoConta/Inserir/Inserir.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Prestação_de_Contas });
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(InserirDiariaPrestacaoContaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.InformarAnexoDaSessao(AnexosRelatorio);
            viewModel = _prestacaoContaApp.Inserir(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id = viewModel.Id, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Prestação_de_Contas });

            return View("~/Views/Diaria/PrestacaoConta/Inserir/Inserir.cshtml", viewModel); 
        }

        [PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult UploadAnexoRelatorio(int id)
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
                var anexo = new AnexoPrestacaoContaViewModel
                {
                    DiariaSolicitacaoRoteiroID = id,
                    NomeArquivo = nomes.Last(),
                    Arquivo = stream.ToArray(),
                    ArquivoID = Guid.NewGuid()
                };
                var viewModel = new InserirDiariaPrestacaoContaViewModel { AnexosPrestacao = AnexosRelatorio }; 
                viewModel.AdicionarAnexo(anexo);

                return Json(new { arquivoID = anexo.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult RemoverAnexoRelatorio(Guid arquivoID)
        {
            var viewModel = new InserirDiariaPrestacaoContaViewModel {AnexosPrestacao = AnexosRelatorio}; 
            viewModel.RemoverAnexo(arquivoID);
            return !viewModel.EhValido ? Json(new { status = "erro", error = viewModel.ObterMensagensPorExtenso() }, JsonRequestBehavior.AllowGet) : Json(new { status = "ok" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public FileResult DownloadRelatorio(Guid arquivoID)
        {
            var anexo = AnexosRelatorio.FirstOrDefault(a => a.ArquivoID == arquivoID);
            if (anexo == null) return null;

            var fileDownloadName = anexo.NomeArquivo;
            var contentType = GetContentType(fileDownloadName);
            return contentType != null ? File(anexo.Arquivo, contentType, fileDownloadName) : File(anexo.Arquivo, anexo.NomeArquivo);
        }

        private List<AnexoPrestacaoContaViewModel> AnexosRelatorio
        {
            get
            {
                var lista = Session["AnexosRelatorioPrestacaoContas"] as List<AnexoPrestacaoContaViewModel>;
                if (lista == null)
                {
                    lista = new List<AnexoPrestacaoContaViewModel>();
                    Session["AnexosRelatorioPrestacaoContas"] = lista;
                }

                return lista;
            }
            set { Session["AnexosRelatorioPrestacaoContas"] = value; }
        }
    }
}