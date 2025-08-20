namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using Architecture;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Administracao;
    using Domain.Logic.ConstantTypes.Administracao;

    public class AplicativoFichaVisitaController : BaseController
    {
        private const string controller = "AplicativoFichaVisita";

        private readonly IVersaoApplication versaoApplication;

        public AplicativoFichaVisitaController(IVersaoApplication versaoApplication)
        {
            this.versaoApplication = versaoApplication;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Fiscalizacao/FichaVisita/Aplicativo/VisualizarVersao.cshtml", versaoApplication.ObterVersoesPorTipo(ETipoVersao.APLICATIVO_FICHA_DE_VISITA));
        }
    }
}