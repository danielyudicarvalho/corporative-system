namespace MVC.Controllers.Administracao
{
    using Application.Interfaces.Modules.Administracao;
    using Application.ViewModel.Administracao;
    using Architecture;
    using System;
    using System.Net;
    using System.Web.Mvc;

    public class PainelControleController : BaseController
    {
        private const string controller = "PainelControle";
        private readonly IPainelControleWbsApplication _painelControleWbsApp;

        public PainelControleController(IPainelControleWbsApplication painelControleWbsApp)
        {
            _painelControleWbsApp = painelControleWbsApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PainelControleViewModel
            {
                Wbs = _painelControleWbsApp.ObterAtivos(),
                EnderecoWbs = WebConfig.EnderecoWbs,
                UrlWsIagroAgrotoxicoCulturasCULTURAS = WebConfig.UrlWsIagroAgrotoxicoCulturasCULTURAS,
                UrlWsIagroAgrotoxicoCulturasPRAGASDIAGNOSTICOS = WebConfig.UrlWsIagroAgrotoxicoCulturasPRAGASDIAGNOSTICOS,
                UrlWsIagroAgrotoxicoCulturasPRODUTOS = WebConfig.UrlWsIagroAgrotoxicoCulturasPRODUTOS
            };
            return View("~/Views/Administracao/PainelControle/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public bool VerificarSeServicoEstaRespondendo(string url)
        {
            bool servicoEstaRespondendo;

            try
            {
                var myRequest = (HttpWebRequest)WebRequest.Create(url);
                var response = (HttpWebResponse)myRequest.GetResponse();

                servicoEstaRespondendo = response.StatusCode == HttpStatusCode.OK;
            }
            catch (Exception)
            {
                servicoEstaRespondendo = false;
            }

            return servicoEstaRespondendo;
        }
    }
}