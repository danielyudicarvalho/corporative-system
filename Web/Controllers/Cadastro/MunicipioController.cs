namespace MVC.Controllers.Cadastro
{
    using Business.Logic.Cadastro;
    using Architecture;
    using System.Web.Mvc;
    using Domain.Logic.Entities;
    using System.Linq;

    public class MunicipioController : BaseController
    {
        private readonly MunicipioBusiness business;

        public MunicipioController()
        {
            business = new MunicipioBusiness();
        }

        [AllowAnonymous]
        public JsonResult ObterPorUnidadeFederativaID(int unidadeFederativaID)
        {
            var retorno = business.ObterPorUnidadeFederativaID(unidadeFederativaID).AsEnumerable().Select(x => new Select2 { id = x.MunicipioID, text = x.Nome });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }
    }
}