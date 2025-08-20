namespace MVC.Controllers.Administracao
{
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Administracao.Area;
    using System.Linq;
    using System.Web.Mvc;
    using Application.ViewModel.Administracao.PessoaArea;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Domain.Logic.Entities.Administracao;
    using Architecture;
    public class PessoaAreaController : BaseController
    {
        private readonly PessoaAreaBusiness business;
        private const string controller = "PessoaArea";
        private readonly IAreaApplication areaApp;
        private readonly ICargoApplication cargoApp;
        public PessoaAreaController(IAreaApplication areaApp, ICargoApplication cargoApp)
        {
            this.areaApp = areaApp;
            this.cargoApp = cargoApp;
            business = new PessoaAreaBusiness();
        }

        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            var viewModel = new PesquisaPessoaAreaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            return View("~/Views/Administracao/PessoaArea/Index.cshtml", viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult PesquisarPessoa(PesquisaPessoaAreaViewModel viewModel)
        {
            viewModel.Pessoa = business.PesquisarPessoa(viewModel.CpfCnpj);
            EmiteMensagem(business.ObterMensagens());
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Administracao/PessoaArea/_ResultadoPesquisaPessoaAreaMnt.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(int pessoaID,string cpfCnpj)
        {
            var viewModel = new PessoaAreaViewModel
            {
                PessoaID = pessoaID,
                Areas = areaApp.ObterAreasQuePessoaNaoEstaVinculada(pessoaID)
            };

            return PartialView("~/Views/Administracao/PessoaArea/_PessoaAreaModal.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Associar(PessoaAreaViewModel viewModel)
        {
            if (UsuarioEstaLogado)
            {
                business.Entidade = Mapper.Map<PessoaArea>(viewModel);
                business.UsuarioLogado = UsuarioLogado;
                business.InsereOuEdita();
                if (!business.EhValido)
                    return AlertErro(business.ObterMensagens());
            }
            var viewModelPesquisa = new PesquisaPessoaAreaViewModel {Pessoa = business.ObterPessoa(viewModel.PessoaID)};
            EmiteMensagem(business.ObterMensagens(),true);
            return PartialView("~/Views/Administracao/PessoaArea/_ResultadoPesquisaPessoaAreaMnt.cshtml", viewModelPesquisa);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            business.Obter(id);
            var viewModel = Mapper.Map<PessoaAreaViewModel>(business.Entidade);
            viewModel.Areas = areaApp.ObterAreasAtivasSelectList();
            if (viewModel.AreaID.HasValue)
                viewModel.Cargos = cargoApp.ObterCargosAtivosPorAreaSelectList(viewModel.AreaID ?? 0);

            return PartialView("~/Views/Administracao/PessoaArea/_PessoaAreaModal.cshtml", viewModel);
        }


        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Visualizar(int id)
        {
            var viewModel = new PesquisaPessoaAreaViewModel { Pessoa = business.ObterPessoa(id)};
            return View("~/Views/Administracao/PessoaArea/Visualizar.cshtml", viewModel);
        }


        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Estrutura()
        {
            var areas = new AreaBusiness().ObterTodasAtivas().ToList();
            return View("~/Views/Administracao/PessoaArea/Estrutura.cshtml", areas);
        }


        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterCargos(int areaID)
        {
            var cargos = business.ObterCargos(areaID);
            if (cargos != null && cargos.Any())
                return Json(new SelectList(cargos, "CargoID", "Nome"), JsonRequestBehavior.AllowGet);

            return Json(Enumerable.Empty<SelectListItem>(), JsonRequestBehavior.AllowGet);
        }


    }
}