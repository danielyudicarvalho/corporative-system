using MVC.Architecture;
using System.Web.Mvc;

namespace MVC.Controllers
{
    public class ErroController : BaseController
    {
        public ActionResult NaoEhRequisicaoJson()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult NavegadorNaoSuportado()
        {
            return View();
        }
        [AllowAnonymous]
        public ActionResult ErroFatal(string url)
        {
            return View();
        }
        [AllowAnonymous]
        public ActionResult RecursoDesconhecido(string url)
        {
            return View();
        }

        public ActionResult PaginaVersaoNaoConfere(string url)
        {
            return View();
        }
    }
}