namespace MVC.Controllers.Financeiro.Boleto
{
    using Application.ViewModel.Financeiro.Boleto;
    using Architecture;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto;
    using Microsoft.Ajax.Utilities;
    using Newtonsoft.Json;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Security.Authentication;
    using System.Security.Cryptography.X509Certificates;
    using System.Text;
    using System.Threading.Tasks;
    using System.Web.Mvc;

    public partial class BoletoController
    {
        [PermissaoAcesso("BoletosEmAberto", controller)]
        public ActionResult BoletosEmAberto(int? id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

            var viewModel = new BoletosEmAbertoCartaoViewModel { Id = id} ;

            viewModel.Boletos = _boletoApp.ObterBoletosEmAberto(id,UsuarioLogado);            

            return View("~/Views/Financeiro/Boleto/EmAbertoPagamentoCartao.cshtml",viewModel);
            
        }


        [PermissaoAcesso("BoletosEmAberto", controller), HttpPost]
        public async Task<ActionResult> SimularPagamentoCartaoAsteroide(BoletosEmAbertoCartaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Boletos = _boletoApp.ObterBoletosEmAberto(viewModel.Id,UsuarioLogado);            

            if (!viewModel.ValidarSelecao())
            {                
                EmiteMensagem(viewModel.ObterMensagens());
                return View("~/Views/Financeiro/Boleto/EmAbertoPagamentoCartao.cshtml", viewModel);
            }

            

            viewModel.Boletos = viewModel.Boletos.Where(x=> viewModel.BoeltosSelecionados.Any(b=> b ==  x.BoletoID)).ToList();
            viewModel.Boletos.ForEach(b => b.LinhaDigitavel = _boletoNetApp.GerarBoletoBancario(b.BoletoID, UsuarioLogado)?.Boleto?.CodigoBarra?.LinhaDigitavel);


            BoletoNet.Boleto teste = new BoletoNet.Boleto();
            teste.CodigoBarra.LinhaDigitavel = viewModel.Boletos.First().linha_digitavel;
            var n = teste.CodigoBarra.LinhaDigitavel.Split(' ');
            RetornoAsteroide retorno;

            var str = JsonConvert.SerializeObject(viewModel.Boletos);
            using (var httpClient = new HttpClient(new HttpClientHandler { SslProtocols = SslProtocols.Tls12 }))
            {
                ServicePointManager.ServerCertificateValidationCallback += CustomValidation;

                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("f0b30dc8-1eb4-48f3-bbea-c2e964d5ca1d");
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));                
                var content = new StringContent(str.ToString(), Encoding.UTF8, "application/json");
                HttpResponseMessage response = await httpClient.PostAsync("https://app.parcelamentodemultas.com.br/consulta-crea-ms", content);
                if(response.IsSuccessStatusCode)
                    retorno = await response.Content.ReadAsAsync<RetornoAsteroide>();
                else
                  return View("~/Views/Financeiro/Boleto/EmAbertoPagamentoCartao.cshtml", viewModel);
            }

            return Redirect(retorno.url);
        }


        private static bool CustomValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors error)
        {
            return true;
        }

    }
}