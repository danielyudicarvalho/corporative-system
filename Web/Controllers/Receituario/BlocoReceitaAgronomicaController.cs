namespace MVC.Controllers.Receituario
{
    using Application.ViewModel.Relatorios;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Receiturario.Bloco;
    using Application.ViewModel.Receituario.BlocoReceitaAgronomica;
    using Architecture;
    using Commons.Util;
    using System.Collections.Generic;
    using System.Web.Mvc;
    public class BlocoReceitaAgronomicaController : BaseController
    {
        private const string controller = "BlocoReceitaAgronomica";
        private readonly IBlocoReceitaAgronomicaApplication _blocoReceitaAgronomicaApp;
        private readonly IConsultaBlocoReceitaAgronomicaApplication _consultaBlocoReceitaAgronomicaApp;
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;

        public BlocoReceitaAgronomicaController(IBlocoReceitaAgronomicaApplication blocoReceitaAgronomicaApp, IConsultaBlocoReceitaAgronomicaApplication consultaBlocoReceitaAgronomicaApp,
            IProfissionalSistemaApplication profissionalSistemaApp)
        {
            _blocoReceitaAgronomicaApp = blocoReceitaAgronomicaApp;
            _consultaBlocoReceitaAgronomicaApp = consultaBlocoReceitaAgronomicaApp;
            _profissionalSistemaApp = profissionalSistemaApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Receituario/BlocoReceitaAgronomica/Manutencao/Index.cshtml", new ConsultaBlocoReceitaAgronomicaViewModel { UsuarioLogado = UsuarioLogado, PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaBlocoReceitaAgronomicaPaginacao(ConsultaBlocoReceitaAgronomicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Receituario/BlocoReceitaAgronomica/Manutencao/_Filtrar.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("Incluir", controller)]
        public ActionResult Incluir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Receituario/BlocoReceitaAgronomica/Inserir.cshtml", new InserirBlocoReceitaAgronomicaViewModel { UsuarioLogado = UsuarioLogado });
        }

        [HttpPost, PermissaoAcesso("Incluir", controller)]
        public ActionResult Incluir(InserirBlocoReceitaAgronomicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _blocoReceitaAgronomicaApp.Gerar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.BlocoReceitaAgronomicaID });

            if (viewModel.ProfissionalSistemaID.HasValue)
            {
                _profissionalSistemaApp.Obter(viewModel.ProfissionalSistemaID.Value);
                if (_profissionalSistemaApp.Entidade != null) viewModel.Profissionais.Add(new SelectListItem { Text = _profissionalSistemaApp.Entidade.ToString(), Value = viewModel.ProfissionalSistemaID.ToString(), Selected = true });
            }

            viewModel.UsuarioLogado = UsuarioLogado;
            return View("~/Views/Receituario/BlocoReceitaAgronomica/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _blocoReceitaAgronomicaApp.ObterParaVisualizar(id, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Art"));
            return View("~/Views/Receituario/BlocoReceitaAgronomica/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult Imprimir(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdf", new { id })));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirPdf(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!_blocoReceitaAgronomicaApp.ExisteRelatorio(id, UsuarioLogado))
                return AlertErro(new List<Mensagem> { new Mensagem("Não existe relatório!", ETipoMensagem.INFORMATIVO) });

            return new EmitirRelatorio(_blocoReceitaAgronomicaApp.EmitirRelatorio(id));
        }


        private ConsultaBlocoReceitaAgronomicaViewModel Consulta(ConsultaBlocoReceitaAgronomicaViewModel viewModel)
        {
            viewModel = _consultaBlocoReceitaAgronomicaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}