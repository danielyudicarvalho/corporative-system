namespace MVC.Controllers.Cadastro.Feriado
{
    using Application.Interfaces.Modules.Cadastro.Feriado;
    using Application.ViewModel.Cadastro.Feriado;
    using Application.ViewModel.Cadastro.Feriado.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class FeriadoAnoController : BaseController
    {
        private const string controller = "FeriadoAno";
        private readonly IConsultaFeriadoAnoApplication _consultaApp;
        private readonly IFeriadoApplication _feriadoApp;

        public FeriadoAnoController(IConsultaFeriadoAnoApplication consultaApp, IFeriadoApplication feriadoApp)
        {
            _consultaApp = consultaApp;
            _feriadoApp = feriadoApp;
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult FormModalInserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Cadastro/Feriado/Ano/Manutencao/_FormModalInserir.cshtml", new InserirFeriadoAnoViewModel { Feriados = _feriadoApp.ObterFeriadosAtivosSemMesDiaSelectListItem() });
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(InserirFeriadoAnoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _feriadoApp.InserirFeriadoAno(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErroBootstrap5(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Cadastro/Feriado/Ano/Manutencao/_ResultadoPaginacao.cshtml", Consulta(new ConsultaFeriadoAnoViewModel()));
        }

        [HttpPost, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, int feriadoAnoID, ConsultaFeriadoAnoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _feriadoApp.CancelarFeriadoAno(id, feriadoAnoID, UsuarioLogado);
            EmiteMensagem(_feriadoApp.Entidade.ObterMensagens(), true);
            return PartialView("~/Views/Cadastro/Feriado/Ano/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }
    }
}