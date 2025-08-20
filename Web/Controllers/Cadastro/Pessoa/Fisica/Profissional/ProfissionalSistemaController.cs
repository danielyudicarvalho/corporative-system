namespace MVC.Controllers.Cadastro.Pessoa.Fisica.Profissional
{
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.RenovacaoTerco;
    using Application.ViewModel.Cadastro.ProfissionalSistema;
    using Application.ViewModel.Cadastro.ProfissionalSistema.Manutencao;
    using Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Autenticacao;
    using Business.Logic.Cadastro;
    using Business.Logic.Cadastro.ProfissionalSistema;
    using Business.Logic.DepartamentoAssessoriaTecnica.Processo;
    using Business.Logic.Galera;
    using Business.Logic.Galera.Financeiro;
    using Commons.Log;
    using Commons.Util;
    using ConsultaRnpService;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Newtonsoft.Json;
    using System;
    using System.Configuration;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;
    using System.Web.Mvc;
    using static System.DateTime;

    public partial class ProfissionalSistemaController : ConsultaRnpController
    {
        private const string Controller = "ProfissionalSistema";

        private readonly ProfissionalSistemaBusiness _business;
        private readonly AnuidadeProfissionalGaleraBusiness _anuidadeProfissionalGaleraBusiness;
        private readonly ProfissionalGaleraBusiness _profissionalGaleraBusiness;
        private readonly ProcessoBusiness _processoBusiness;
        private readonly IAnuidadeProfissionalApplication _anuidadeProfissionalApplication;
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;
        private readonly IConfiguracaoSistemaApplication _configuracaoSistemaApp;
        private readonly IMunicipioApplication _municipioApp;
        private readonly IConsultaProfissionalSistemaApplication _consultaProfissionalSistemaApp;
        private readonly ICalendarioRenovacaoTercoApplication calendarioRenovacaoTercoApp;

        public ProfissionalSistemaController(IAnuidadeProfissionalApplication anuidadeProfissionalApplication, IProfissionalSistemaApplication profissionalSistemaApp,
            IConfiguracaoSistemaApplication configuracaoSistemaApp, IMunicipioApplication municipioApp, IConsultaProfissionalSistemaApplication consultaProfissionalSistemaApp, ICalendarioRenovacaoTercoApplication calendarioRenovacaoTercoApp)
        {
            _anuidadeProfissionalApplication = anuidadeProfissionalApplication;
            _profissionalSistemaApp = profissionalSistemaApp;
            _configuracaoSistemaApp = configuracaoSistemaApp;
            _municipioApp = municipioApp;
            _consultaProfissionalSistemaApp = consultaProfissionalSistemaApp;

            _business = new ProfissionalSistemaBusiness();
            _anuidadeProfissionalGaleraBusiness = new AnuidadeProfissionalGaleraBusiness();
            _profissionalGaleraBusiness = new ProfissionalGaleraBusiness();
            _processoBusiness = new ProcessoBusiness();
            this.calendarioRenovacaoTercoApp = calendarioRenovacaoTercoApp;
        }

        [PermissaoAcesso("Index", Controller)]
        public JsonResult ObterTitulos(string nome)
        {
            var retorno = Enumerable.Empty<Select2>();
            if (!string.IsNullOrWhiteSpace(nome)) retorno = new TituloProfissionalBusiness().ObterTitulosPorNome(nome).ToList().Select(p => new Select2 { id = p.TituloProfissionalID, text = p.TituloMasculino });

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Visualizar", Controller)]
        [LogAcesso]
        public ActionResult Visualizar(int id, EAbaVisualizarProfissionalSistema? aba)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = CarregarVisualizarProfissional(id);
            if (vm == null) return RedirectToAction("Index");

            vm.AbaAtual = aba;
            return View("~/Views/Cadastro/ProfissionalSistema/Visualizar/Visualizar.cshtml", vm);
        }


        //[PermissaoAcesso("Visualizar", Controller)]
        //[LogAcesso]
        //public ActionResult VisualizarRenovacoesDoTerco(int id, EAbaVisualizarProfissionalSistema? aba)
        //{
        //    if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");          


            
        //    return PartialView("~/Views/Cadastro/ProfissionalSistema/Visualizar/_RenovacaoTerco.cshtml", vm);
        //}



        [HttpGet, PermissaoAcesso("AtualizarRNP", Controller)]
        public JsonResult AtualizarRNP(int id, string cpf)
        {
            var retornoWS = ObterRnp(cpf);
            if (!retornoWS.EhValido) return Json(new { mensagem = retornoWS.Mensagem, situacao = false }, JsonRequestBehavior.AllowGet);

            _profissionalSistemaApp.InformarRNP(id, retornoWS.Rnp, UsuarioLogado);
            return Json(new { mensagem = _profissionalSistemaApp.Entidade.ObterMensagensPorExtenso(), situacao = _profissionalSistemaApp.Entidade.EhValido }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/ProfissionalSistema/Inserir.cshtml");
        }

        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult ObterProcesso(string cpf)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processo = _processoBusiness.ObterProcessoRegistroVistoPF(cpf.RemoveMascara());
            if (!_processoBusiness.EhValido)
            {
                EmiteMensagem(_processoBusiness.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = new NovoProfissionalSistemaViewModel { Processo = processo as ProcessoPessoaFisica };
            if (processo.Solicitacao.ServicoID == (int)EServicoPF.Visto_Profissional_)
            {
                var retorno = ObterRnp(cpf);
                if (retorno.EhValido) viewModel.RegistroNacionalProfissional = retorno.Rnp;
            }

            AdicionarMensagens(_business.ObterMensagens());
            EmiteMensagem(true);
            return PartialView("~/Views/Cadastro/ProfissionalSistema/_Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", Controller)]
        public ActionResult Inserir(NovoProfissionalSistemaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processo = _processoBusiness.ObterProcessoRegistroVistoPF(viewModel.CpfCnpj);
            if (_business.EhValido)
            {
                _business.Entidade = Mapper.Map<ProfissionalSistema>(viewModel);
                _business.UsuarioLogado = UsuarioLogado;
                //_business.Inserir(processo as ProcessoPessoaFisica);
                if (_business.EhValido) return RedirectToAction("Index");
            }

            AdicionarMensagens(_business.ObterMensagens());
            viewModel.Processo = processo as ProcessoPessoaFisica;
            EmiteMensagem(_business.ObterMensagens());
            return View("~/Views/Cadastro/ProfissionalSistema/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Ativar", Controller)]
        public ActionResult Ativar(int id, ConsultaProfissionalSistemaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.AtivarPelaManutencao(id);
            EmiteMensagem(_business.ObterMensagens());
            return Consulta(viewModel);
        }

        [HttpGet, PermissaoAcesso("Inativar", Controller)]
        public ActionResult Inativar(int id, string profissionalNome, ConsultaProfissionalSistemaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var inativaViewModel = Mapper.Map<InativaProfissionalSistemaViewModel>(viewModel);
            inativaViewModel.ProfissionalSistemaID = id;
            inativaViewModel.ProfissionalNome = profissionalNome;
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Inativar/_InativarModal.cshtml", inativaViewModel);
        }

        [HttpPost, PermissaoAcesso("Inativar", Controller)]
        public ActionResult Inativar(InativaProfissionalSistemaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _profissionalSistemaApp.InativarProfissionalPelaManutencao(viewModel.ProfissionalSistemaID, (EMotivoSituacaoProfissionalSistema)viewModel.Motivo, UsuarioLogado);
            if (!_profissionalSistemaApp.Entidade.EhValido) return AlertErro(_profissionalSistemaApp.Entidade.ObterMensagens());

            EmiteMensagem(_profissionalSistemaApp.Entidade.ObterMensagens());
            return Consulta(viewModel);
        }

        [PermissaoAcesso("GeraUsuario", Controller)]
        public ActionResult GeraUsuario(int id, ConsultaProfissionalSistemaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var usuarioBusiness = new UsuarioBusiness { UsuarioLogado = UsuarioLogado };
            usuarioBusiness.InserirUsuarioPelaSolicitacao(id);
            EmiteMensagem(usuarioBusiness.ObterMensagens());
            return Consulta(viewModel);
        }

        [AllowAnonymous]
        public JsonResult Select2QueryProfissionaisSistema(Select2Query param)
        {
            return Json(_profissionalSistemaApp.Select2QueryProfissionaisSistema(param), JsonRequestBehavior.AllowGet);
        }


        private VisualizarProfissionalSistemaViewModel CarregarVisualizarProfissional(int id)
        {
            try
            {
                var viewModel = _profissionalSistemaApp.ObterParaVisualizar(id);

                if (viewModel == null) return null;

                viewModel.CalendariosRenovacao = calendarioRenovacaoTercoApp.ObterCalendariosPorProfissionalID(id);

                viewModel.AnuidadesSistemaLegado = _anuidadeProfissionalGaleraBusiness.ObterAnuidades(viewModel.CpfCnpj.RemoveMascara());

                if (viewModel.AnuidadesSistemaLegado != null && viewModel.AnuidadesSistemaLegado.Count > 0 && viewModel.AnuidadesSistemaLegado.All(a => a.ExercicioAnuidade != Now.Year))
                {
                    _anuidadeProfissionalGaleraBusiness.Exercicio = Now.Year;
                    _anuidadeProfissionalGaleraBusiness.Profissional = _profissionalGaleraBusiness.ObterPorCpf(viewModel.CpfCnpj.RemoveMascara());

                    if (_anuidadeProfissionalGaleraBusiness.Profissional != null)
                    {
                        _anuidadeProfissionalGaleraBusiness.BuscarParcelamento();
                        if (!_anuidadeProfissionalGaleraBusiness.ExisteBoletos)
                        {
                            _anuidadeProfissionalGaleraBusiness.Exercicio--;
                            if (!_anuidadeProfissionalGaleraBusiness.VerificarAnuidade()) _anuidadeProfissionalGaleraBusiness.BuscarParcelamento();
                        }

                        if (_anuidadeProfissionalGaleraBusiness.ExisteBoletos)
                            viewModel.ParcelamentosSistemaLegado = _anuidadeProfissionalGaleraBusiness.Boletos;
                    }
                }

                const string controllerDividaAtivaAdm = "DividaAtivaAdministrativa";
                const string controllerDividaAtivaExec = "DividaAtivaExecutiva";

                viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
                viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(controllerDividaAtivaAdm));
                viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(controllerDividaAtivaExec));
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