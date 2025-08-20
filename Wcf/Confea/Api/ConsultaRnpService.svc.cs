namespace Wcf.Confea.Api
{
    using System;
    using System.Net.Http;
    using System.Configuration;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using DataContract.ConfeaService;
    using Newtonsoft.Json;
    using Wcf.Architecture;
    using Commons.Util;
    using Application.Interfaces.Modules.Autenticacao;

    public class ConsultaRnpService : ServicoBase, IConsultaRnpService
    {
        private readonly IUsuarioWbsApplication usuarioWbsApp;

        private const string url = "Confea/Api/ConsultaRnpService.svc/ConsultaRNP";

        private string UrlConfeaApi
        {
            get { return ConfigurationManager.AppSettings["UrlConfeaApi"]; }
        }
        private string ChaveDeAcessoConfeaApi
        {
            get { return ConfigurationManager.AppSettings["ChaveDeAcessoConfeaApi"]; }
        }

        private string urlApiConfeaProfissionaisListar => $"{UrlConfeaApi}/Profissionais/Listar";

        public ConsultaRnpService(IUsuarioWbsApplication usuarioWbsApp)
        {
            this.usuarioWbsApp = usuarioWbsApp;
        }

        public async Task<ConsultaRnp> ConsultaRNP(string chaveAcesso, string cpf)
        {
            var retorno = new ConsultaRnp();

            ValidarCamposConsulta(retorno, cpf);
            if (!retorno.EhValido) return retorno;

            retorno.EhValido = false;
            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, url);
            if (!validacao.EhValido)
            {
                retorno.Mensagem = "Acesso Não Autorizado!";
                return retorno;
            }

            try
            {
                using (var client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage();

                    request.RequestUri = new Uri(urlApiConfeaProfissionaisListar);
                    request.Method = HttpMethod.Post;
                    request.Headers.Add("tokenAcesso", ChaveDeAcessoConfeaApi);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    string prfProfissionalFilter = "{\"sisIdtPrfNroCpf\":\"" + cpf.RemoveMascara() + "\"}";

                    request.Content = new StringContent(prfProfissionalFilter, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.SendAsync(request);

                    if (response.IsSuccessStatusCode)
                    {
                        var obj = response.Content.ReadAsAsync<object>();
                        var res = JsonConvert.SerializeObject(obj);
                        dynamic result = JsonConvert.DeserializeObject(res.ToString());

                        var entidade   = result.Result.entidade; //entidade é um array
                        bool houveErro = result.Result.houveErro;
                        var mensagens  = result.Result.mensagens; //mensagens é um array

                        var totalEntidade = 0;
                        foreach (var e in entidade)
                            totalEntidade++;

                        if (totalEntidade > 0)
                        {
                            retorno.EhValido = true;
                            retorno.Cpf  = entidade[0].sisIdtPrfNroCpf.ToString();
                            retorno.Nome = entidade[0].nme.ToString();
                            retorno.Rnp  = entidade[0].prfCadCodRnp.ToString();
                        }
                        else
                        {
                            retorno.Mensagem = $"Profissional com CPF:{cpf} não foi encontrado.";
                            foreach (var msg in mensagens)
                                retorno.Mensagem += msg.descricao;
                        }
                    }
                    else
                    {
                        retorno.Mensagem = "ERRO API CONFEA: Não foi possível obter resposta.";
                    }
                }
            }
            catch (Exception ex)
            {
                retorno.Mensagem = $"ERRO API CONFEA: Não foi possível obter resposta. Exception: {ex}";
            }
            return retorno;
        }

        private void ValidarCamposConsulta(ConsultaRnp retorno, string cpf)
        {
            if (string.IsNullOrEmpty(cpf))
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Informe o CPF!";
            }
        }
    }
}