namespace MVC.Controllers.Diaria.Especie
{
    using System.Web.Mvc;
    using Application.ViewModel.Diaria.Especie;
    using Application.Interfaces.Modules.Diaria.Especie;
    using Application.ViewModel.Diaria.Especie.Manutencao;
    using Architecture;
    public partial class DiariaEspeciePagamentoController : BaseController
    {
        private const string controller = "DiariaEspeciePagamento";
        private readonly IConsultaDiariaEspeciePagamentoApplication consultaApp;
        private readonly IDiariaEspeciePagamentoApplication application;
        public DiariaEspeciePagamentoController(IConsultaDiariaEspeciePagamentoApplication consultaApp, IDiariaEspeciePagamentoApplication application)
        {
            this.consultaApp = consultaApp;
            this.application = application;
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new DiariaEspeciePagamentoViewModel();

            return View("~/Views/Diaria/Especie/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(DiariaEspeciePagamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = application.Inserir(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Diaria/Especie/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(int id,ConsultaDiariaEspeciePagamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var retornoViewModel = application.Ativar(id, UsuarioLogado);

            EmiteMensagem(retornoViewModel.ObterMensagens(),true);

            Consulta(ref viewModel);

            return PartialView("~/Views/Diaria/Especie/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, ConsultaDiariaEspeciePagamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var retornoViewModel = application.Cancelar(id, UsuarioLogado);

            EmiteMensagem(retornoViewModel.ObterMensagens(), true);

            Consulta(ref viewModel);

            return PartialView("~/Views/Diaria/Especie/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }
    }
}