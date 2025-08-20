using Application.ViewModel.Cadastro.Valor;

namespace MVC.Controllers.Cadastro
{
    using Architecture;
    using Business.Logic.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using global::AutoMapper;
    using System.Web.Mvc;

    public class TipoController : BaseController
    {
        private readonly TipoBusiness business = new TipoBusiness();
        private const string controller = "Tipo";

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            return View("~/Views/Cadastro/Tipo/Inserir.cshtml", new TipoViewModel { TipoID = business.ObterUltimoTipo() + 1 });
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(TipoViewModel vm)
        {
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Tipo>(vm);
            business.Inserir();
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index", "Home");

            return View("~/Views/Cadastro/Tipo/Inserir.cshtml", vm);
        }
    }
}