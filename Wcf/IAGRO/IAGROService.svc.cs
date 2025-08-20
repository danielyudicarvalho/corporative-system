using Commons.Log;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using Wcf.Architecture;
using Wcf.DataContract.IAGROService.AgrotoxicoCulturas;

namespace Wcf.IAGRO
{
    public class IAGROService : ServicoBase, IIAGROService
    {
        // listagem dos serviços
        // https://hom.servicos.efazenda.ms.gov.br/dev-api-esaniagro/swagger/ui/index

        private string UrlWsIagroAgrotoxicoCulturas
        {
            get { return ConfigurationManager.AppSettings["urlWsIagroAgrotoxicoCulturas"]; }
        }

        private const string tagServico = "IAGRO";

        private static bool CustomValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors error)
        {
            return true;
        }

        public ConsultaCulturas ConsultaCulturas(string sysKey)
        {
            var retorno = new ConsultaCulturas();

            if (!ValidarSysKey(tagServico, sysKey))
            {
                retorno.EhValido = false;
                retorno.Mensagem = Mensagem;
                return retorno;
            }

            try
            {
                using (var client = new HttpClient())
                {
                    ServicePointManager.ServerCertificateValidationCallback += CustomValidation;

                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage response = client.GetAsync(UrlWsIagroAgrotoxicoCulturas).Result;
                    response.EnsureSuccessStatusCode();

                    var r = response.Content.ReadAsAsync<object>();
                    var rac = JsonConvert.DeserializeObject<RetornoAgrotoxicoCulturas>(r.Result.ToString());
                    
                    if (rac == null)
                    {
                        retorno.EhValido = false;
                        retorno.Mensagem = "Erro ao consultar as Culturas na IAGRO!";
                        return retorno;
                    }

                    if (rac.Status.Codigo == 200) // 200 = OK
                    {
                        retorno.EhValido = true;
                        retorno.Culturas = rac.Culturas;                        
                    }
                    else
                    {
                        retorno.EhValido = false;
                        retorno.Mensagem = "Erro ao consultar as Culturas na IAGRO! - Msg de retorno da IAGRO: " + rac.Status.Mensagem;
                    }
                }
            }
            catch (Exception ex)
            {
                retorno = new ConsultaCulturas
                {
                    EhValido = false,
                    Mensagem = "Erro ao consultar as Culturas na IAGRO!"
                };
                new NLogLogger().Error(ex);
            }

            return retorno;
        }
    }
}