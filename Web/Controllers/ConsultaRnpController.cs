using Commons.Log;
using MVC.Architecture;
using MVC.ConsultaRnpService;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace MVC.Controllers
{
    public abstract class ConsultaRnpController : BaseController
    {
        protected ConsultaRnp ObterRnp(string cpf)
        {
            var retorno = new ConsultaRnp();
            retorno.EhValido = false;
            try
            {
                string UrlConsultaRNP = $"{Configuracao.EnderecoWbs}/Confea/Api/ConsultaRnpService.svc/ConsultaRNP?chaveAcesso={Configuracao.ChaveDeAcessoUsuarioWbsCrea}&cpf={cpf}";
                using (var client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage();
                    request.RequestUri = new Uri(UrlConsultaRNP);
                    request.Method = HttpMethod.Get;
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage response = client.GetAsync(UrlConsultaRNP).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var ret = response.Content.ReadAsAsync<object>();
                        retorno = JsonConvert.DeserializeObject<ConsultaRnp>(ret.Result.ToString());
                    }
                    else
                        retorno.Mensagem = "ERRO API Consulta RNP: Não foi possível obter resposta.";
                }
            }
            catch (Exception ex)
            {
                retorno.Mensagem = "Consulta RNP indisponível no momento.";
                new NLogLogger().Error(ex);
            }
            return retorno;
        }
    }
}