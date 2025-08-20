using Application.ViewModel.Cadastro.Valor;

namespace MVC.Controllers.Cadastro
{
    using Architecture;
    using Business.Logic.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using global::AutoMapper;
    using System.Linq;
    using System.Web.Mvc;

    public class ValorController : BaseController
    {
        private readonly ValorBusiness business = new ValorBusiness();
        private readonly TipoBusiness tipoBusiness = new TipoBusiness();

        private const string controller = "Valor";

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            return View("~/Views/Cadastro/Valor/Inserir.cshtml", new ValorViewModel { Tipos = tipoBusiness.ObterTodos().Select(t => new SelectListItem { Value = t.TipoID.ToString(), Text = t.Descricao }), ValorID = business.ObterUltimoValor() + 1 });
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(ValorViewModel vm)
        {
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Valor>(vm);
            business.Inserir();
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index", "Home");

            vm.Tipos = tipoBusiness.ObterTodos().Select(t => new SelectListItem { Value = t.TipoID.ToString(), Text = t.Descricao, Selected = t.TipoID == vm.TipoID });
            return View("~/Views/Cadastro/Valor/Inserir.cshtml", vm);
        }
    }
}