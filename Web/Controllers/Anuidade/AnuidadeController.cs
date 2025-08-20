namespace MVC.Controllers.Anuidade
{
    using Application.Interfaces.Modules.Anuidade;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.ViewModel.Anuidade;
    using Architecture;
    using Business.Logic.Financeiro;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Financeiro;
    using MVC.Hubs.Anuidade;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Web.Mvc;
    using System.Web.UI;
    using static System.DateTime;

    public class AnuidadeController : BaseController
    {
        private const string Controller = "Anuidade";
        private int _profissionaisSemDebito;
        private int _profissionaisComDebito;
        private int _empresasSemDebito;
        private int _empresasComDebito;
        private readonly int _tempoDeEsperaGeracaoAnuidade = 2000;
        private readonly IAtualizarAnuidadeApplication _atualizarAnuidadeApp;
        private readonly IGeraAnuidadeProfissionalApplication _gerarAnuidadeProfissionalApp;
        private readonly IGeraAnuidadeEmpresaApplication _gerarAnuidadeEmpresaApp;
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;
        private readonly IEmpresaSistemaApplication _empresaSistemaApp;
        private readonly IParcelarAnuidadeApplication _parcelarAnuidadeApp;
        private readonly IRenegociacaoAnuidadeApplication _renegociacaoAnuidadeApp;
        private readonly IAnuidadeProfissionalApplication _anuidadeProfissionalApp;
        private readonly IAnuidadeEmpresaApplication _anuidadeEmpresaApp;
        private readonly IAnuidadeApplication _anuidadeApp;
        private readonly IBoletoApplication _boletoApp;
        private readonly IBoletoNetApplication _boletoNetApp;
        private readonly List<Titulo> _anuidades = new List<Titulo>();
        private TituloBusiness _tituloBusiness;
        private TituloBusiness business => _tituloBusiness ?? (_tituloBusiness = new TituloBusiness());

        public AnuidadeController(IProfissionalSistemaApplication profissionalSistemaApp, IGeraAnuidadeProfissionalApplication gerarAnuidadeProfissionalApp,
            IGeraAnuidadeEmpresaApplication gerarAnuidadeEmpresaApp, IEmpresaSistemaApplication empresaSistemaApp,
            IParcelarAnuidadeApplication parcelarAnuidadeApp,
            IRenegociacaoAnuidadeApplication renegociacaoAnuidadeApp, IAnuidadeProfissionalApplication anuidadeProfissionalApp, IAnuidadeEmpresaApplication anuidadeEmpresaApp,
             IAtualizarAnuidadeApplication atualizarAnuidadeApp, IAnuidadeApplication anuidadeApp, IBoletoApplication boletoApp, IBoletoNetApplication boletoNetApp)
        {
            _gerarAnuidadeProfissionalApp = gerarAnuidadeProfissionalApp;
            _gerarAnuidadeEmpresaApp = gerarAnuidadeEmpresaApp;
            _profissionalSistemaApp = profissionalSistemaApp;
            _empresaSistemaApp = empresaSistemaApp;
            _parcelarAnuidadeApp = parcelarAnuidadeApp;
            _renegociacaoAnuidadeApp = renegociacaoAnuidadeApp;
            _anuidadeProfissionalApp = anuidadeProfissionalApp;
            _anuidadeEmpresaApp = anuidadeEmpresaApp;
            _atualizarAnuidadeApp = atualizarAnuidadeApp;
            _anuidadeApp = anuidadeApp;
            _boletoApp = boletoApp;
            _boletoNetApp = boletoNetApp;
        }

        [PermissaoAcesso("Parcelar", Controller)]
        public ActionResult Parcelar(int id, int pessoaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _parcelarAnuidadeApp.ValidarTituloParaParcelamentoDeAnuidadeEMontarParcelas(id, UsuarioLogado);

            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("VisualizarAnuidades", new { PessoaID = pessoaID });
            }

            viewModel.PessoaID = pessoaID;
            return View("~/Views/Anuidade/Gerar/Parcelar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Parcelar", Controller)]
        public ActionResult Parcelar(ParcelarAnuidadeViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _parcelarAnuidadeApp.SalvarParcelamento(viewModel, UsuarioLogado);
            
            EmiteMensagem(_parcelarAnuidadeApp.Entidade.ObterMensagens());

            if (_parcelarAnuidadeApp.Entidade.EhValido) return RedirectToAction("Imprimir", new { id = _parcelarAnuidadeApp.Entidade.TituloID, pessoaID = _parcelarAnuidadeApp.Entidade.PessoaID });


            return RedirectToAction("Parcelar", new {id = viewModel.TituloID, viewModel.PessoaID});
        }

        [PermissaoAcesso("CancelarAnuidadeEmpresa", Controller)]
        public ActionResult CancelarAnuidadeEmpresa(int anuidadeEmpresaID, int empresaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _anuidadeEmpresaApp.Cancelar(anuidadeEmpresaID, UsuarioLogado);
            if (!_anuidadeEmpresaApp.Entidade.EhValido) return AlertErro(_anuidadeEmpresaApp.Entidade.ObterMensagens());

            EmiteMensagem(_anuidadeEmpresaApp.Entidade.ObterMensagens(), true);
            var viewModel = _anuidadeApp.ConfigurarViewModelVisualizar(new VisualizarAnuidadeViewModel { PessoaID = empresaID }, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return PartialView("~/Views/Anuidade/Visualizar/_AnuidadesEmABerto.cshtml", viewModel);
        }

        [PermissaoAcesso("PrescreverAnuidadeEmpresa", Controller)]
        public ActionResult PrescreverAnuidadeEmpresa(int anuidadeEmpresaID, int empresaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewRetorno = _anuidadeEmpresaApp.Prescrever(anuidadeEmpresaID, UsuarioLogado);
            if (!viewRetorno.EhValido) return AlertErro(viewRetorno.ObterMensagens());

            EmiteMensagem(viewRetorno.ObterMensagens(), true);
            var viewModel = _anuidadeApp.ConfigurarViewModelVisualizar(new VisualizarAnuidadeViewModel { PessoaID = empresaID }, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return PartialView("~/Views/Anuidade/Visualizar/_AnuidadesEmABerto.cshtml", viewModel);
        }

        [PermissaoAcesso("CancelarAnuidadeProfissional", Controller)]
        public ActionResult CancelarAnuidadeProfissional(int anuidadeProfissionalID, int profissionalID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _anuidadeProfissionalApp.Cancelar(anuidadeProfissionalID, UsuarioLogado);
            if (!_anuidadeProfissionalApp.Entidade.EhValido) return AlertErro(_anuidadeProfissionalApp.Entidade.ObterMensagens());

            EmiteMensagem(_anuidadeProfissionalApp.Entidade.ObterMensagens(), true);
            var viewModel = _anuidadeApp.ConfigurarViewModelVisualizar(new VisualizarAnuidadeViewModel { PessoaID = profissionalID }, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return PartialView("~/Views/Anuidade/Visualizar/_AnuidadesEmABerto.cshtml", viewModel);
        }

        [PermissaoAcesso("PrescreverAnuidadeProfissional", Controller)]
        public ActionResult PrescreverAnuidadeProfissional(int anuidadeProfissionalID, int profissionalID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewRetorno = _anuidadeProfissionalApp.Prescrever(anuidadeProfissionalID, UsuarioLogado);
            if (!viewRetorno.EhValido) return AlertErro(viewRetorno.ObterMensagens());

            EmiteMensagem(viewRetorno.ObterMensagens(), true);
            var viewModel = _anuidadeApp.ConfigurarViewModelVisualizar(new VisualizarAnuidadeViewModel { PessoaID = profissionalID }, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return PartialView("~/Views/Anuidade/Visualizar/_AnuidadesEmABerto.cshtml", viewModel);
        }

        [PermissaoAcesso("CancelarRenegociacao", Controller)]
        public ActionResult CancelarRenegociacao(int id, int pessoaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _renegociacaoAnuidadeApp.CancelarRenegociacao(id, UsuarioLogado);
            EmiteMensagem(_renegociacaoAnuidadeApp.Entidade.ObterMensagens());
            return RedirectToAction("VisualizarAnuidades", new { PessoaID = pessoaID });
        }

        [PermissaoAcesso("GerarAnuidadesAutomatica", Controller)]
        public ActionResult GerarAnuidadesAutomatica()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Anuidade/Gerar/GerarAnuidadeAutomatica.cshtml", new AnuidadeAutomaticaViewModel());
        }

        [AllowAnonymous]
        public JsonResult Select2QueryEmpresasProfissionaisSistema(Select2Query param)
        {
            return Json(_empresaSistemaApp.ObterPorNomeOuCnpjOuNumeroRegistroOuNumeroVistoSelect2(param).Union(_profissionalSistemaApp.Select2QueryProfissionaisSistema(param)), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("GerarAnuidadeIndividual", Controller)]
        public ActionResult GerarAnuidadeIndividual()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Anuidade/Gerar/GerarAnuidadeIndividual.cshtml", new AnuidadeAutomaticaViewModel());
        }

        [HttpPost, PermissaoAcesso("GerarAnuidadeIndividual", Controller)]
        public void GerarAnuidadeIndividual(AnuidadeAutomaticaViewModel vm)
        {
            if (!UsuarioEstaLogado) return;

            var hub = new AnuidadeAutomaticaHub();
            hub.SendProcessandoLista(1, 0.5, string.Empty);
            var mensagens = string.Empty;
            var exercicio = vm.Exercicio ?? Now.Year;
            Thread.Sleep(_tempoDeEsperaGeracaoAnuidade);

            try
            {
                _profissionalSistemaApp.Obter(vm.PessoaID.Value);
                if (_profissionalSistemaApp.Entidade != null)
                    mensagens = GerarAnuidadeIndividualProfissionalSistema(_profissionalSistemaApp.Entidade, exercicio, hub, mensagens);
                else
                {
                    _empresaSistemaApp.Obter(vm.PessoaID.Value);
                    mensagens = GerarAnuidadeIndividualEmpresaSistema(_empresaSistemaApp.Entidade, exercicio, hub, mensagens);
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                hub.SendErro("Erro ao gerar anuidade!");
                return;
            }

            hub.SendProcessandoLista(1, 1, mensagens);
            hub.SendFinalizar(true);
        }

        [PermissaoAcesso("Visualizar", Controller)]
        public ActionResult Visualizar()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("VisualizarAnuidades");

            return View("~/Views/Anuidade/Visualizar/ProfissionalEmpresaVisualizar.cshtml", new VisualizarAnuidadeViewModel());
        }

        [PermissaoAcesso("Visualizar", Controller)]
        public ActionResult VisualizarAnuidades(VisualizarAnuidadeViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (UsuarioLogado.EhFuncionarioDoCrea && (viewModel == null || viewModel.PessoaID == 0)) return RedirectToAction("Visualizar");

            viewModel = _anuidadeApp.ConfigurarViewModelVisualizar(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) 
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index","Home");
            }

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("EmpresaSistema"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProfissionalSistema"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("DividaAtivaAdministrativa"));            

            return View("~/Views/Anuidade/Visualizar/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("Imprimir", Controller)]
        public ActionResult ImprimirBoletoPorParcela(int tituloID, int numeroParcela)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var boletoViewModel = _boletoApp.ObterOuGerarBoletoParaImpressao(tituloID, numeroParcela, UsuarioLogado);
            if (!boletoViewModel.EhValido) return AlertErro(boletoViewModel.ObterMensagens());

            ViewBag.LinkID = boletoViewModel.BoletoID;
            ViewBag.BoletoFoiTransmitido = boletoViewModel.DataTransmissaoCaixa.HasValue;
            ViewBag.LinhaDigitavel = _boletoNetApp.GerarBoletoBancario(boletoViewModel.BoletoID, UsuarioLogado)?.Boleto?.CodigoBarra?.LinhaDigitavel;
            return PartialView("_ImprimirRelatorio");
        }

        [PermissaoAcesso("Imprimir", Controller)]
        public ActionResult Imprimir(int id, int pessoaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _anuidadeApp.ObterAnuidadeParaImpressao(id);
            if (viewModel == null) return RedirectToAction("VisualizarAnuidades", new { PessoaID = pessoaID });

            EmiteMensagem(viewModel.ObterMensagens());
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Boleto"));
            return View("~/Views/Anuidade/Imprimir/Imprimir.cshtml", viewModel);
        }

        [PermissaoAcesso("Imprimir", Controller)]
        public ActionResult EmitirSegundaViaBoletoAnuidade(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _parcelarAnuidadeApp.Gerar2ViaAnuidadeProporcional(id, UsuarioLogado);
            if (!_parcelarAnuidadeApp.Entidade.EhValido) return AlertErro(_parcelarAnuidadeApp.Entidade.ObterMensagens());

            EmiteMensagem(_parcelarAnuidadeApp.Entidade.ObterMensagens(), true);
            return PartialView("~/Views/Anuidade/Imprimir/_Imprimir.cshtml", _anuidadeApp.ObterAnuidadeParaImpressao(id));
        }

        [PermissaoAcesso("Imprimir", Controller)]
        public ActionResult GerarBoletoPorParcela(int id, int numeroParcela)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _anuidadeApp.GerarBoletoPorParcela(id, numeroParcela, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Anuidade/Imprimir/_Imprimir.cshtml", _anuidadeApp.ObterAnuidadeParaImpressao(id));
        }


        [PermissaoAcesso("GerarBoletoResidual", Controller)]
        public ActionResult GerarBoletoResidual(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _parcelarAnuidadeApp.GerarBoletoResidual(id,UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);

            viewModel = _anuidadeApp.ObterAnuidadeParaImpressao(id);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return PartialView("~/Views/Anuidade/Imprimir/_Imprimir.cshtml", viewModel);
        }

        [PermissaoAcesso("Imprimir", Controller)]
        public ActionResult EmitirSegundaViaParcelaBoletoAnuidade(int id, int numeroParcela)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _parcelarAnuidadeApp.Gerar2ViaPorParcela(id, numeroParcela, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Anuidade/Imprimir/_Imprimir.cshtml", _anuidadeApp.ObterAnuidadeParaImpressao(id));
        }

        [PermissaoAcesso("Imprimir", Controller)]
        public ActionResult EmitirBoletoResidual(int id, int boletoID, int pessoaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.GeraBoletoResidual(boletoID);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Anuidade/Imprimir/_Imprimir.cshtml", _anuidadeApp.ObterAnuidadeParaImpressao(id));
        }

        [PermissaoAcesso("Imprimir", Controller)]
        public ActionResult EmitirSegundaViaBoletoResidual(int id, int boletoID, int pessoaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.CancelaEGeraSegundaViaBoletoResidual(boletoID);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Anuidade/Imprimir/_Imprimir.cshtml", _anuidadeApp.ObterAnuidadeParaImpressao(id));
        }

        [PermissaoAcesso("Imprimir", Controller)]
        public ActionResult AtualizarAnuidadeInterrupcaoProfissional(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _gerarAnuidadeProfissionalApp.AtualizarAnuidadeInterrupcao(id,UsuarioLogado);

            EmiteMensagem(_gerarAnuidadeProfissionalApp.Entidade.ObterMensagens());

            var pessoaID = _gerarAnuidadeProfissionalApp.Entidade.PessoaID;

            if (!_gerarAnuidadeProfissionalApp.Entidade.EhValido) return RedirectToAction("VisualizarAnuidades", new { PessoaID = pessoaID });

            return RedirectToAction("Imprimir", new { id, pessoaID = pessoaID });

        }

        [PermissaoAcesso("Imprimir", Controller)]
        public ActionResult AtualizarAnuidadeInterrupcaoEmpresa(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _gerarAnuidadeEmpresaApp.AtualizarAnuidadeInterrupcao(id, UsuarioLogado);

            EmiteMensagem(_gerarAnuidadeEmpresaApp.Entidade.ObterMensagens());

            var pessoaID = _gerarAnuidadeEmpresaApp.Entidade.PessoaID;

            if (!_gerarAnuidadeEmpresaApp.Entidade.EhValido) return RedirectToAction("VisualizarAnuidades", new { PessoaID = pessoaID });

            return RedirectToAction("Imprimir", new { id, pessoaID = pessoaID });

        }

        [PermissaoAcesso("Imprimir", Controller)]
        public ActionResult AtualizarAnuidade(int id, int pessoaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _atualizarAnuidadeApp.AtualizarAnuidade(id, UsuarioLogado);
            if (!_atualizarAnuidadeApp.Entidade.EhValido) return AlertErro(_atualizarAnuidadeApp.Entidade.ObterMensagens());

            EmiteMensagem(_atualizarAnuidadeApp.Entidade.ObterMensagens());
            return PartialView("~/Views/Anuidade/Imprimir/_Imprimir.cshtml", _anuidadeApp.ObterAnuidadeParaImpressao(_atualizarAnuidadeApp.Entidade.TituloID));
        }

        [PermissaoAcesso("Renegociar", Controller)]
        public ActionResult Renegociar(int id, int? exercicio = null)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _renegociacaoAnuidadeApp.MontarRenegociacao(id, exercicio ?? 0, UsuarioLogado);
            if (viewModel.EhValido) return View("~/Views/Anuidade/Gerar/Renegociar.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("VisualizarAnuidades", new { PessoaID = id });
        }

        [HttpPost, PermissaoAcesso("Renegociar", Controller)]
        public ActionResult Renegociar(RenegociarAnuidadeViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _renegociacaoAnuidadeApp.GerarRenegociacao(viewModel, UsuarioLogado);
            EmiteMensagem(_renegociacaoAnuidadeApp.Entidade.ObterMensagens());
            if (!_renegociacaoAnuidadeApp.Entidade.EhValido) return RedirectToAction("VisualizarAnuidades", new { id = viewModel.PessoaID });

            return RedirectToAction("Imprimir", new { id = _renegociacaoAnuidadeApp.Entidade.TituloID, pessoaID = viewModel.PessoaID });
        }

        [HttpPost, PermissaoAcesso("GerarDivida", Controller)]
        public ActionResult GerarDivida(GerarDividaAnuidadeViewModel viewModel)
        {
            var visualizarAnuidadeViewModel = new VisualizarAnuidadeViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller), PessoaID = viewModel.PessoaID };
            switch (viewModel.TipoPessoa)
            {
                case ETipoPessoa.FÍSICA:
                    _gerarAnuidadeProfissionalApp.GerarDividaAnuidade(viewModel, UsuarioLogado);
                    if (!_gerarAnuidadeProfissionalApp.Entidade.EhValido) return AlertErro(_gerarAnuidadeProfissionalApp.Entidade.ObterMensagens());

                    EmiteMensagem(_gerarAnuidadeProfissionalApp.Entidade.ObterMensagens(), true);
                    break;
                case ETipoPessoa.JURÍDICA:
                    _gerarAnuidadeEmpresaApp.GerarDividaAnuidade(viewModel, UsuarioLogado);
                    if (!_gerarAnuidadeEmpresaApp.Entidade.EhValido) return AlertErro(_gerarAnuidadeEmpresaApp.Entidade.ObterMensagens());

                    EmiteMensagem(_gerarAnuidadeEmpresaApp.Entidade.ObterMensagens(), true);
                    break;
                default:
                    return new ErrorResult("Erro pessoa não encontrada!");
            }

            visualizarAnuidadeViewModel = _anuidadeApp.ConfigurarViewModelVisualizar(visualizarAnuidadeViewModel, UsuarioLogado);
            return PartialView("~/Views/Anuidade/Visualizar/_AnuidadesEmABerto.cshtml", visualizarAnuidadeViewModel);
        }

        [PermissaoAcesso("AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancario", Controller)]
        public ActionResult AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancario()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Anuidade/AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancario/AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancario.cshtml", _anuidadeApp.ConfigurarViewModelAtualizarAnuidadeBaixadaAutomaticaPorRetornoBancario());
        }

        [HttpPost, PermissaoAcesso("AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancario", Controller)]
        public void ProcessarAtualizarAnuidadeBaixadaAutomaticaPorRetornoBancario()
        {
            if (!UsuarioEstaLogado) return;

            var hub = new AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancarioHub();
            hub.IniciandoProcessamento();
            Thread.Sleep(2000);

            _anuidadeProfissionalApp.AtualizarAnuidadeParcelaBaixadaAutomatica(hub.ProcessamentoAnuidadeParcelaProfissional, UsuarioLogado);
            _anuidadeEmpresaApp.AtualizarAnuidadeParcelaBaixadaAutomatica(hub.ProcessamentoAnuidadeParcelaEmpresa, UsuarioLogado);
            hub.FimProcessamento();
        }

        [PermissaoAcesso("Imprimir", Controller)]
        public ActionResult AtualizarDivida(int id, int ano)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _anuidadeApp.AtualizarDividaExercicio(id, ano, UsuarioLogado);
            EmiteMensagem(_anuidadeApp.Entidade.ObterMensagens());

            if (!_anuidadeApp.Entidade.EhValido) return RedirectToAction("VisualizarAnuidades", new { PessoaID = id });

            return RedirectToAction("Imprimir", new { id = _anuidadeApp.Entidade.TituloID, pessoaID = id });
        }

        [PermissaoAcesso("Parcelar", Controller)]
        public ActionResult AtualizarDividaParaParcelar(int id, int ano)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _anuidadeApp.AtualizarDividaExercicio(id, ano, UsuarioLogado);
            EmiteMensagem(_anuidadeApp.Entidade.ObterMensagens());

            if (!_anuidadeApp.Entidade.EhValido) return RedirectToAction("VisualizarAnuidades", new { PessoaID = id });

            return RedirectToAction("Parcelar", new { id = _anuidadeApp.Entidade.TituloID, pessoaID = id });
        }

        private string GerarAnuidadeIndividualProfissionalSistema(ProfissionalSistema profissionalSistema, int exercicio, AnuidadeAutomaticaHub hub, string mensagens, bool ehAutomatica = false)
        {
            if (ehAutomatica)
                _gerarAnuidadeProfissionalApp.GerarAnuidadeIndividualAutomatica(profissionalSistema, exercicio, UsuarioLogado);
            else
                _gerarAnuidadeProfissionalApp.GerarAnuidadeIndividual(profissionalSistema, exercicio, UsuarioLogado);

            if (_gerarAnuidadeProfissionalApp.Entidade.EhValido)
            {
                if (_gerarAnuidadeProfissionalApp.Entidade.EhRenegociacao)
                {
                    _profissionaisComDebito++;
                    hub.SendProfissionaisComDebito(_profissionaisComDebito);
                }
                else
                {
                    _profissionaisSemDebito++;
                    hub.SendProfissionaisSemDebito(_profissionaisSemDebito);
                }

                _anuidades.Add(_gerarAnuidadeProfissionalApp.Entidade);
            }
            else
                mensagens = MontaMensagens(_gerarAnuidadeProfissionalApp.Entidade.ObterMensagens().Where(x => x.Tipo != ETipoMensagem.SUCESSO).ToList());

            return mensagens;
        }
        private string GerarAnuidadeIndividualEmpresaSistema(EmpresaSistema empresaSistema, int exercicio, AnuidadeAutomaticaHub hub, string mensagens, bool ehAutomatica = false)
        {
            if (ehAutomatica)
                _gerarAnuidadeEmpresaApp.GerarAnuidadeIndividualAutomatica(empresaSistema, exercicio, UsuarioLogado);
            else
                _gerarAnuidadeEmpresaApp.GerarAnuidadeIndividual(empresaSistema, exercicio, UsuarioLogado);

            if (_gerarAnuidadeEmpresaApp.Entidade.EhValido)
            {
                if (_gerarAnuidadeEmpresaApp.Entidade.EhRenegociacao)
                {
                    _empresasComDebito++;
                    hub.SendEmpresasComDebito(_empresasComDebito);
                }
                else
                {
                    _empresasSemDebito++;
                    hub.SendEmpresasSemDebito(_empresasSemDebito);
                }

                _anuidades.Add(_gerarAnuidadeEmpresaApp.Entidade);
            }
            else
                mensagens = MontaMensagens(_gerarAnuidadeEmpresaApp.Entidade.ObterMensagens().Where(x => x.Tipo != ETipoMensagem.SUCESSO).ToList());

            return mensagens;
        }
        private static string MontaMensagens(List<Mensagem> mensagens)
        {
            var str = new StringWriter();
            using (var txt = new HtmlTextWriter(str))
            {
                try
                {
                    if (mensagens.Any())
                    {
                        foreach (var item in mensagens)
                        {
                            txt.AddAttribute(HtmlTextWriterAttribute.Class, $"label {$"{(item.Tipo == ETipoMensagem.INFORMATIVO ? "label-info" : "label-danger")}"}");
                            txt.RenderBeginTag(HtmlTextWriterTag.Span);
                            {
                                txt.Write(item.Texto);
                            }
                            txt.RenderEndTag();
                            txt.RenderBeginTag(HtmlTextWriterTag.Br);
                        }
                    }
                }
                catch (Exception ex)
                {
                    new NLogLogger().Error(ex);
                }
            }

            return str.ToString();
        }
    }
}