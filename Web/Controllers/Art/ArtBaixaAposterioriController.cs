namespace MVC.Controllers.Art
{
    using Architecture;
    using Business.Logic.DepartamentoAssessoriaTecnica.Processo;
    using Business.Logic.Galera;
    using System.Web.Mvc;

    public class ArtBaixaAposterioriController : BaseController
    {
        private readonly ProcessoBusiness _processoBusiness;

        public ArtBaixaAposterioriController()
        {
            _processoBusiness = new ProcessoBusiness();
        }

        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoBusiness.UsuarioLogado = UsuarioLogado;
            _processoBusiness.BaixarArtsAposteriore();
            EmiteMensagem(_processoBusiness.ObterMensagens());

            var artGaleraBusiness = new ArtGaleraBusiness();
            artGaleraBusiness.BaixarArtGalera();
            EmiteMensagem(artGaleraBusiness.ObterMensagens());
            return View("~/Views/Art/BaixaArt/Index.cshtml");
        }
    }
}