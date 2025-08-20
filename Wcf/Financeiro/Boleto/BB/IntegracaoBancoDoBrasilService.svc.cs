namespace Wcf.Financeiro.Boleto.BB
{
    using System.Configuration;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Architecture;
    using Commons.Log;
    using Domain.Logic.Entities.Poco.Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;
    public partial class IntegracaoBancoDoBrasilService : ServicoBase, IIntegracaoBancoDoBrasilService
    {
        private string urlAcessoWbsCrea => "TransmitirBoletos";
        private readonly ITransmitirBoletoApplication transmitirBoletoApp;
        private readonly IUsuarioWbsApplication _usuarioWbsApp;
        private readonly ILogger _logger;
        private readonly IBoletoBancoBrasilLogApiApplication _boletoBancoBrasilLogApiApp;
        private readonly IBoletoBancoBrasilListaApplication _boletoBancoBrasilListaApp;
        private readonly IBoletoApplication _boletoApp;
        private string urlTokenBancoDoBrasil => ConfigurationManager.AppSettings["UrlTokenBancoDoBrasil"];
        private string urlApiBancoDoBrasil => ConfigurationManager.AppSettings["UrlApiBancoDoBrasil"];
        private string credencial => ConfigurationManager.AppSettings["CredencialBancoDoBrasil"];
        private string developer_application_key => ConfigurationManager.AppSettings["Developer_application_key_BancoDoBrasil"];
        private string urlApiBancoDoBrasilResgistraBoletos => $"{urlApiBancoDoBrasil}?gw-dev-app-key={developer_application_key}";
        private string urlApiBancoDoBrasilListaBoletos => $"{urlApiBancoDoBrasil}?gw-dev-app-key={developer_application_key}";
        private string urlApiBancoDoBrasilBaixarBoleto(string nossoNumero) => $"{urlApiBancoDoBrasil}/{nossoNumero}/baixar?gw-dev-app-key={developer_application_key}";

        public IntegracaoBancoDoBrasilService(ITransmitirBoletoApplication transmitirBoletoApp, IUsuarioWbsApplication usuarioWbsApp, IBoletoBancoBrasilLogApiApplication boletoBancoBrasilLogApiApp,
            IBoletoBancoBrasilListaApplication boletoBancoBrasilListaApp, ILogger logger, IBoletoApplication boletoApp)
        {
            this.transmitirBoletoApp = transmitirBoletoApp;
            _usuarioWbsApp = usuarioWbsApp;
            _logger = logger;
            _boletoBancoBrasilLogApiApp = boletoBancoBrasilLogApiApp;
            _boletoBancoBrasilListaApp = boletoBancoBrasilListaApp;
            _boletoApp = boletoApp;
        }
        private async Task<Token> ObterToken()
        {
            //confie em qualquer certificado
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credencial);

                    var postData = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("grant_type", "client_credentials"),
                        new KeyValuePair<string, string>("scope", "cobrancas.boletos-info cobrancas.boletos-requisicao")
                    };

                    using (var content = new FormUrlEncodedContent(postData))
                    {
                        var response = await httpClient.PostAsync(urlTokenBancoDoBrasil, content);
                        return await response.Content.ReadAsAsync<Token>();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return null;
            }
        }
        private void ConfigurarClientParaRequisicao(HttpClient httpClient, string token)
        {
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }
    }
}