namespace MVC.Controllers.Cadastro.Judicial
{
    using Architecture;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Cadastro.Judicial;
    using Application.ViewModel.Cadastro.Judicial;
    public partial class OrgaoJulgadorController : BaseController
    {
        private const string controller = "OrgaoJulgador";
                                            
        private readonly IConsultaOrgaoJulgadorApplication consultaApp;
        private readonly IOrgaoJulgadorApplication orgaoJulgadorApp;

        public OrgaoJulgadorController(IConsultaOrgaoJulgadorApplication consultaApp, IOrgaoJulgadorApplication orgaoJulgadorApp)
        {
            this.consultaApp = consultaApp;
            this.orgaoJulgadorApp = orgaoJulgadorApp;
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Judicial/OrgaoJulgador/Inserir.cshtml",new OrgaoJulgadorViewModel());
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(OrgaoJulgadorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = orgaoJulgadorApp.Inserir(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido)
                return RedirectToAction("Index");

            return View("~/Views/Cadastro/Judicial/OrgaoJulgador/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(ConsultaOrgaoJulgadorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            orgaoJulgadorApp.Cancelar(viewModel.OrgaoJulgadorID, UsuarioLogado);

            if (!orgaoJulgadorApp.Entidade.EhValido) return AlertErro(orgaoJulgadorApp.Entidade.ObterMensagens());

            EmiteMensagem(orgaoJulgadorApp.Entidade.ObterMensagens());
            Consulta(ref viewModel);
            return PartialView("~/Views/Cadastro/Judicial/OrgaoJulgador/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }
    }
}