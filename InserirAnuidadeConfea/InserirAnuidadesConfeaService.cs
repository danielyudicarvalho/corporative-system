namespace InserirAnuidadeConfea
{
    using System.Configuration;
    using Commons.Log;
    using WCFAnuidade;
    using System;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Web.Script.Serialization;

    public class InserirAnuidadesConfeaService
    {
        
        private string chaveDeAcessoWbs => ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"];
        private string chaveDeAcessoConfea => ConfigurationManager.AppSettings["ChaveDeAcessoConfea"];
        private string EnderecoWbs => ConfigurationManager.AppSettings["EnderecoWbs"];

        private readonly ILogger logger;

        public InserirAnuidadesConfeaService(ILogger logger)
        {
            this.logger = logger;
        }

        public async void InserirAnuidadesConfea()
        {
            var retorno = new RetornoBase();
            try
            {
                string UrlInserirAnuidades = $"{ConfigurationManager.AppSettings["EnderecoWbs"]}/Confea/Api/InserirAnuidadeConfeaService.svc/InserirAnuidade?chaveAcesso={chaveDeAcessoWbs}";
                using (var client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage();
                    request.RequestUri = new Uri(UrlInserirAnuidades);
                    request.Method = HttpMethod.Get;
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage response = client.GetAsync(UrlInserirAnuidades).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var ret = await response.Content.ReadAsStringAsync();
                        JavaScriptSerializer JSserializer = new JavaScriptSerializer();
                        retorno = JSserializer.Deserialize<RetornoBase>(ret.ToString());
                        logger.Info(retorno.Mensagem);
                    }
                    else
                    {
                        retorno.Mensagem = "ERRO API Inserir Anuidades: Não foi possível Obter Resposta.";
                        logger.Error(retorno.Mensagem);
                    }
                }
            }
            catch (Exception e)
            {
                logger.Error(e);
            }

            //try
            //{
            //    var client = new AnuidadeEmpresaProfissionalServiceClient();
            //    client.InserirAnuidadesConfeaAsync(chaveDeAcessoWbs, chaveDeAcessoConfea);
            //}
            //catch (Exception ex)
            //{
            //    logger.Error($"Não foi possível inserir a(s) anuidade(S) recebida(s) do confea. Erro: {ex.InnerException?.Message ?? ex.Message}!");
            //}
        }
    }
}