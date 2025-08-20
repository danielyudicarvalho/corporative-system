namespace MVC.Controllers.Cadastro.Pessoa.Fisica.Profissional.Conselheiro
{
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica;
    using Application.Interfaces.Modules.Cadastro.RenovacaoTerco;
    using Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro;
    using Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Visualizar;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ConselheiroController : BaseController
    {
        private const string _controller = "Conselheiro";
        private readonly IConsultaConselheiroApplication _consultaConselheiroApp;
        private readonly IConselheiroProfissionalSistemaApplication _conselheiroApp;
        private readonly IPessoaJuridicaApplication _pessoaJuridicaApp;
        private readonly ICalendarioRenovacaoTercoApplication _calendarioRenovacaoTercoApp;
        private readonly IAreaApplication _areaApp;
        private readonly IMotivoApplication _motivoApp;
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;

        public ConselheiroController(IConsultaConselheiroApplication consultaConselheiroApp, IConselheiroProfissionalSistemaApplication conselheiroApp, IPessoaJuridicaApplication pessoaJuridicaApp,
            ICalendarioRenovacaoTercoApplication calendarioRenovacaoTercoApp, IAreaApplication areaApp, IMotivoApplication motivoApp, IProfissionalSistemaApplication profissionalSistemaApp)
        {
            _consultaConselheiroApp = consultaConselheiroApp;
            _conselheiroApp = conselheiroApp;
            _pessoaJuridicaApp = pessoaJuridicaApp;
            _calendarioRenovacaoTercoApp = calendarioRenovacaoTercoApp;
            _areaApp = areaApp;
            _motivoApp = motivoApp;
            _profissionalSistemaApp = profissionalSistemaApp;
        }

        [HttpGet, PermissaoAcesso("Inserir", _controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/ProfissionalSistema/Conselheiro/Inserir/Inserir.cshtml", new NovoConselheiroViewModel());
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult Inserir(NovoConselheiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _conselheiroApp.Inserir(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = _conselheiroApp.Entidade.ProfissionalSistemaConselheiroID });

            var conselheiroViewModel = _conselheiroApp.ObterProfissionalValidoParaCadastroConselheiro(viewModel.Cpf);
            conselheiroViewModel.CarregarInformaceosDaTela(viewModel);
            return View("~/Views/Cadastro/ProfissionalSistema/Conselheiro/Inserir/Inserir.cshtml", ConfigurarViewModelInserir(conselheiroViewModel));
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult InserirSuplente(InserirConselheiroSuplenteViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _conselheiroApp.InserirSuplente(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Conselheiro/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizar(_conselheiroApp.ObterParaVisualizar(viewModel.ConselheiroID)));
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult PesquisarProfissional(NovoConselheiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _conselheiroApp.ObterProfissionalValidoParaCadastroConselheiro(viewModel.Cpf);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return PartialView("~/Views/Cadastro/ProfissionalSistema/Conselheiro/Inserir/_ResultadoProfissional.cshtml", viewModel);
            }

            viewModel.Calendarios = _calendarioRenovacaoTercoApp.ObterPeriodoDeMandatoValidos();
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Conselheiro/Inserir/_ResultadoProfissional.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult Select2QueryProfissionaisSistema(Select2Query param)
        {
            return Json(_profissionalSistemaApp.Select2QueryProfissionaisSistema(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult ObterAreasPorModalidade(int modalidadeID)
        {
            return Json(_areaApp.ObterPorModalidadeCursoValorID(modalidadeID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult ObterInstituicoesDeEnsinoComEntidadesDeClasseSelect2(int calendarioRenovacaoTercoID)
        {
            var lista = _calendarioRenovacaoTercoApp.ObterEntidadesDeClassePorCalendario(calendarioRenovacaoTercoID).Select(e => new Select2(e.Value, e.Text)).ToList();
            lista.AddRange(_pessoaJuridicaApp.ObterInstituicaoDeEnsinoParaCadastroConselheiro().Select(e => new Select2(e.Value, e.Text)).ToList());

            return Json(lista, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Visualizar", _controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _conselheiroApp.ObterParaVisualizar(id);
            if (viewModel.EhValido) return View("~/Views/Cadastro/ProfissionalSistema/Conselheiro/Visualizar/Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpGet, PermissaoAcesso("Cancelar", _controller)]
        public ActionResult CarregarModalCancelar(int id)
        {
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Conselheiro/Visualizar/_FormModalCancelar.cshtml", new CancelarConselheiroViewModel
            {
                ProfissionalSistemaConselheiroID = id,
                Motivos = _motivoApp.ObterAtivosPorTipoEValorIDSelectListItem(ETipoMotivo.Atualizar_Situação_Conselheiro, (int)ESituacaoProfissionalSistemaConselheiro.CANCELADO)
            });
        }

        [HttpPost, PermissaoAcesso("Cancelar", _controller)]
        public ActionResult Cancelar(CancelarConselheiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizar = _conselheiroApp.Cancelar(viewModel, UsuarioLogado);
            if (!viewModelVisualizar.EhValido) return AlertErro(viewModelVisualizar.ObterMensagens());

            EmiteMensagem(viewModelVisualizar.ObterMensagens());
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Conselheiro/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModelVisualizar));
        }

        private NovoConselheiroViewModel ConfigurarViewModelInserir(NovoConselheiroViewModel viewModel)
        {
            if (!viewModel.ProfissionalSistemaID.HasValue) return viewModel;

            viewModel.Calendarios = _calendarioRenovacaoTercoApp.ObterPeriodoDeMandatoValidos();
            viewModel.Areas = Mapper.Map<List<SelectListItem>>(_areaApp.ObterPorModalidadeCursoValorID(viewModel.ModalidadeCursoValorID ?? 0));

            if (!viewModel.CalendarioRenovacaoTercoID.HasValue) return viewModel;

            viewModel.PessoasJuridicas.AddRange(_calendarioRenovacaoTercoApp.ObterEntidadesDeClassePorCalendario(viewModel.CalendarioRenovacaoTercoID.Value));
            viewModel.PessoasJuridicas.AddRange(_pessoaJuridicaApp.ObterInstituicaoDeEnsinoParaCadastroConselheiro());
            return viewModel;
        }
        private VisualizarConselheiroViewModel ConfigurarViewModelVisualizar(VisualizarConselheiroViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
    }
}