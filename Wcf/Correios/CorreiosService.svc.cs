namespace Wcf.Correios
{
    using AutoMapper;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.Entities.Poco.Autenticacao;
    using System.Configuration;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;
    using Wcf.Architecture;
    using Wcf.CorreiosAtendeClienteService;
    using Wcf.DataContract.CorreiosService;
    using System;
    using System.Text;
    using Newtonsoft.Json.Linq;    
    using Newtonsoft.Json;    
    using System.Linq;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.ViewModel.Autenticacao.Jwt;
    using Domain.Logic.ConstantTypes.Autenticacao;

    public class CorreiosService : ServicoBase, ICorreiosService
    {
        private const string tagServico = "Correios";
        protected string UrlCorreiosApi => ConfigurationManager.AppSettings["UrlCorreiosApi"];
        protected string ChaveDeAcessoCorreiosApi => ConfigurationManager.AppSettings["ChaveDeAcessoCorreiosApi"];
        protected string UsuarioDeAcessoCorreiosApi => ConfigurationManager.AppSettings["UsuarioDeAcessoCorreiosApi"];
        protected string CartaoDePostagemCorreios => ConfigurationManager.AppSettings["CartaoDePostagemCorreios"];
        protected string UsuarioWbsCorreios => ConfigurationManager.AppSettings["UsuarioWbsCorreios"];
        protected string SenhaWbsCorreios => ConfigurationManager.AppSettings["SenhaWbsCorreios"];

        private readonly ITokenApplication tokenApplication;

        public CorreiosService(ITokenApplication tokenApplication)
        {
            this.tokenApplication = tokenApplication;
        }

        public ConsultaCep ConsultaCepOld(string sysKey, string cep)
        {
            var retorno = new ConsultaCep();

            if (!ValidarSysKey(tagServico, sysKey))
            {
                retorno.EhValido = false;
                retorno.Mensagem = Mensagem;
                return retorno;
            }

            if (string.IsNullOrEmpty(cep))
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Informe o CEP!";
                return retorno;
            }

            try
            {
                enderecoERP endereco = new enderecoERP();
                cep = cep.RemoveMascara();
                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                var atendeCliente = new AtendeClienteClient();
                endereco = atendeCliente.consultaCEP(cep, UsuarioWbsCorreios, SenhaWbsCorreios);
                retorno = Mapper.Map<enderecoERP, ConsultaCep>(endereco);
            }
            catch (System.Exception ex)
            {
                retorno = new ConsultaCep();

                if (ex.Message == "CEP NAO ENCONTRADO")
                    retorno.AdicionarQuebraDeRegra("Cep não encontrado!");
                else
                {
                    retorno.AdicionarQuebraDeRegra("Erro ao consultar Cep no serviço dos correios!");
                    new NLogLogger().Error(ex);
                }
            }

            return retorno;
        }

        public async Task<ConsultaCep> ConsultaCep(string sysKey, string cep)
        {
            var retorno = new ConsultaCep();

            if (!ValidarSysKey(tagServico, sysKey))
            {
                retorno.AdicionarQuebraDeRegra(Mensagem);
                return retorno;
            }

            if (string.IsNullOrEmpty(cep))
            {
                retorno.AdicionarQuebraDeRegra("Informe o CEP!");
                return retorno;
            }

            var token = await ObterToken();

            if (token == null)
            {
                retorno.AdicionarQuebraDeRegra("Erro ao consultar Cep no serviço dos correios!");
                return retorno;
            }

            using (var client = new HttpClient())
            {

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.token);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync($"{UrlCorreiosApi}/cep/v2/enderecos?cep={cep}");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<object>();
                    if (result != null)
                    {
                        var retornoCorreios = JsonConvert.DeserializeObject<RetornoConsultaCep>(result.ToString());

                        if (retornoCorreios.itens != null)
                            return retornoCorreios.itens.First();

                        if (retornoCorreios.msgs.Any(x=> x.Contains("Token expirado")))                        
                            await ObterNovoTokenCorreios();

                        retorno.AdicionarQuebraDeRegra("CEP NAO ENCONTRADO!");
                        return retorno;
                    }
                }

                retorno.AdicionarQuebraDeRegra(response.RequestMessage.ToString());
            }


            return retorno;
        }

        private async Task<TokenCorreios> ObterToken()
        {
            var viewModel =  tokenApplication.ObterUltimoPorTipo(EOrigemTokenJWT.Correios_Produção);
            
            if(viewModel == null || !viewModel.EstaValido)
                return await ObterNovoTokenCorreios();

            return new TokenCorreios { token = viewModel.Valor };
        }

        private async Task<TokenCorreios> ObterNovoTokenCorreios()
        {
            //confie em qualquer certificado
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

            try
            {
                using (var httpClient = new HttpClient())
                {
                    var str64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{UsuarioDeAcessoCorreiosApi}:{ChaveDeAcessoCorreiosApi}"));
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", str64);

                    //Serialize to JSON body.
                    var jObjectbody = new JObject
                    {
                        { "numero", CartaoDePostagemCorreios }
                    };
                    var content = new StringContent(jObjectbody.ToString(), Encoding.UTF8, "application/json");
                    var response = await httpClient.PostAsync($"{UrlCorreiosApi}/token/v1/autentica/cartaopostagem", content);

                    if (response.IsSuccessStatusCode)
                    {
                       var token =  await response.Content.ReadAsAsync<TokenCorreios>();

                        tokenApplication.Inserir(new TokenViewModel(token.token,EOrigemTokenJWT.Correios_Produção,token.ObterDataEmissao(),token.ObterDataExpirassao()));                      

                        return token;
                    }

                }
            }
            catch (System.Exception ex)
            {
                new NLogLogger().Error(ex);
            }

            return null;
        }

    }
}
