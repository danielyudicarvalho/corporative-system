namespace AtualizarRNPProfissional
{
    using System;
    using System.Configuration;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Web.Script.Serialization;
    using Commons.Log;
    using MVC.ConsultaRnpService;
    public class AtualizarService
    {
        private readonly ILogger logger;
        private readonly string chaveAcesso;
        public AtualizarService(ILogger logger, string chaveAcesso)
        {
            this.logger = logger;
            this.chaveAcesso = chaveAcesso;
        }
        public async void Atualizar()
        {
            var retorno = new RetornoBase();
            try
            {
                string UrlAtualizarRnp = ConfigurationManager.AppSettings["EnderecoWbs"] + $"/Confea/Api/ProfissionalService.svc/AtualizarRNP?chaveAcesso={chaveAcesso}";
                using (var client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage();
                    request.RequestUri = new Uri(UrlAtualizarRnp);
                    request.Method = HttpMethod.Get;
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage response = client.GetAsync(UrlAtualizarRnp).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var ret = await response.Content.ReadAsStringAsync();
                        JavaScriptSerializer JSserializer = new JavaScriptSerializer();
                        retorno = JSserializer.Deserialize<RetornoBase>(ret.ToString());
                    }
                    else
                        retorno.Mensagem = "ERRO API Atualizar RNP: Não foi possível obter resposta.";
                }
            }
            catch (Exception e)
            {
                logger.Error(e);
            }
        }
    }
}
