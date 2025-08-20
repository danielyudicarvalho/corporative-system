namespace MVC.Controllers.Cadastro
{
    using Architecture;
    using Business.Logic.Cadastro;
    using Domain.Logic.Entities;
    using System.Web.Mvc;

    public class CursoController : BaseController
    {
        private CursoBusiness _business;
        private CursoBusiness business => _business ?? (_business = new CursoBusiness());

        [AllowAnonymous]
        public JsonResult Select2QueryCurso(Select2Query param)
        {
            return Json(business.Select2QueryCurso(param), JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult Select2QueryCursoInstituicaoCampus(int instituicaoCampusID, string nomeCurso)
        {
            return Json(business.Select2QueryCursoInstituicaoCampus(instituicaoCampusID, nomeCurso), JsonRequestBehavior.AllowGet);
        }
    }
}