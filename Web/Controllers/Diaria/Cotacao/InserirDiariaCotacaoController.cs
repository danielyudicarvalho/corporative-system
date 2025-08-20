namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Diaria.Cotacao;
    using Architecture;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("InserirCotacaoPassagem", Controller)]
        public ActionResult InserirCotacaoPassagem(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            AnexosCotacao = null;
            var viewModel = _cotacaoPassagemApp.ObterParaCotarPassagens(id);
            EmiteMensagem(viewModel.ObterMensagens());

            return View("~/Views/Diaria/Cotacao/InserirCotacao.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("InserirCotacaoPassagem", Controller)]
        public ActionResult InserirCotacaoPassagem(NovaCotacaoDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            viewModel.Anexos = AnexosCotacao;
            viewModel = _cotacaoPassagemApp.InserirCotacao(viewModel,WebConfig.NomeDoBancoArquivoAtivo,UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
                return RedirectToAction("VisualizarCotacao", new {id = viewModel.Id});

            viewModel.RoteirosAtivos = _cotacaoPassagemApp.ObterParaCotarPassagens(viewModel.Id)?.RoteirosAtivos;

            return View("~/Views/Diaria/Cotacao/InserirCotacao.cshtml", viewModel);
        }

        [PermissaoAcesso("InserirCotacaoPassagem", Controller)]
        public virtual JsonResult UploadAnexoCotacao()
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
                var anexo = new NovoAnexoViewModel()
                {
                    NomeArquivo = nomes.Last(),
                    Arquivo = stream.ToArray(),
                    ArquivoID = Guid.NewGuid()
                };
               AnexosCotacao.Add(anexo);

               return Json(new { arquivoID = anexo.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }


        [PermissaoAcesso("InserirCotacaoPassagem", Controller)]
        public virtual JsonResult RemoverAnexoCotacao(Guid arquivoID)
        {
            AnexosCotacao.Remove(AnexosCotacao.FirstOrDefault(a => a.ArquivoID == arquivoID));
            
            return Json(new { status = "ok" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InserirCotacaoPassagem", Controller)]
        public FileResult DownloadCotacao(Guid arquivoID)
        {
            var anexo = AnexosCotacao.FirstOrDefault(a => a.ArquivoID == arquivoID);
            if (anexo == null) return null;

            var fileDownloadName = anexo.NomeArquivo;
            var contentType = GetContentType(fileDownloadName);
            return contentType != null ? File(anexo.Arquivo, contentType, fileDownloadName) : File(anexo.Arquivo, anexo.NomeArquivo);
        }

        private List<NovoAnexoViewModel> AnexosCotacao
        {
            get
            {
                var lista = Session["AnexosCotacaoPassagens"] as List<NovoAnexoViewModel>;
                if (lista == null)
                {
                    lista = new List<NovoAnexoViewModel>();
                    Session["AnexosCotacaoPassagens"] = lista;
                }

                return lista;
            }
            set { Session["AnexosCotacaoPassagens"] = value; }
        }

    }
}