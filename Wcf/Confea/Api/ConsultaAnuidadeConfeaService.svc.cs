using Application.Interfaces.Modules.Autenticacao;
using System.Net.Http;
using static System.DateTime;


namespace Wcf.Confea.Api
{
    using System;
    using System.Configuration;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Commons.Util;
    using DataContract.ConfeaService;
    using Domain.Logic.ConstantTypes;
    using Newtonsoft.Json;

    public class ConsultaAnuidadeConfeaService : IConsultaAnuidadeConfeaService
    {
        private readonly IUsuarioWbsApplication usuarioWbsApp;

        private readonly int[] exercicios = { Now.Year - 2, Now.Year - 1, Now.Year };
        private readonly int quantidadeAnuidades = 6;
        private readonly ESituacaoPagamento[] anuidadesQuites = { ESituacaoPagamento.Quite, ESituacaoPagamento.Isento, ESituacaoPagamento.Remido };

        private string UrlConfeaApi
        {
            get { return ConfigurationManager.AppSettings["UrlConfeaApi"]; }
        }
        private string ChaveDeAcessoConfeaApi
        {
            get { return ConfigurationManager.AppSettings["ChaveDeAcessoConfeaApi"]; }
        }

        private string urlApiConfeaAnuidadesListar => $"{UrlConfeaApi}/Anuidades/Listar";

        public ConsultaAnuidadeConfeaService(IUsuarioWbsApplication usuarioWbsApp)
        {
            this.usuarioWbsApp = usuarioWbsApp;
        }

        public async Task<ConsultaAnuidade> ConsultaAnuidadePorAno(string chaveAcesso, string rnp, string ano)
        {
            var retorno = new ConsultaAnuidade();

            ValidarCamposConsulta(retorno, rnp, true, ano.StrToInt32Null());
            if (!retorno.EhValido) return retorno;

            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/ConsultaAnuidadeConfeaService.svc/ConsultaAnuidadePorAno");
            if (!validacao.EhValido)
            {
                retorno.Mensagem = "Acesso Não Autorizado!";
                return retorno;
            }

            return await ConsultaAnuidadePorAnoApi(rnp, ano);
        }

        public async Task<ConsultaAnuidade> ConsultaAnuidade(string chaveAcesso, string rnp)
        {
            var retorno = new ConsultaAnuidade();

            ValidarCamposConsulta(retorno, rnp);
            if (!retorno.EhValido) return retorno;

            retorno.EhValido = false;
            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/ConsultaAnuidadeConfeaService.svc/ConsultaAnuidade");
            if (!validacao.EhValido)
            {
                retorno.Mensagem = "Acesso Não Autorizado!";
                return retorno;
            }

            return await ConsultaAnuidadeApi(rnp);
        }

        public async Task<ConsultaAnuidade> ConsultaAnuidadeQuitadasNoMaximoTresExercicios(string chaveAcesso, string rnp)
        {
            var retorno = new ConsultaAnuidade();

            ValidarCamposConsulta(retorno, rnp);
            if (!retorno.EhValido) return retorno;

            retorno.EhValido = false;
            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/ConsultaAnuidadeConfeaService.svc/ConsultaAnuidadeQuitadasNoMaximoTresExercicios");
            if (!validacao.EhValido)
            {
                retorno.Mensagem = "Acesso Não Autorizado!";
                return retorno;
            }

            retorno = await ConsultaAnuidadeApi(rnp);

            if (retorno.EhValido)
            {
                retorno.Anuidades = retorno.Anuidades.Where(a => exercicios.Contains(a.Ano)).ToList();
                if (retorno.Anuidades.Any())
                {
                    FiltrarAnuidadesQuites(retorno);
                    if (!retorno.Anuidades.Any())
                    {
                        retorno.EhValido = false;
                        retorno.Mensagem = $"Profissional com o RNP {rnp} não possui anuidade QUITADA no CONFEA para os anos {string.Join(",", exercicios)}!";
                    }
                }
                else
                {
                    retorno.EhValido = false;
                    retorno.Mensagem = $"Profissional com o RNP {rnp} não possui anuidade quitada no CONFEA para os ANOs {string.Join(",", exercicios)}!";
                }
            }
            return retorno;
        }

        public async Task<ConsultaAnuidade> ConsultaAnuidadeQuitadaPorAno(string chaveAcesso, string rnp, string ano)
        {
            var retorno = new ConsultaAnuidade();

            ValidarCamposConsulta(retorno, rnp, true, ano.StrToInt32Null());
            if (!retorno.EhValido) return retorno;

            retorno.EhValido = false;
            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/ConsultaAnuidadeConfeaService.svc/ConsultaAnuidadeQuitadaPorAno");
            if (!validacao.EhValido)
            {
                retorno.Mensagem = "Acesso Não Autorizado!";
                return retorno;
            }

            retorno = await ConsultaAnuidadePorAnoApi(rnp, ano);

            if (retorno.EhValido)
            {
                FiltrarAnuidadesQuites(retorno);
                if (!retorno.Anuidades.Any())
                {
                    retorno.EhValido = false;
                    retorno.Mensagem = $"Não Foram encontradas Anuidades QUITADAS para o RNP {rnp} no ANO {ano}.";
                }
            }
            return retorno;
        }

        public async Task<ConsultaAnuidade> ConsultaAnuidadeQuitada(string chaveAcesso, string rnp)
        {
            var retorno = new ConsultaAnuidade();

            ValidarCamposConsulta(retorno, rnp);
            if (!retorno.EhValido) return retorno;

            retorno.EhValido = false;
            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/ConsultaAnuidadeConfeaService.svc/ConsultaAnuidadeQuitada");
            if (!validacao.EhValido)
            {
                retorno.Mensagem = "Acesso Não Autorizado!";
                return retorno;
            }

            retorno = await ConsultaAnuidadeApi(rnp);
            if (retorno.EhValido)
            {
                FiltrarAnuidadesQuites(retorno);
                if (!retorno.Anuidades.Any())
                {
                    retorno.EhValido = false;
                    retorno.Mensagem = $"Profissional com o RNP {rnp} não possui anuidade nos últimos {quantidadeAnuidades} Exercícios no CONFEA!";
                }
            }
            return retorno;
        }

        private async Task<ConsultaAnuidade> ConsultaAnuidadeApi(string rnp)
        {
            var retorno = new ConsultaAnuidade();
            retorno.EhValido = false;

            var ret = new ConsultaAnuidade();
            var anuidade = new ConsultaAnuidade.RetornoAnuidade();
            var ano = exercicios[2];
            for (int i = 0; i < quantidadeAnuidades; i++)
            {
                ret = await ConsultaAnuidadePorAnoApi(rnp, ano.ToString());

                if (!ret.EhValido)
                {
                    // se a mensagem for de ERRO NA API, retorna falso
                    if (ret.Mensagem.Contains("ERRO API CONFEA"))
                    {
                        retorno.Anuidades.Clear();
                        retorno.Mensagem = ret.Mensagem;
                        return retorno;
                    }
                    retorno.Mensagem += ret.Mensagem;
                }
                else
                {
                    anuidade = ret.Anuidades[0];
                    retorno.Anuidades.Add(ret.Anuidades[0]);
                }
                ano -= 1;
            }
            if (retorno.Anuidades.Any())
            {
                retorno.EhValido = true;
                retorno.Mensagem = null;
            }
            else
                retorno.Mensagem = $"Profissional com o RNP {rnp} não possui anuidade nos últimos {quantidadeAnuidades} Exercícios no CONFEA!";

            return retorno;
        }

        private async Task<ConsultaAnuidade> ConsultaAnuidadePorAnoApi(string rnp, string ano)
        {
            var retorno = new ConsultaAnuidade();
            retorno.EhValido = false;
            try
            {
                using (var client = new HttpClient()) //using garante o uso correto de objetos IDisposable/IAsyncDisposable (liberar recursos não gerenciados)
                {
                    HttpRequestMessage request = new HttpRequestMessage();

                    string PrfAnuidadeFilter = "{\"prfCadCodRnp\":\"" + rnp + "\", \"anoPag\":" + ano.StrToInt32Null() + ", \"carregarParcelamentos\": true, \"sisUsuLgn\": \"MS_ELIENE\"}";

                    request.Headers.Add("tokenAcesso", ChaveDeAcessoConfeaApi);
                    request.RequestUri = new Uri(urlApiConfeaAnuidadesListar);
                    request.Method = HttpMethod.Post;
                    request.Content = new StringContent(PrfAnuidadeFilter, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.SendAsync(request);

                    if (response.IsSuccessStatusCode)
                    {
                        var obj = response.Content.ReadAsAsync<object>();
                        var res = JsonConvert.SerializeObject(obj);

                        dynamic result = JsonConvert.DeserializeObject(res);
                        var entidade = result.Result.entidade; //entidade é um array
                        bool houveErro = result.Result.houveErro;
                        var mensagens = result.Result.mensagens; //mensagens é um array

                        // Este método retorna apenas UMA ANUIDADE referente ao ANO 
                        var totalAnuidades = 0;
                        var anuidade = new ConsultaAnuidade.RetornoAnuidade();
                        foreach (var e in entidade)
                        {
                            anuidade.Ano = e.anoPag;
                            anuidade.Rnp = e.prfCadCodRnp;
                            anuidade.Situacao = e.tpoSit;
                            anuidade.CodigoCrea = e.creCadCod;
                            retorno.Anuidades.Add(anuidade);
                            totalAnuidades++;
                            break;
                        }

                        if (totalAnuidades > 0)
                            retorno.EhValido = true;
                        else
                        {
                            retorno.Mensagem = $"Anuidade {ano} não foi encontrada para o RNP {rnp}.";
                            foreach (var msg in mensagens)
                                retorno.Mensagem += msg.descricao;
                        }
                    }
                    else
                        retorno.Mensagem = "ERRO API CONFEA: Não foi possível obter resposta.";
                }
            }
            catch (Exception ex)
            {
                retorno.Mensagem = $"ERRO API CONFEA: Não foi possível obter resposta. Exception: {ex}";
            }
            return retorno;
        }


        private void FiltrarAnuidadesQuites(ConsultaAnuidade retorno)
        {
            retorno.Anuidades = retorno.Anuidades.Where(a => a.SituacaoPagamentoValorID.HasValue && anuidadesQuites.Any(x => x == a.SituacaoPagamentoValorID.Value)).ToList();
        }

        private void ValidarCamposConsulta(ConsultaAnuidade retorno, string rnp, bool ehPorAno = false, int? ano = null)
        {
            if (string.IsNullOrEmpty(rnp))
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Informe o RNP!";
            }

            if (ehPorAno && (!ano.HasValue || ano.Value.ToString().Length != Now.Year.ToString().Length))
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Informe o ano!";
            }
        }
    }
}