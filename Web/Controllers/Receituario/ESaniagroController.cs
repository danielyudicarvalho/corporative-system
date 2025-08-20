using Domain.Logic.Entities.Poco.Autenticacao;

namespace MVC.Controllers.Receituario
{
    using Architecture;
    using Domain.Logic.Entities.Poco.ESaniagro.AgrotoxicoCulturas;
    using Domain.Logic.Entities.Poco.ESaniagro.PragasDiagnosticos;
    using Domain.Logic.Entities.Poco.ESaniagro.Produtos;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading.Tasks;
    using System.Web.Mvc;

    public class ESaniagroController : BaseController
    {
        private static bool CustomValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors error)
        {
            return true;
        }

        public async Task<Token> ObterToken()
        {
            Token token = null;
            using (var httpClient = new HttpClient())
            {
                List<KeyValuePair<string, string>> postData;
                postData = new List<KeyValuePair<string, string>>();
                postData.Add(new KeyValuePair<string, string>("pessoa", "15417520000171")); // cnpj do crea
                postData.Add(new KeyValuePair<string, string>("chave", WebConfig.UrlWsESaniagroTokenChave));
                postData.Add(new KeyValuePair<string, string>("grant_type", "password"));

                using (var content = new FormUrlEncodedContent(postData))
                {
                    content.Headers.Clear();
                    content.Headers.Add("Content-Type", "application/x-www-form-urlencoded");

                    HttpResponseMessage response = await httpClient.PostAsync(WebConfig.UrlWsESaniagroToken, content);

                    token = await response.Content.ReadAsAsync<Token>();
                }
            }

            return token;
        }

        public async Task<ActionResult> ObterCulturas()
        {
            var model = new List<Cultura>();

            using (var client = new HttpClient())
            {
                ServicePointManager.ServerCertificateValidationCallback += CustomValidation;
                var token = await ObterToken();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.access_token);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(WebConfig.UrlWsIagroAgrotoxicoCulturasCULTURAS);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<object>();
                    if (result != null)
                    {
                        var r =
                            JsonConvert.DeserializeObject<RetornoAgrotoxicoCulturas>(result.ToString()
                                .Replace("data", "Culturas"));
                        model = r.Culturas;
                    }
                }
                else
                    return new ErrorResult("Falha");
            }

            return Json(new SelectList(model, "Id", "Nome"), JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ObterDiagnosticos(int culturaID)
        {
            var model = new List<PragaDiagnostico>();

            using (var client = new HttpClient())
            {
                ServicePointManager.ServerCertificateValidationCallback += CustomValidation;
                var token = await ObterToken();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.access_token);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(string.Format(WebConfig.UrlWsIagroAgrotoxicoCulturasPRAGASDIAGNOSTICOS, culturaID));

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<object>();
                    if (result != null)
                    {
                        var r = JsonConvert.DeserializeObject<RetornoPragasDiagnosticos>(result.ToString().Replace("data", "PragasDiagnosticos"));
                        model = r.PragasDiagnosticos;
                    }
                }
                else
                    return new ErrorResult("Falha");
            }
            
            return Json(model, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> ObterProdutos(int culturaID, int pragaID)
        {
            var model = new List<Produtos>();

            using (var client = new HttpClient())
            {
                ServicePointManager.ServerCertificateValidationCallback += CustomValidation;
                var token = await ObterToken();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.access_token);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(string.Format(WebConfig.UrlWsIagroAgrotoxicoCulturasPRODUTOS, culturaID, pragaID));

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<object>();
                    if (result != null)
                    {
                        var r = JsonConvert.DeserializeObject<RetornoProdutos>(result.ToString().Replace("data", "Produtos"));
                        model = r.Produtos;
                    }
                }
                else
                    return new ErrorResult("Falha");
            }

            return Json(new SelectList(model, "ProdutoID", "NomeComercialProduto"), JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> ObterClasseAgronomicaClasseToxicologicaModalidade(int culturaID, int diagnosticoID, int produtoID)
        {
            Produtos = null;

            using (var client = new HttpClient())
            {
                ServicePointManager.ServerCertificateValidationCallback += CustomValidation;
                var token = await ObterToken();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.access_token);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(string.Format(WebConfig.UrlWsIagroAgrotoxicoCulturasPRODUTOS, culturaID, diagnosticoID));

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<object>();
                    if (result != null)
                    {
                        var r = JsonConvert.DeserializeObject<RetornoProdutos>(result.ToString().Replace("data", "Produtos"));
                        var p = r.Produtos.First(x => x.ProdutoID == produtoID);
                        Produtos = p;

                        return Json(p, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                    return new ErrorResult("Falha");
            }

            return Json("", JsonRequestBehavior.AllowGet);
        }

        private Produtos Produtos
        {
            set { Session["ProdutosReceitaAgronomica"] = value; }
        }
    }
}