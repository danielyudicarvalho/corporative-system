using System.Linq;
using System.Web.Mvc;
using Application.Interfaces.Modules.GestaoPessoal.Holerite;
using Application.Interfaces.Modules.GestaoPessoal.VetorRH;
using Application.ViewModel.GestaoPessoal.Holerite;
using Domain.Logic.Entities;
using MVC.Architecture;

namespace MVC.Controllers.GestaoPessoal.Holerite
{
    public class HoleriteController : BaseController
    {
        private const string controller = "Holerite";
        private readonly ICodigoCalculoApplication codigoCalculoApp;
        private readonly IHoleriteApplication holeriteApp;

        public HoleriteController(ICodigoCalculoApplication codigoCalculoApp, IHoleriteApplication holeriteApp)
        {
            this.codigoCalculoApp = codigoCalculoApp;
            this.holeriteApp = holeriteApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new HoleriteViewModel();
            viewModel.AtribuirAnos(codigoCalculoApp.ObterAnosPorCpf(UsuarioLogado.CPF));
            viewModel.Codigos = codigoCalculoApp.ObterPorCpfEAno(UsuarioLogado.CPF, viewModel.Ano ?? 0);

            return View("~/Views/GestaoPessoal/Holerite/Index.cshtml",viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult GerarHolerite(HoleriteViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            LimparRelatorioDaSessao();

            holeriteApp.ValidarImpressaoHolerite(viewModel, UsuarioLogado);
            if (!holeriteApp.Entidade.EhValido)
                return AlertErro(holeriteApp.Entidade.ObterMensagens());

            AdicionarRelatorioNaSessao(holeriteApp.EmitirRelatorioHolerite(viewModel, UsuarioLogado));

            return PartialView("_ImprimirRelatorio");
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterCodigoCalculo(int ano)
        {
            var retorno = codigoCalculoApp.ObterPorCpfEAno(UsuarioLogado.CPF, ano).Select(x => new Select2 { text = x.Descricao, id = x.CodigoCalculoID.ToString()});
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

    }
}