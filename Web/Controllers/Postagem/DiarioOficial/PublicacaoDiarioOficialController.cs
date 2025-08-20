namespace MVC.Controllers.Postagem.DiarioOficial
{

    using Application.Interfaces.Modules.Fiscalizacao.AutoInfracao;
    using Application.Interfaces.Modules.Postagem.DiarioOficial;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Postagem.DiarioOficial;
    using MVC.Architecture;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    public partial class PublicacaoDiarioOficialController : BaseController 
    {

        private const string controller = "PublicacaoDiarioOficial";
        private readonly IConsultaPublicacaoDiarioOficialApplication consultaApp;
        private readonly IPublicacaoDiarioOficialApplication app;
        private readonly IConsultaAutoInfracaoParaPublicarDiarioOficiailApplication consultaAIApp;

        public PublicacaoDiarioOficialController(IPublicacaoDiarioOficialApplication app, IConsultaPublicacaoDiarioOficialApplication consultaApp, IConsultaAutoInfracaoParaPublicarDiarioOficiailApplication consultaAIApp)
        {
            this.app = app;
            this.consultaApp = consultaApp;
            this.consultaAIApp = consultaAIApp;
        }

        [HttpGet, PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            
            var viewModel = app.ObterParaVisualizar(id);

            if(viewModel == null) return RedirectToAction("Index");

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return View("~/Views/Postagem/DiarioOficial/Visualizar/Visualizar.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            Anexo = null;           
            return View("~/Views/Postagem/DiarioOficial/Inserir.cshtml", new InserirPublicacaoDiarioOficialViewModel());
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(InserirPublicacaoDiarioOficialViewModel viewModel)
        {

            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel.Anexo = Anexo;
            app.Inserir(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new {id = viewModel.Id});           

            return View("~/Views/Postagem/DiarioOficial/Inserir.cshtml", viewModel);
        }


        [HttpGet, PermissaoAcesso("VincularAutoInfracao", controller)]
        public ActionResult VincularAutoInfracao(int id)
        {
            var viewModel = app.ObterParaVincularAI(id);
            if(viewModel.EhValido)
            return View("~/Views/Postagem/DiarioOficial/AI/VincularAutoInfracao.cshtml", viewModel);


            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("VincularAutoInfracao", controller)]
        public ActionResult VincularAutoInfracao(VincularAIPublicacaoDiarioOficialViewModel viewModel)
        {

            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();
            
            viewModel =  app.VincularAutoInfracao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            PesquisaAutoInfracao(viewModel);

            return PartialView("~/Views/Postagem/DiarioOficial/AI/_ResultadoPesquisaAutos.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("VincularAutoInfracao", controller)]
        public ActionResult ConsultaAutoInfracao(VincularAIPublicacaoDiarioOficialViewModel viewModel) 
        {
            PesquisaAutoInfracao(viewModel);

            return PartialView("~/Views/Postagem/DiarioOficial/AI/_ResultadoPesquisaAutos.cshtml", viewModel);
        }

        private void PesquisaAutoInfracao(VincularAIPublicacaoDiarioOficialViewModel viewModel) 
        {
            viewModel = consultaAIApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("AutoInfracao"));
        }


        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult Upload()
        {
            var arquivo = Request.Files[0];
            var anxs = Anexo;
            if (arquivo != null && arquivo.ContentLength > 0)
            {
                using (var inputStream = arquivo.InputStream)
                {
                    var memoryStream = inputStream as MemoryStream;
                    if (memoryStream == null)
                    {
                        memoryStream = new MemoryStream();
                        inputStream.CopyTo(memoryStream);
                    }
                    var nomes = arquivo.FileName.Split('\\');
                    anxs = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() };
                }
            }

            Anexo = anxs;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult RemoverAnexo()
        {          

            Anexo = null;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        private NovoAnexoViewModel Anexo
        {
            get
            {
                var anx = TempData["AnexoPublicacao"];
                return (NovoAnexoViewModel)(anx != null ? TempData["AnexoPublicacao"] : new NovoAnexoViewModel());
            }
            set { TempData["AnexoPublicacao"] = value; }
        }


    }
}

