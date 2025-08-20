using System.Web.Mvc;
using Application.ViewModel.Administracao;
using MVC.Architecture;

namespace MVC.Controllers.Administracao
{
    public class BIController : BaseController
    {
        private const string controller = "BI";

        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            var viewModel = new LogSistemaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            return View("~/Views/Administracao/BI/Index.cshtml", viewModel);
        }
    }
}