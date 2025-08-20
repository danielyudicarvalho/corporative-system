namespace MVC.Controllers.Receituario
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Business.Logic.Receiturario;
    using Commons.Util;
    using Core.Logic;
    using Architecture;

    public class CulturaController : BaseController
    {
        private CulturaBusiness _business;
        private CulturaBusiness business => _business ?? (_business = new CulturaBusiness());
        private const string controller = "Cultura";

        [AllowAnonymous]
        public JsonResult Select2QueryCultura(Select2Query param)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            if (!string.IsNullOrWhiteSpace(param?.q.RemoveMascara()))
            {
                param.q = param.q.RemoveMascara();
                retorno = business.ObterTodasAtivas().AsEnumerable().Where(s => s.Nome.ToLower().Contains(param.q.ToLower())).OrderBy(s => s.Nome).Select(s => new Select2
                {
                    id = s.CodigoCulturaIagroID,
                    text = s.Nome
                });
            }
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }
    }
}