using Business.Logic.Cadastro;
using Business.Logic.Cadastro.ProfissionalSistema;
using Commons.Util;
using Domain.Logic.Entities;
using MVC.Architecture;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace MVC.Controllers.Cadastro
{
    public class TituloProfissionalController : BaseController
    {
        private TituloProfissionalBusiness _business;
        protected TituloProfissionalBusiness business { get { return _business ?? (_business = new TituloProfissionalBusiness()); } }

        private ProfissionalTituloBusiness _profissionalTituloBusiness;
        protected ProfissionalTituloBusiness profissionalTituloBusiness { get { return _profissionalTituloBusiness ?? (_profissionalTituloBusiness = new ProfissionalTituloBusiness()); } }

        [AllowAnonymous]
        public JsonResult Select2QueryTituloProfissional(Select2Query query)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            query.q = query.q.RemoveMascara();
            if (query != null && !string.IsNullOrWhiteSpace(query.q))
                retorno = business.ObterTodosAtivos()
                                  .Where(x => x.TituloMasculino.Contains(query.q.ToLower()))
                                  .OrderBy(x => x.TituloMasculino)
                                  .AsEnumerable()
                                  .Select(x => new Select2
                                  {
                                      id = x.TituloProfissionalID.ToString(),
                                      text = x.TituloMasculino
                                  });

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult ObterTitulosProfissionalExistentesEmCurriculoValidosParaDivulgacao(int municipioID)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            var titulos = profissionalTituloBusiness.ObterTitulosCurriculosValidos(municipioID);            
            return Json(new SelectList(titulos, "TituloProfissionalID", "TituloMasculino"), JsonRequestBehavior.AllowGet);            
        }
    }
}