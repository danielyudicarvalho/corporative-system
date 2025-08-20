namespace MVC.Controllers.Cadastro.RenovacaoTerco
{
    using Application.ViewModel.Cadastro.RenovacaoTerco.EntidadeClasse;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro.RenovacaoTerco;
    using System.Linq;
    using System.Web.Mvc;

    public class EntidadeClasseCalendarioRenovacaoTercoController : BaseController
    {
        private const string controller = "CalendarioRenovacaoTerco";
        private readonly EntidadeClasseCalendarioRenovacaoTercoBusiness _business;

        public EntidadeClasseCalendarioRenovacaoTercoController()
        {
            _business = new EntidadeClasseCalendarioRenovacaoTercoBusiness();
        }

        [PermissaoAcesso("Associar", controller)]
        public ActionResult Associar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var calendario = _business.ObterCalendarioRenovacaoTerco(id);
            if (!_business.EhValido)
            {
                EmiteMensagem(_business.ObterMensagens());
                return RedirectToAction("Index", "CalendarioRenovacaoTerco");
            }

            var viewModel = Mapper.Map<EntidadeClasseCalendarioRenovacaoTercoViewModel>(calendario);
            viewModel.ConfigurarParaAssociar(calendario.EntidadesDeClasseAtivas.ToList(), _business.ObterEntidadesClasse(), calendario.EntidadesDeClasseAtivas.Select(e => e.EntidadeClassePessoaID).ToList());
            return View("~/Views/Cadastro/RenovacaoTerco/EntidadeClasse/Associar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Associar", controller)]
        public ActionResult Associar(EntidadeClasseCalendarioRenovacaoTercoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Associar(viewModel.EntidadesSelecionadas, viewModel.CalendarioRenovacaoTercoID);

            EmiteMensagem(_business.ObterMensagens());

            if (_business.EhValido) return RedirectToAction("Index", "CalendarioRenovacaoTerco");

            var calendario = _business.ObterCalendarioPorID(viewModel.CalendarioRenovacaoTercoID);
            var selecionadas = viewModel.EntidadesSelecionadas;
            viewModel.ConfigurarParaAssociar(calendario.EntidadesDeClasseAtivas.ToList(), _business.ObterEntidadesClasse(), selecionadas);
            return View("~/Views/Cadastro/RenovacaoTerco/EntidadeClasse/Associar.cshtml", viewModel);
        }
    }
}