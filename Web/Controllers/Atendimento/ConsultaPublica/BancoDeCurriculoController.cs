namespace MVC.Controllers.Atendimento.ConsultaPublica
{
    using Business.Logic.Cadastro;
    using Business.Logic.Cadastro.Curriculo;
    using Domain.Logic.Entities.Cadastro.Curriculo;
    using global::AutoMapper;
    using Architecture;
    using System.Linq;
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.Curriculo;
    using Application.Interfaces.Modules.Administracao;

    [AllowAnonymous]
    public class BancoDeCurriculoController : BaseController
    {
        private readonly IVersaoApplication _versaoApplication;

        public BancoDeCurriculoController(IVersaoApplication versaoApplication)
        {
            _versaoApplication = versaoApplication;
        }

        public ActionResult Index()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var viewModel = new ConsultaPublicaCurriculoViewModel();
            var municipios = new MunicipioBusiness().ObterMunicipiosCurriculosValidos();

            viewModel.Municipios = municipios.Select(x => new SelectListItem
            {
                Text = x.Nome,
                Value = x.MunicipioID.ToString()
            }).ToList();

            return View("~/Views/Atendimento/ConsultaPublica/BancoDeCurriculo/ConsultaCurriculo.cshtml", viewModel);
        }

        [HttpPost]
        public ActionResult PesquisarCurriculo(ConsultaPublicaCurriculoViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var business = new ConsultaPublicaCurriculoBusiness();
            business.Entidade = Mapper.Map<ConsultaPublicaCurriculo>(viewModel);
            business.ConsultarRandomicamente(ValorCaptcha, viewModel.ValorCaptcha);

            if (!business.EhValido)
                return AlertErro(business.ObterMensagens());

            viewModel.Curriculos = business.Curriculos.ToList();
            viewModel.QtdItens = viewModel.Curriculos.Count;
            return View("~/Views/Atendimento/ConsultaPublica/BancoDeCurriculo/_ResultadoConsulta.cshtml", viewModel);
        }
    }
}