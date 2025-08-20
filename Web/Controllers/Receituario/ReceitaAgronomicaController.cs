namespace MVC.Controllers.Receituario
{
    using Application.ViewModel.Relatorios;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Receiturario;
    using Application.Interfaces.Modules.Receiturario.Credenciamento;
    using Application.ViewModel.Receituario;
    using Application.ViewModel.Receituario.Manutencao;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Receiturario;
    using Commons.Util;
    using Domain.Logic.Entities.Poco.ESaniagro.Produtos;
    using System.Linq;
    using System.Web.Mvc;
    public partial class ReceitaAgronomicaController : BaseController
    {
        private const string controller = "ReceitaAgronomica";
        private readonly IReceitaAgronomicaApplication receitaAgronomicaApp;
        private readonly IReceitaAgroCredenciamentoApplication receitaAgroCredenciamentoApp;
        private readonly IConsultaReceitaAgronomicaApplication consultaReceitaAgronomicaApp;
        private readonly IEmissaoReceitaAgronomicaApplication emissaoRaApp;
        private readonly IMunicipioApplication municipioApp;
        private readonly ILocalDescarteEmbalagemApplication localDescarteEmbalagemApp;
        private readonly IUnidadeMedidaAgrotoxicoApplication unidadeMedidaAgrotoxicoApp;
        private readonly IProfissionalSistemaApplication profissionalSistemaApp;

        public ReceitaAgronomicaController(IReceitaAgronomicaApplication receitaAgronomicaApp, IReceitaAgroCredenciamentoApplication receitaAgroCredenciamentoApp,
            IConsultaReceitaAgronomicaApplication consultaReceitaAgronomicaApp, IEmissaoReceitaAgronomicaApplication emissaoRaApp, IMunicipioApplication municipioApp, ILocalDescarteEmbalagemApplication localDescarteEmbalagemApp, IUnidadeMedidaAgrotoxicoApplication unidadeMedidaAgrotoxicoApp, IProfissionalSistemaApplication profissionalSistemaApp)
        {
            this.receitaAgronomicaApp = receitaAgronomicaApp;
            this.receitaAgroCredenciamentoApp = receitaAgroCredenciamentoApp;
            this.consultaReceitaAgronomicaApp = consultaReceitaAgronomicaApp;
            this.emissaoRaApp = emissaoRaApp;
            this.municipioApp = municipioApp;
            this.localDescarteEmbalagemApp = localDescarteEmbalagemApp;
            this.unidadeMedidaAgrotoxicoApp = unidadeMedidaAgrotoxicoApp;
            this.profissionalSistemaApp = profissionalSistemaApp;
        }

        [HttpPost, PermissaoAcesso("Excluir", controller)]
        public ActionResult Excluir(int id, PesquisaReceitaAgronomicaViewModel viewModel)
        {
            var viewExclusao = emissaoRaApp.Excluir(id, UsuarioLogado);

            EmiteMensagem(viewExclusao.ObterMensagens());

            return PartialView("~/Views/Receituario/Manutencao/_ResultadoPesquisa.cshtml", Pesquisar(viewModel));
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = receitaAgronomicaApp.ObterParaVisualizar(id, UsuarioLogado);

            if (viewModel.EhValido)
            {
                viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
                viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Art"));
                return View("~/Views/Receituario/Visualizar.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Produtor", controller)]
        public ActionResult Produtor(int? id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (id == null)
                return NovaReceita();

            var viewModel = emissaoRaApp.ObterReceitaProdutorPendente(id.Value, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index", "ReceitaAgronomica");
            }
            viewModel.Municipios = municipioApp.ObterMunicipiosDoMatoGrossoDoSul().ToList();
            return View("~/Views/Receituario/Produtor.cshtml", viewModel);
        }
        [PermissaoAcesso("Produtor", controller)]
        private ActionResult NovaReceita()
        {
            var profissionalView =
                profissionalSistemaApp.ObterProfissionalValidoParaEmissaoDeReceitaPorID(UsuarioLogado.PessoaID);
            if (!profissionalView.EhValido)
            {
                EmiteMensagem(profissionalView.ObterMensagens());
                return RedirectToAction("Index", "ReceitaAgronomica");
            }
            var viewModel = new ProdutorReceitaAgronomicaViewModel { Saldo = profissionalView.Saldo, QuantidadeUtilizada = profissionalView.QuantidadeUtilizada };
            viewModel.Municipios = municipioApp.ObterMunicipiosDoMatoGrossoDoSul().ToList();
            return View("~/Views/Receituario/Produtor.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Produtor", controller)]
        public ActionResult Produtor(ProdutorReceitaAgronomicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = emissaoRaApp.ProdutorPasso1(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("RecomendacaoTecnica", new { id = viewModel.ReceitaAgronomicaID });

            viewModel.Municipios = municipioApp.ObterMunicipiosDoMatoGrossoDoSul().ToList();

            return View("~/Views/Receituario/Produtor.cshtml", viewModel);
        }

        [PermissaoAcesso("Produtor", controller)]
        public ActionResult RecomendacaoTecnica(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = emissaoRaApp.ObterParaInformaRecomendacaoTecnica(id, UsuarioLogado);

            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index", "ReceitaAgronomica");
            }

            ConfigurarDropsRecomendacaoTecnica(viewModel);

            return View("~/Views/Receituario/Recomendacao.cshtml", viewModel);

        }

        [HttpPost, PermissaoAcesso("Produtor", controller)]
        public ActionResult RecomendacaoTecnica(RecomendacaoReceitaAgronomicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");


            viewModel = emissaoRaApp.Passo2RecomendacaoTecnica(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ReceitaAgronomicaID });

            ConfigurarDropsRecomendacaoTecnica(viewModel);

            return View("~/Views/Receituario/Recomendacao.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Produtor", controller)]
        public ActionResult Recomendacao(RecomendacaoTecnicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.ConfiguarDescricoesIAGRO(Produtos);
            viewModel = emissaoRaApp.AdicionarRecomendacaoTecnica(viewModel, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);

            Produtos = null;
            return PartialView("~/Views/Receituario/_Recomendacoes.cshtml", emissaoRaApp.ObterParaInformaRecomendacaoTecnica(viewModel.ReceitaID, UsuarioLogado));
        }

        [PermissaoAcesso("Produtor", controller)]
        public ActionResult RemoverRecomendacao(int id, int recomendacaoTecnicaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = emissaoRaApp.RemoverRecomendacaoTecnica(id, recomendacaoTecnicaID, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Receituario/_Recomendacoes.cshtml", viewModel);
        }

        [PermissaoAcesso("Produtor", controller)]
        public ActionResult Finalizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = emissaoRaApp.Finalizar(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Receituario/Visualizar.cshtml", viewModel);

            TempData["ReceitaAgronomicaID"] = viewModel.ReceitaAgronomicaID;

            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Produtor", controller)]
        public ActionResult ObterDiagnostico(int culturaID)
        {
            var diagnosticoBusiness = new DiagnosticoBusiness();
            var diagnosticos = diagnosticoBusiness.ObterTodosAtivosPorCultura(culturaID);

            if (HttpContext.Request.IsAjaxRequest())
                return Json(new SelectList(diagnosticos, "CodigoDiagnosticoIagroID", "Nome"), JsonRequestBehavior.AllowGet);

            return RedirectToAction("AcessoNegado", "Autenticacao");
        }

        [PermissaoAcesso("Produtor", controller)]
        public ActionResult ObterProdutoComercial(int diagnosticoID)
        {
            var produtoBusiness = new ProdutoComercialBusiness();
            var produtos = produtoBusiness.ObterTodosPorDiagnostico(diagnosticoID);

            if (HttpContext.Request.IsAjaxRequest())
                return Json(new SelectList(produtos, "CodigoProdutoIagroID", "Nome"), JsonRequestBehavior.AllowGet);

            return RedirectToAction("AcessoNegado", "Autenticacao");
        }

        [PermissaoAcesso("Produtor", controller)]
        public ActionResult ObterClasseToxicologica(int produtoID)
        {
            var classeBusiness = new ClasseToxicologicaBusiness();
            var classeToxicologicas = classeBusiness.ObterPorProdutoComercial(produtoID);

            if (HttpContext.Request.IsAjaxRequest())
                return Json(new SelectList(classeToxicologicas, "CodigoClasseToxicologicaIagroID", "Nome"), JsonRequestBehavior.AllowGet);

            return RedirectToAction("AcessoNegado", "Autenticacao");
        }

        [PermissaoAcesso("Produtor", controller)]
        public ActionResult ObterClasseAgronomica(int produtoID)
        {
            var classeBusiness = new ClasseAgronomicaBusiness();
            var classeAgronomica = classeBusiness.ObterPorProdutoComercial(produtoID);

            if (HttpContext.Request.IsAjaxRequest())
                return Json(new SelectList(classeAgronomica, "CodigoClasseIagroID", "Nome"), JsonRequestBehavior.AllowGet);

            return RedirectToAction("AcessoNegado", "Autenticacao");
        }

        [PermissaoAcesso("Produtor", controller)]
        public ActionResult ObterUnidadeMedida(int produtoID)
        {
            var unidades = unidadeMedidaAgrotoxicoApp.ObterUnidadesMedidadesPorProdutoID(produtoID);

            if (HttpContext.Request.IsAjaxRequest())
                return Json(new SelectList(unidades, "Value", "Text"), JsonRequestBehavior.AllowGet);

            return RedirectToAction("AcessoNegado", "Autenticacao");
        }


        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult Imprimir(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirRA", new { id })));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirRA(int id)
        {
            var viewModel = receitaAgronomicaApp.ObterParaVisualizar(id, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return new EmitirRelatorio(receitaAgronomicaApp.EmitirRelatorioArt(id));

        }

        [PermissaoAcesso("Produtor", controller)]
        public JsonResult PesquisarProdutor(string cpfCnpj)
        {
            var viewModel = emissaoRaApp.ObterPorCpfCnpJProdutorEProfissionalID(cpfCnpj.RemoveMascara(), UsuarioLogado.PessoaID);
            var nome = viewModel != null ? viewModel.Nome : string.Empty;
            return Json(nome, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Produtor", controller)]
        public JsonResult PesquisarPropriedade(string ie)
        {
            var viewModel = emissaoRaApp.ObterPorIePropriedadeEProfissionalID(ie.RemoveMascara(), UsuarioLogado.PessoaID);
            return Json(viewModel != null ? new { propriedade = viewModel.Propriedade, municipio = viewModel.MunicipioID, localizacao = viewModel.Localizacao } : new object { }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, CancelarReceitaAgronomicaViewModel viewModel)
        {
            var view = receitaAgronomicaApp.ObterParaVisualizar(id, UsuarioLogado);

            if (!view.EhValido) return AlertErro(view.ObterMensagens());

            viewModel.ReceitaAgronomicaID = id;
            viewModel.NumeroReceita = view.NumeroReceita;
            return PartialView("~/Views/Receituario/_ModalCancelar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(CancelarReceitaAgronomicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = receitaAgronomicaApp.Cancelar(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());

            return PartialView("~/Views/Receituario/Manutencao/_ResultadoPesquisa.cshtml", Pesquisar(Mapper.Map<PesquisaReceitaAgronomicaViewModel>(viewModel)));
        }

        private Produtos Produtos
        {
            get
            {
                var s = Session["ProdutosReceitaAgronomica"];
                return s != null ? (Produtos)Session["ProdutosReceitaAgronomica"] : null;
            }
            set { Session["ProdutosReceitaAgronomica"] = value; }
        }

        private void ConfigurarDropsRecomendacaoTecnica(RecomendacaoReceitaAgronomicaViewModel viewModel)
        {
            viewModel.Locais = localDescarteEmbalagemApp.ObterTodosAtivos();
            viewModel.RecomendacaoTecnicaViewModel.Unidades = unidadeMedidaAgrotoxicoApp.ObterTodasAtivas();
            viewModel.RecomendacaoTecnicaViewModel.UnidadesTotal = unidadeMedidaAgrotoxicoApp.ObterUnidadesMedidaTotal();
        }
    }
}