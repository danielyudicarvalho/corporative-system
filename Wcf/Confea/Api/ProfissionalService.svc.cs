using Application.Interfaces.Modules.Autenticacao;
using System.Net.Http;


namespace Wcf.Confea.Api
{
    using System;
    using System.Configuration;
    using System.Linq;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.ViewModel.Cadastro.ProfissionalSistema;
    using Commons.Log;
    using Commons.Util;
    using DataContract.ConfeaService;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Newtonsoft.Json;

    public class ProfissionalService : IProfissionalService
    {
        private string mensagem;
        private readonly ILogger logger;
        private readonly IUsuarioWbsApplication usuarioWbsApp;
        private readonly IProfissionalSistemaApplication profissionalSistemaApp;


        private string UrlConfeaApi
        {
            get { return ConfigurationManager.AppSettings["UrlConfeaApi"]; }
        }
        private string ChaveDeAcessoConfeaApi
        {
            get { return ConfigurationManager.AppSettings["ChaveDeAcessoConfeaApi"]; }
        }

        private string urlApiConfeaProfissionaisRnp => $"{UrlConfeaApi}/Profissionais/";
        private string urlApiConfeaProfissionaisListar => $"{UrlConfeaApi}/Profissionais/Listar";

        public ProfissionalService(ILogger logger, IUsuarioWbsApplication usuarioWbsApp, IProfissionalSistemaApplication profissionalSistemaApp)
        {
            this.logger = logger;
            this.usuarioWbsApp = usuarioWbsApp;
            this.profissionalSistemaApp = profissionalSistemaApp;
        }


        public async Task<ConsultaRnp> ObterPorRnp(string chaveAcesso, string rnp)
        {

            var retorno = new ConsultaRnp();

            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/ProfissionalService.svc/ObterPorRnp");
            if (!validacao.EhValido)
            {
                retorno.Mensagem = validacao.ObterMensagensPorExtenso();
                return retorno;
            }

            return await ObterPorRnpApi(rnp);
        }

        public async Task<ConsultaRnp> ObterPorCpf(string chaveAcesso, string cpf)
        {
            var retorno = new ConsultaRnp();

            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/ProfissionalService.svc/ObterPorCpf");
            if (!validacao.EhValido)
            {
                retorno.Mensagem = validacao.ObterMensagensPorExtenso();
                return retorno;
            }

            ValidarCamposConsulta(retorno, cpf);
            if (!retorno.EhValido) return retorno;

            return await ObterPorCpfApi(cpf);
        }

        public async Task<string> AtualizarRNP(string chaveAcesso)
        {
            new NLogLogger().Info($"Chamada do AtualizarRNP - chave de acesso {chaveAcesso} as {DateTime.Now}");

            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/ProfissionalService.svc/AtualizarRNP");
            if (!validacao.EhValido)
            {
                logger.Error(validacao.ObterMensagensPorExtenso());
                return await Task.Run(() => validacao.ObterMensagensPorExtenso());
            }

            var profissionais = profissionalSistemaApp.ObterProfissionaisAtivosSemRNP();

            if (profissionais == null) await Task.Run(() => "Não foi possível obter os profissionais!");
                
            foreach (var profissional in profissionais)
            {
                var retorno = await AtualizarRNPProfissional(profissional);
                mensagem += retorno.Mensagem;
            }

            mensagem += $"Fim do processamento de {profissionais.Count} profissionais!";
            return await Task.Run(() => mensagem);
        }

        public Task<string> AtualizarRNPAtivosPorUfDeRegistro(string chaveAcesso, EUF uf)
        {
            throw new NotImplementedException();
        }

        public Task<string> AtualizarRNPAtivosPorProfissionalID(string chaveAcesso, int profissionalID)
        {
            throw new NotImplementedException();
        }

        private async Task<ConsultaRnp> AtualizarRNPProfissional(ProfissionalSimplificadoViewModel profissional)
        {
            var retorno = new ConsultaRnp();
            retorno.EhValido = false;

            try
            {
                retorno = await ObterPorCpfApi(profissional.Cpf);

                if (!retorno.EhValido) return retorno;

                profissionalSistemaApp.InformarRNP(profissional.PessoaID, retorno.Rnp, new UsuarioLogado { UsuarioID = 1 });

                mensagem += $" O RNP: {retorno.Rnp} foi informado para o profissional {retorno.Nome}! ";

                retorno.Mensagem += mensagem;
            }
            catch (Exception e)
            {
                new NLogLogger().Error($"{e.InnerException} - {e.Message} - {e.Source}");
            }

            return retorno;
        }

        private async Task<ConsultaRnp> ObterPorCpfApi(string cpf)
        {
            var retorno = new ConsultaRnp();

            retorno.EhValido = false;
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

                        var entidade = result.Result.entidade; //entidade é um array
                        bool houveErro = result.Result.houveErro;
                        var mensagens = result.Result.mensagens; //mensagens é um array

                        var totalEntidade = 0;
                        foreach (var e in entidade)
                            totalEntidade++;

                        if (totalEntidade > 0)
                        {
                            retorno.EhValido = true;
                            retorno.Cpf = entidade[0].sisIdtPrfNroCpf.ToString();
                            retorno.Nome = entidade[0].nme.ToString();
                            retorno.Rnp = entidade[0].prfCadCodRnp.ToString();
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

        private async Task<ConsultaRnp> ObterPorRnpApi(string rnp)
        {
            var retorno = new ConsultaRnp();

            retorno.EhValido = false;
            try
            {
                using (var client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage();

                    request.RequestUri = new Uri(urlApiConfeaProfissionaisListar);
                    request.Method = HttpMethod.Post;
                    request.Headers.Add("tokenAcesso", ChaveDeAcessoConfeaApi);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    string prfProfissionalFilter = "{\"prfCadCodRnp\":\"" + rnp + "\"}";
                    request.Content = new StringContent(prfProfissionalFilter, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.SendAsync(request);

                    if (response.IsSuccessStatusCode)
                    {
                        var obj = response.Content.ReadAsAsync<object>();
                        var res = JsonConvert.SerializeObject(obj);
                        dynamic result = JsonConvert.DeserializeObject(res.ToString());

                        var entidade = result.Result.entidade; //entidade é um array
                        bool houveErro = result.Result.houveErro;
                        var mensagens = result.Result.mensagens; //mensagens é um array

                        var totalEntidade = 0;
                        foreach (var e in entidade)
                            totalEntidade++;

                        if (totalEntidade > 0)
                        {
                            retorno.EhValido = true;
                            retorno.Cpf = entidade[0].sisIdtPrfNroCpf.ToString();
                            retorno.Nome = entidade[0].nme.ToString();
                            retorno.Rnp = entidade[0].prfCadCodRnp.ToString();
                        }
                        else
                        {
                            retorno.Mensagem = $"Profissional com RNP:{rnp} não foi encontrado.";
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