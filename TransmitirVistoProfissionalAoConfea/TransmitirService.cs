namespace TransmitirVistoProfissionalAoConfea
{
    using Commons.Log;
    using System;
    using System.Configuration;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Web.Script.Serialization;
    using WCFTransmitirVistoProfissionalAoConfea;


    public class TransmitirService
    {
        private readonly ILogger _logger;
        private readonly string _chaveAcesso;

        private string EnderecoWbs
        {
            get { return ConfigurationManager.AppSettings["EnderecoWbs"]; }
        }

        public TransmitirService(ILogger logger, string chaveAcesso)
        {
            _logger = logger;
            _chaveAcesso = chaveAcesso;
        }

        public async void Transmitir()
        {
            var retorno = new RetornoBase();
            try
            {
                string UrlTrasmitirVisto = ConfigurationManager.AppSettings["EnderecoWbs"] + $"/Confea/Api/EnviarProfissionalVistoAoConfeaService.svc/Transmitir?chaveAcesso={_chaveAcesso}";
                using (var client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage();
                    request.RequestUri = new Uri(UrlTrasmitirVisto);
                    request.Method = HttpMethod.Get;
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage response = client.GetAsync(UrlTrasmitirVisto).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var ret = await response.Content.ReadAsStringAsync();
                        JavaScriptSerializer JSserializer = new JavaScriptSerializer();
                        retorno = JSserializer.Deserialize<RetornoBase>(ret);
                    }
                    else
                        retorno.Mensagem = "ERRO API Trasmitir Visto: Não foi possível obter resposta.";
                }
            }
            catch (Exception e)
            {
                _logger.Error(e);
            }

            //try
            //{
            //    var enviar = new EnviarProfissionalVistoAoConfeaClient();
            //    var retorno = await enviar.TransmitirAsync(_chaveAcesso);
            //    if (retorno.EhValido) _logger.Info(retorno.Mensagem);
            //}
            //catch (Exception e)
            //{
            //    _logger.Error(e);
            //}

        }
    }
}