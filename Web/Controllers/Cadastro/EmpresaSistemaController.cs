namespace MVC.Controllers.Cadastro
{
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.ViewModel.Anuidade.Empresa;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.ViewModel.Cadastro.EmpresaSistema;
    using Application.ViewModel.Cadastro.EmpresaSistema.Visualizar;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro.EmpresaSistema;
    using Business.Logic.Galera;
    using Business.Logic.Galera.Financeiro;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using static System.DateTime;

    public class EmpresaSistemaController : BaseController
    {
        private const string Controller = "EmpresaSistema";
        private readonly EmpresaSistemaBusiness _business;
        private readonly AnuidadeEmpresaGaleraBusiness _anuidadeEmpresaGaleraBusiness;
        private readonly EmpresaGaleraBusiness _empresaGaleraBusiness;
        private readonly IAnuidadeEmpresaApplication _anuidadeEmpresaApplication;
        private readonly IEmpresaSistemaApplication _empresaSistemaApp;

        public EmpresaSistemaController(IAnuidadeEmpresaApplication anuidadeEmpresaApplication, IEmpresaSistemaApplication empresaSistemaApp)
        {
            _anuidadeEmpresaApplication = anuidadeEmpresaApplication;
            _empresaSistemaApp = empresaSistemaApp;
            _business = new EmpresaSistemaBusiness();
            _anuidadeEmpresaGaleraBusiness = new AnuidadeEmpresaGaleraBusiness();
            _empresaGaleraBusiness = new EmpresaGaleraBusiness();
        }

        [HttpGet, PermissaoAcesso("Index", Controller)]
        public ActionResult Index()
        {
            return View("~/Views/Cadastro/EmpresaSistema/Index.cshtml", new PesquisaEmpresaSistemaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller) });
        }

        [LogAcesso]
        [HttpGet, PermissaoAcesso("Index", Controller)]
        public ActionResult PesquisaEmpresa(PesquisaEmpresaSistemaViewModel viewModel)
        {
            _business.PaginaAtual = viewModel.PaginaAtual;
            _business.Entidade = Mapper.Map<EmpresaSistema>(viewModel);
            _business.ConsultarPaginacao();
            viewModel.QtdItens = _business.QtdtItens;
            viewModel.QtdPaginas = _business.QtdPaginas;
            viewModel.Empresas = _business.Empresas;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return PartialView("~/Views/Cadastro/EmpresaSistema/_ResultadoPesquisa.cshtml", viewModel);
        }

        [LogAcesso]
        [PermissaoAcesso("Visualizar", Controller)]
        public ActionResult Visualizar(int id)
        {
            var viewModel = CarregarVisualizarEmpresa( _empresaSistemaApp.ObterParaVisualizar(id));

            if (viewModel == null) return RedirectToAction("Index");

            return View("~/Views/Cadastro/EmpresaSistema/Visualizar/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult Inserir()
        {
            return View("~/Views/Cadastro/EmpresaSistema/Inserir.cshtml");
        }

        [PermissaoAcesso("Inserir", Controller)]
        public PartialViewResult ObterProcesso(string cnpj)
        {
            var viewModel = new NovaEmpresaSistemaViewModel { Processo = _business.ObterProcessoParaRegistro(cnpj.RemoveMascara()) };

            AdicionarMensagens(_business.ObterMensagens());
            EmiteMensagem(true);
            return PartialView("~/Views/Cadastro/EmpresaSistema/_Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", Controller)]
        public ActionResult Inserir(NovaEmpresaSistemaViewModel viewModel)
        {
            if (UsuarioEstaLogado)
            {
                _business.Entidade = Mapper.Map<EmpresaSistema>(viewModel);
                _business.UsuarioLogado = UsuarioLogado;
                _business.Inserir();
                if (_business.EhValido)
                    return RedirectToAction("Index");
            }
            viewModel.Processo = _business.ObterProcessoParaRegistro(viewModel.CpfCnpj);
            EmiteMensagem(_business.ObterMensagens());
            return View("~/Views/Cadastro/EmpresaSistema/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("BaixarAnuidade", Controller)]
        public ActionResult BaixarAnuidade(BaixaAnuidadeParcelaEmpresaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _anuidadeEmpresaApplication.BaixarManual(viewModel, UsuarioLogado);
            if (!_anuidadeEmpresaApplication.Entidade.EhValido) return AlertErro(_anuidadeEmpresaApplication.Entidade.ObterMensagens());

            EmiteMensagem(_anuidadeEmpresaApplication.Entidade.ObterMensagens(), true);

            var empresaViewModel = new VisualizarEmpresaSistemaViewModel
            {
                AnuidadesCrea = _anuidadeEmpresaApplication.ObterAnuidadesAtivaPorEmpresaIDParaVisualizacao(viewModel.EmpresaSistemaID).ToList(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller)
            };

            return PartialView("~/Views/Cadastro/EmpresaSistema/Visualizar/Anuidade/_AnuidadesECrea.cshtml", empresaViewModel);
        }

        [AllowAnonymous]
        public JsonResult Select2QueryEmpresasSistema(Select2Query param)
        {
            return Json(_empresaSistemaApp.ObterPorNomeOuCnpjOuNumeroRegistroOuNumeroVistoSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("AtualizarAnuidadeBaixadaAutomatica", Controller)]
        public ActionResult AtualizarAnuidadeBaixadaAutomatica(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _anuidadeEmpresaApplication.AtualizarAnuidadeParcelaBaixadaAutomatica(id, UsuarioLogado);
            
            EmiteMensagem(_anuidadeEmpresaApplication.Entidade.ObterMensagens());

            var vm = CarregarVisualizarEmpresa(_empresaSistemaApp.ObterParaVisualizar(id));

            if (vm == null) return RedirectToAction("Index");

            return PartialView("~/Views/Cadastro/EmpresaSistema/Visualizar/Anuidade/_AnuidadesECrea.cshtml", vm);
        }

        private VisualizarEmpresaSistemaViewModel CarregarVisualizarEmpresa(VisualizarEmpresaSistemaViewModel viewModel)
        {
            if (viewModel == null) return null;

            try
            {
                //viewModel.AnuidadesSistemaLegado = _anuidadeEmpresaGaleraBusiness.ObterAnuidades(viewModel.CpfCnpj);

                if (viewModel.AnuidadesSistemaLegado != null && viewModel.AnuidadesSistemaLegado.Count > 0 && viewModel.AnuidadesSistemaLegado.All(a => a.ExercicioAnuidade != Now.Year))
                {
                    _anuidadeEmpresaGaleraBusiness.Exercicio = Now.Year;
                    _anuidadeEmpresaGaleraBusiness.Empresa = _empresaGaleraBusiness.ObterPorCnpj(viewModel.CpfCnpj);

                    if (_anuidadeEmpresaGaleraBusiness.Empresa != null)
                    {
                        _anuidadeEmpresaGaleraBusiness.BuscarParcelamento();
                        if (!_anuidadeEmpresaGaleraBusiness.ExisteBoletos)
                        {
                            _anuidadeEmpresaGaleraBusiness.Exercicio--;
                            if (!_anuidadeEmpresaGaleraBusiness.VerificarAnuidade()) _anuidadeEmpresaGaleraBusiness.BuscarParcelamento();
                        }

                        if (_anuidadeEmpresaGaleraBusiness.ExisteBoletos)
                            viewModel.ParcelamentosSistemaLegado = _anuidadeEmpresaGaleraBusiness.Boletos;
                    }
                }

                const string controllerDividaativaAdm = "DividaAtivaAdministrativa";
                const string controllerDividaativaExec = "DividaAtivaExecutiva";

                viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
                viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(controllerDividaativaAdm));
                viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(controllerDividaativaExec));
                return viewModel;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }
    }
}