namespace MVC.Controllers.Cadastro.RenovacaoTerco
{
    using Application.Interfaces.Modules.Cadastro.RenovacaoTerco;
    using Application.ViewModel.Cadastro.RenovacaoTerco.OpcaoProfissionalRenovacaoTerco;
    using Architecture;
    using Business.Logic.Cadastro.RenovacaoTerco;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Linq;
    using System.Web.Mvc;
    using static System.DateTime;

    public class OpcaoProfissionalRenovacaoTercoController : BaseController
    {
        private const string _controller = "OpcaoProfissionalRenovacaoTerco";
        private readonly ProfissionalTituloRenovacaoTercoBusiness _profissionalTituloRenovacaoTercoBusiness;
        private readonly EntidadeClasseCalendarioRenovacaoTercoBusiness _entidadeClasseRenovacaoTercoBusiness;
        private readonly CalendarioRenovacaoTercoBusiness _calendarioRenovacaoTercoBusiness;
        private readonly OpcaoProfissionalRenovacaoTercoBusiness _opcaoProfissionalRenovacaoTercoBusiness;
        private readonly IOpcaoRenovacaoTercoApplication _opcaoRenovacaoTercoApp;

        public OpcaoProfissionalRenovacaoTercoController(IOpcaoRenovacaoTercoApplication opcaoRenovacaoTercoApp)
        {
            _profissionalTituloRenovacaoTercoBusiness = new ProfissionalTituloRenovacaoTercoBusiness();
            _entidadeClasseRenovacaoTercoBusiness = new EntidadeClasseCalendarioRenovacaoTercoBusiness();
            _calendarioRenovacaoTercoBusiness = new CalendarioRenovacaoTercoBusiness();
            _opcaoProfissionalRenovacaoTercoBusiness = new OpcaoProfissionalRenovacaoTercoBusiness();
            _opcaoRenovacaoTercoApp = opcaoRenovacaoTercoApp;
        }

        [PermissaoAcesso("OpcaoRenovacaoTerco", _controller)]
        public ActionResult OpcaoRenovacaoTerco()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _calendarioRenovacaoTercoBusiness.PodeRealizarOpcaoRenovacaoTerco(UsuarioLogado);
            if (_calendarioRenovacaoTercoBusiness.EhValido) return View("~/Views/Cadastro/RenovacaoTerco/OpcaoProfissionalRenovacaoTerco/OpcaoRenovacaoTerco.cshtml", CarregarOpcao(new OpcaoProfissionalRenovacaoTercoViewModel()));

            EmiteMensagem(_calendarioRenovacaoTercoBusiness.ObterMensagens());
            return RedirectToAction("Index", "Home");
        }

        [HttpPost, PermissaoAcesso("OpcaoRenovacaoTerco", _controller)]
        public ActionResult OpcaoRenovacaoTerco(OpcaoProfissionalRenovacaoTercoViewModel viewModel)
        {
            viewModel = _opcaoRenovacaoTercoApp.SalvarOpcao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar");

            return View("~/Views/Cadastro/RenovacaoTerco/OpcaoProfissionalRenovacaoTerco/OpcaoRenovacaoTerco.cshtml", CarregarOpcao(viewModel));
        }

        [PermissaoAcesso("Visualizar", _controller)]
        public ActionResult Visualizar()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _calendarioRenovacaoTercoBusiness.PodeRealizarOpcaoRenovacaoTerco(UsuarioLogado);
            if (!_calendarioRenovacaoTercoBusiness.EhValido)
            {
                EmiteMensagem(_calendarioRenovacaoTercoBusiness.ObterMensagens());
                return RedirectToAction("Index", "Home");
            }

            var viewModel = new VisualizarOpcaoProfissionalRenovacaoTercoViewModel
            {
                CPF = UsuarioLogado.CPF,
                Nome = UsuarioLogado.Nome,
                Opcoes = _opcaoRenovacaoTercoApp.ObterOpcoesAtivasPorProfissionalPorExercicioQuitacaoAnuidade(UsuarioLogado.PessoaID, Today.Year - 1).ToList(),
                PodeRealizarOpcaoTitulo = _calendarioRenovacaoTercoBusiness.PodeRealizarSelecaoDoTitulo(UsuarioLogado.PessoaID),
                PodeRealizarOpcaoEntidadeClasse = _calendarioRenovacaoTercoBusiness.PodeRealizarSelecaoDaEntidadeClasse(UsuarioLogado.PessoaID),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller)
            };
            return View("~/Views/Cadastro/RenovacaoTerco/OpcaoProfissionalRenovacaoTerco/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("AlterarOpcaoRenovacaoTerco", _controller)]
        public ActionResult AlterarOpcaoRenovacaoTerco(int id)
        {
            var viewModel = _opcaoRenovacaoTercoApp.ObterParaAlterarOpcao(id, UsuarioLogado);
            if (viewModel.EhValido) return View("~/Views/Cadastro/RenovacaoTerco/OpcaoProfissionalRenovacaoTerco/AlterarOpcaoRenovacaoTerco.cshtml", CarregarOpcaoAlteracao(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar");
        }

        [HttpPost, PermissaoAcesso("AlterarOpcaoRenovacaoTerco", _controller)]
        public ActionResult AlterarOpcaoRenovacaoTerco(OpcaoProfissionalRenovacaoTercoViewModel viewModel)
        {
            viewModel = _opcaoRenovacaoTercoApp.SalvarOpcao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar");

            return View("~/Views/Cadastro/RenovacaoTerco/OpcaoProfissionalRenovacaoTerco/AlterarOpcaoRenovacaoTerco.cshtml", CarregarOpcaoAlteracao(viewModel));
        }

        private CalendarioRenovacaoTerco ObterCalendarioAtivoVigenteQueNaoTenhaSidoRealizadaOpcao()
        {
            if (!UsuarioLogado.EhProfissionalSistema) return null;

            var calendarioOpcaoTitulo = _calendarioRenovacaoTercoBusiness.ObterCalendarioAtivoOpcaoTitulo(UsuarioLogado.PessoaID);
            if (calendarioOpcaoTitulo != null && !_opcaoProfissionalRenovacaoTercoBusiness.OptouPeloTituloPorCalendario(UsuarioLogado.PessoaID, calendarioOpcaoTitulo.CalendarioRenovacaoTercoID))
                return calendarioOpcaoTitulo;

            var calendarioOpcaoEntidadeClasse = _calendarioRenovacaoTercoBusiness.ObterCalendarioAtivoOpcaoEntidadeClasse(UsuarioLogado.PessoaID);
            if (calendarioOpcaoEntidadeClasse != null && !_opcaoProfissionalRenovacaoTercoBusiness.OptouPelaEntidadeClassePorCalendario(UsuarioLogado.PessoaID, calendarioOpcaoEntidadeClasse.CalendarioRenovacaoTercoID))
                return calendarioOpcaoEntidadeClasse;

            return null;
        }
        private OpcaoProfissionalRenovacaoTercoViewModel CarregarOpcao(OpcaoProfissionalRenovacaoTercoViewModel viewModel)
        {
            viewModel = viewModel ?? new OpcaoProfissionalRenovacaoTercoViewModel();
            var calendario = ObterCalendarioAtivoVigenteQueNaoTenhaSidoRealizadaOpcao();

            if (calendario == null) return viewModel;

            viewModel.CalendarioRenovacaoTercoID = calendario.CalendarioRenovacaoTercoID;
            viewModel.DataLimiteQuitacaoAnuidade = calendario.DataLimiteQuitacaoAnuidade;
            viewModel.DataFim = calendario.DataFim;
            viewModel.TipoOpcaoValorID = calendario.TipoOpcaoValorID;

            if (calendario.TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DO_TÍTULO)
            {
                viewModel.Titulos = _profissionalTituloRenovacaoTercoBusiness.ObterTodosPorProfissionalPorExercicio(UsuarioLogado.PessoaID, calendario.ExercicioQuitacaoAnuidade).ToList();
                return viewModel;
            }

            var modalidades = _profissionalTituloRenovacaoTercoBusiness.ObterTodosPorProfissionalPorExercicio(UsuarioLogado.PessoaID, calendario.ExercicioQuitacaoAnuidade).Select(x => x.TituloProfissional.ModalidadeCursoValorID).ToList();
            viewModel.EntidadesClasse = _entidadeClasseRenovacaoTercoBusiness.ObterEntidadesClasseCalendarioRenovacaoTerco(calendario.CalendarioRenovacaoTercoID, modalidades).ToList();
            return viewModel;
        }
        private OpcaoProfissionalRenovacaoTercoViewModel CarregarOpcaoAlteracao(OpcaoProfissionalRenovacaoTercoViewModel viewModel)
        {
            viewModel = viewModel ?? new OpcaoProfissionalRenovacaoTercoViewModel();

            if (viewModel.TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE)
            {
                var modalidades = _profissionalTituloRenovacaoTercoBusiness.ObterTodosPorProfissionalPorExercicio(UsuarioLogado.PessoaID, viewModel.ExercicioQuitacaoAnuidade).Select(x => x.TituloProfissional.ModalidadeCursoValorID).ToList();
                viewModel.EntidadesClasse = _entidadeClasseRenovacaoTercoBusiness.ObterEntidadesClasseCalendarioRenovacaoTerco(viewModel.CalendarioRenovacaoTercoID, modalidades).ToList();
            }
            else
                viewModel.Titulos = _profissionalTituloRenovacaoTercoBusiness.ObterTodosPorProfissionalPorExercicio(UsuarioLogado.PessoaID, viewModel.ExercicioQuitacaoAnuidade).ToList();

            return viewModel;
        }
    }
}