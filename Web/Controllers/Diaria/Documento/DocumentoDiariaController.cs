namespace MVC.Controllers.Diaria.Solicitacao
{
    using System;
    using Application.ViewModel.Diaria.Documento;
    using Architecture;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("InformarAutorizacaoPagamento", Controller)]
        public ActionResult InformarAutorizacaoPagamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = diariaDocumentoApp.ObterParaInformarAutorizacaoParaPagamentoDiaria(id);

            if (viewModel.EhValido)
                return View("~/Views/Diaria/Documento/AutorizacaoPagamento.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("InformarAutorizacaoPagamento", Controller)]
        public ActionResult InformarAutorizacaoPagamento(AutorizacaoParaPagamentoDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = diariaDocumentoApp.InformarAutorizacaoParaPagamento(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new {id = viewModel.Codigo});

            viewModel.Usuarios = _usuarioApp.ObterUsuariosSelectListPorIds(new List<int> {viewModel.PrimeiroUsuarioID ?? 0, viewModel.SegundoUsuarioID ?? 0});
            return View("~/Views/Diaria/Documento/AutorizacaoPagamento.cshtml", viewModel);

        }

        [PermissaoAcesso("InformarEmpenho", Controller)]
        public ActionResult InformarEmpenho(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            AnexosEmpenho = null;

            var viewModel = diariaDocumentoApp.ObterParaInformarEmpenho(id);

            if (viewModel.EhValido)
                return View("~/Views/Diaria/Documento/Empenho.cshtml",viewModel);

            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("InformarEmpenho", Controller)]
        public ActionResult InformarEmpenho(EmpenhoDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexos = AnexosEmpenho;
            viewModel =diariaDocumentoApp.InformarEmpenho(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido)
            {
                viewModel.Usuarios = _usuarioApp.ObterUsuariosSelectListPorIds(viewModel.UsuarioIds);
                return View("~/Views/Diaria/Documento/Empenho.cshtml", viewModel);
            }

            AnexosEmpenho = null;

            return RedirectToAction("Visualizar", new { id  = viewModel.Codigo });
        }

        [PermissaoAcesso("InformarEmpenho", Controller)]
        public virtual JsonResult UploadAnexoEmpenho()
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
                    ArquivoID =  Guid.NewGuid()
                };

                AnexosEmpenho.Add(anexo);

                return Json(new { arquivoID = anexo.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("InformarEmpenho", Controller)]
        public virtual JsonResult RemoverAnexoEmpenho(Guid arquivoID)
        {
             var ehValido =  AnexosEmpenho.Remove(AnexosEmpenho.First(x => x.ArquivoID == arquivoID));
            
            return !ehValido ? Json(new { status = "erro", error = "Não foi possível remover!" }, JsonRequestBehavior.AllowGet) : Json(new { status = "ok" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InformarEmpenho", Controller)]
        public ActionResult DownloadEmpenhoPdfPorArquivoID(Guid arquivoID)
        {
            var anexo = AnexosEmpenho.FirstOrDefault(a => a.ArquivoID == arquivoID);
            if (anexo?.Arquivo == null) return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var ms = new MemoryStream(anexo.Arquivo);
            return File(ms.ToArray(), "application/pdf");
        }

        [PermissaoAcesso("InformarEmpenho", Controller)]
        public FileResult DownloadArquivoEmpenho(Guid arquivoID)
        {
            var anexo = AnexosEmpenho.FirstOrDefault(a => a.ArquivoID == arquivoID);
            if (anexo == null) return null;

            var fileDownloadName = anexo.NomeArquivo;
            var contentType = GetContentType(fileDownloadName);
            return contentType != null ? File(anexo.Arquivo, contentType, fileDownloadName) : File(anexo.Arquivo, anexo.NomeArquivo);
        }

        private List<NovoAnexoViewModel> AnexosEmpenho
        {
            get
            {
                var lista = Session["AnexosEmpenho"] as List<NovoAnexoViewModel>;
                if (lista == null)
                {
                    lista = new List<NovoAnexoViewModel>();
                    Session["AnexosEmpenho"] = lista;
                }

                return lista;
            }
            set { Session["AnexosEmpenho"] = value; }
        }

    }
}