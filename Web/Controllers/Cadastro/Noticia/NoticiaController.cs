using System.IO;
using System.Linq;
using System.Web.Mvc;
using Application.Interfaces.Modules.Cadastro.Noticia;
using Application.ViewModel.Cadastro.Arquivo.Anexo;
using Application.ViewModel.Cadastro.Noticia;
using MVC.Architecture;

namespace MVC.Controllers.Cadastro.Noticia
{
    public class NoticiaController : BaseController
    {
        private const string controller = "Noticia";
        private readonly IConsultaNoticiaApplication consultaApp;
        private readonly INoticiaApplication noticiaApp;

        public NoticiaController(IConsultaNoticiaApplication consultaApp, INoticiaApplication noticiaApp)
        {
            this.consultaApp = consultaApp;
            this.noticiaApp = noticiaApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Noticia/Index.cshtml", new ConsultaNoticiaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaNoticiaPaginacao(ConsultaNoticiaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);

            return PartialView("~/Views/Cadastro/Noticia/_ResultadoPaginacao.cshtml", viewModel);
        }


        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            anexo = null;

            return View("~/Views/Cadastro/Noticia/Inserir.cshtml", new NoticiaViewModel());
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        [ValidateInput(false)]
        public ActionResult Inserir(NoticiaViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                viewModel.Anexo = anexo;
                noticiaApp.Inserir(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
                EmiteMensagem(noticiaApp.Entidade.ObterMensagens());
                if (noticiaApp.Entidade.EhValido)
                    return RedirectToAction("Index");

            }

            return View("~/Views/Cadastro/Noticia/Inserir.cshtml", viewModel);
        }


        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            anexo = null;

            var viewModel = consultaApp.ObterPorID(id);

            if (viewModel == null || viewModel.NoticiaID == 0) return RedirectToAction("Index");

            return View("~/Views/Cadastro/Noticia/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        [ValidateInput(false)]
        public ActionResult Editar(NoticiaViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                viewModel.Anexo = anexo;
                noticiaApp.Atualizar(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
                EmiteMensagem(noticiaApp.Entidade.ObterMensagens());
                if (noticiaApp.Entidade.EhValido)
                    return RedirectToAction("Index");

            }

            return View("~/Views/Cadastro/Noticia/Inserir.cshtml", viewModel);
        }



        [HttpPost]
        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, ConsultaNoticiaViewModel viewModel)
        {
            noticiaApp.Cancelar(id, UsuarioLogado);
            EmiteMensagem(noticiaApp.Entidade.ObterMensagens());

            Consulta(ref viewModel);

            return PartialView("~/Views/Cadastro/Noticia/_ResultadoPaginacao.cshtml", viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = noticiaApp.ObterNoticiaParaAtivar(id);

            if (viewModel == null) return RedirectToAction("Index");

            return View("~/Views/Cadastro/Noticia/Ativar.cshtml", viewModel);
        }


        [HttpPost]
        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(AtivarNoticiaViewModel viewModel)
        {
            noticiaApp.Ativar(viewModel, UsuarioLogado);
            EmiteMensagem(noticiaApp.Entidade.ObterMensagens());
            if (noticiaApp.Entidade.EhValido)
                return RedirectToAction("Index");

            return View("~/Views/Cadastro/Noticia/Ativar.cshtml", viewModel);
        }


        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = consultaApp.ObterPorID(id);

            if (viewModel == null || viewModel.NoticiaID == 0) return RedirectToAction("Index");

            return View("~/Views/Cadastro/Noticia/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("Leitura", controller)]
        public ActionResult Leitura(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = noticiaApp.ObterERegistrarLeitura(id, UsuarioLogado);
            if (viewModel == null || viewModel.NoticiaID == 0) return RedirectToAction("Index", "Home");

            return View("~/Views/Cadastro/Noticia/VisualizarHome.cshtml", viewModel);
        }


        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult Upload()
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
                        anexo = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() };
                    }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        private void Consulta(ref ConsultaNoticiaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }


        private NovoAnexoViewModel anexo
        {
            get
            {
                var anx = TempData["AnexoNoticia"];
                return (anx != null ? (NovoAnexoViewModel)TempData["AnexoNoticia"] : null);
            }
            set { TempData["AnexoNoticia"] = value; }
        }
    }
}