namespace MVC.Controllers.Administracao
{
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Cadastro;
    using Application.ViewModel.Administracao.Area.Manutencao;
    using Architecture;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Administracao;
    public partial class AreaController : BaseController
    {
        private const string controller = "Area";
        private readonly IConsultaAreaApplication consultaAreaApp;
        private readonly IAreaApplication areaApp;
        private readonly IMunicipioApplication municipioApp;
        private readonly ICargoApplication cargoApp;

        public AreaController(IConsultaAreaApplication consultaAreaApp, IAreaApplication areaApp, IMunicipioApplication municipioApp, ICargoApplication cargoApp)
        {
            this.consultaAreaApp = consultaAreaApp;
            this.areaApp = areaApp;
            this.municipioApp = municipioApp;
            this.cargoApp = cargoApp;
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, ConsultaAreaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            areaApp.Cancelar(id, UsuarioLogado);
            EmiteMensagem(areaApp.Entidade.ObterMensagens());
            return PartialView("~/Views/Administracao/Area/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }
    }
}