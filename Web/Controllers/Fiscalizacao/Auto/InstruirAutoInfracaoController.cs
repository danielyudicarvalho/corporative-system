namespace MVC.Controllers.Fiscalizacao.Auto
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Fiscalizacao.Auto;
    using Architecture;
    using System.Web.Mvc;
    using Application.ViewModel.Relatorios;
    public partial class AutoInfracaoController
    {
        [HttpPost]
        [PermissaoAcesso("Instruir", controller)]
        public ActionResult Instruir(InstrucaoAtuoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexos = AnexosInstruir;
            viewModel = _autoInfracaoApp.Instruir(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            AnexosInstruir = new List<NovoAnexoViewModel>();
            EmiteMensagem(viewModel.ObterMensagens(), true);

            var viewModelVisualizar = _autoInfracaoApp.ObterPorID(viewModel.AutoInfracaoID);
            viewModelVisualizar.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Fiscalizacao/Auto/Visualizar/_AbaInstrucao.cshtml", viewModelVisualizar);
        }
        [HttpGet]
        [PermissaoAcesso("CancelarInstrucao", controller)]
        public ActionResult CancelarInstrucao(int id, int autoInfracaoInstrucaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _autoInfracaoApp.CancelarInstrucao(id, autoInfracaoInstrucaoID, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Fiscalizacao/Auto/Visualizar/_AbaInstrucao.cshtml", viewModel);
        }

        [PermissaoAcesso("Instruir", controller)]
        public virtual JsonResult UploadAnexoInstruir()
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
                AnexosInstruir.Add(anexo);
                return Json(new { arquivoID = anexo.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("Instruir", controller)]
        public JsonResult RemoverAnexoInstruir(Guid id)
        {
            AnexosInstruir.Remove(AnexosInstruir.FirstOrDefault(a => a.ArquivoID == id));
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Instruir", controller)]
        public JsonResult InicializarAnexoInstruir()
        {
            AnexosInstruir = new List<NovoAnexoViewModel>();
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }


        [PermissaoAcesso("ImprimirInstrucao", controller)]
        public ActionResult ImprimirInstrucao(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirInstrucaoPdf", new { id })));
        }

        [PermissaoAcesso("ImprimirInstrucao", controller)]
        public ActionResult ImprimirInstrucaoPdf(int id)
        {
            return new EmitirRelatorio(_autoInfracaoApp.EmitirRelatorioInstrucaoAutoInfracao(id));
        }
        private List<NovoAnexoViewModel> AnexosInstruir
        {
            get
            {
                var lista = Session["AnexosInstruir"] as List<NovoAnexoViewModel>;
                if (lista == null)
                {
                    lista = new List<NovoAnexoViewModel>();
                    Session["AnexosInstruir"] = lista;
                }

                return lista;
            }
            set { Session["AnexosInstruir"] = value; }
        }
    }
}