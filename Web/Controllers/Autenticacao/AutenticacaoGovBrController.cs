using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Domain.Logic.Entities.Poco.Autenticacao;
using System.IdentityModel.Tokens.Jwt;

namespace MVC.Controllers.Autenticacao
{
    using System.Web.Mvc;
    using System;
    using System.Linq;
    using System.Net.Http.Headers;
    using Commons.Util;
    using MVC.Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao.GovBr;
    using System.Security.Authentication;

    public partial class AutenticacaoController
    {

        [AllowAnonymous]
        public ActionResult LoginGovBr(int? cadastrarPeloGovBr)
        {
            string UrlRetornoGovBr = $"{Configuracao.EnderecoDaAplicacao}/Autenticacao/PortalGovBr";
            string CodeChallenge   = Configuracao.CodeChallengeGovBr;
            string ClientId = Configuracao.ClientIdGovBr;

            TempData["cadastrarPeloGovBr"] = cadastrarPeloGovBr; //informa a opcao do usuario em Fazer o Cadastro pelo GovBr

            return Redirect($"{WebConfig.UrlProviderGovBr}/authorize?response_type=code&client_id={ClientId}&scope=openid+profile+phone+email+govbr_empresa+govbr_confiabilidades&redirect_uri={UrlRetornoGovBr}&nonce={ObterNumeroRandomico()}&state={ObterNumeroRandomico()}&code_challenge={CodeChallenge}&code_challenge_method=S256");
        }

        [AllowAnonymous]
        public async Task<ActionResult> PortalGovBr()
        {
            InformacoesGovBr informacoesGovBr = null;

            string code = Request.QueryString["code"];
            string state = Request.QueryString["state"];

            if(!string.IsNullOrEmpty(code) && !string.IsNullOrEmpty(state)) informacoesGovBr = await ObterInformacoesGovbr(code);

            if (informacoesGovBr == null)
            {
                AdicionarMensagem("Não Foi Possível fazer o Acesso aos Serviços GovBr.", ETipoMensagem.ERRO);
                EmiteMensagem();
                return RedirectToAction("Login");
            }

            TempData["usuario"] = _usuarioBusiness.ObterPorCpf(informacoesGovBr.cpf);

            if (TempData["usuario"] == null)
            {
                if(TempData["cadastrarPeloGovBr"] != null && (int)TempData["cadastrarPeloGovBr"] == 1)
                {
                    if(PossuiEmailNoECrea(informacoesGovBr.email))
                        AdicionarMensagem($"O Email {informacoesGovBr.email} já está em uso no eCrea.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    else
                    {
                        TempData["informacoesGovBr"] = informacoesGovBr;
                        return RedirectToAction("InserirPFGovBr", "PessoaFisicaExterno");
                    }
                }
                else
                    AdicionarMensagem("Usuário não Cadastrado no eCrea.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

                EmiteMensagem();
                return RedirectToAction("Login");
            }

            if (!PossuiNivelOuroOuPrataNoGovBr(informacoesGovBr))
            {
                AdicionarMensagem($"Somente é possível fazer o acesso pelo GovBr com as Credenciais: [{ENivelGovBr.Prata.ToString()} ou {ENivelGovBr.Ouro.ToString()}] - Faça o Acesso ao eCrea Utilizando o seu CPF e Senha.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return RedirectToAction("Login");
            }

            TempData["informacoesGovBr"] = informacoesGovBr;
            return RedirectToAction("ConfigurarUsuarioLogado");
        }

        private bool PossuiNivelOuroOuPrataNoGovBr(InformacoesGovBr informacoesGovBr)
        {
            return informacoesGovBr.nivel.StrToInt32() > (int)ENivelGovBr.Bronze;
        }

        private bool PossuiEmailNoECrea(string email)
        {
            var usr = _usuarioBusiness.ObterPorEmail(email);
            return usr != null;
        }
        private async Task<InformacoesGovBr> ObterInformacoesGovbr(string code)
        {
            var token = await ObterToken(code);

            if (token == null) return null;

            return ExtrairInformacoesToken(token);
        }

        private InformacoesGovBr ExtrairInformacoesToken(TokenGovBr token)
        {
            InformacoesGovBr retorno = new InformacoesGovBr();

            try
            {
                var stream = token.id_token;
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(stream);
                var tokenS = jsonToken as JwtSecurityToken;

                retorno.jti = tokenS.Claims.First(claim => claim.Type == "jti").Value.ToString();
                retorno.idToken = token.id_token;
                retorno.cpf = tokenS.Claims.First(claim => claim.Type == "sub").Value.ToString();
                retorno.nome = tokenS.Claims.First(claim => claim.Type == "name").Value.ToString();
                retorno.telefone = tokenS.Claims.First(claim => claim.Type == "phone_number").Value.ToString();
                retorno.email = tokenS.Claims.First(claim => claim.Type == "email").Value.ToString();

                string nivel = ObterNivel(retorno.cpf, token.access_token);
                if (string.IsNullOrEmpty(nivel)) return null;

                retorno.nivel = nivel;
            }

            catch (Exception)
            {
                retorno = null;
            }

            return retorno;
        }

        private async Task<TokenGovBr> ObterToken(string code)
        {
            TokenGovBr token = null;
            try
            {
                var httpClientHandler = new HttpClientHandler { SslProtocols = SslProtocols.Tls12 };
                using (var httpClient = new HttpClient(httpClientHandler))
                {
                    string UrlRetornoGovBr = $"{Configuracao.EnderecoDaAplicacao}/Autenticacao/PortalGovBr";
                    string CodeVerifier = Configuracao.CodeVerifierGovBr;

                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Basic {Configuracao.ClientIdClienteSecretGovBr}");
                    List<KeyValuePair<string, string>> postData;
                    postData = new List<KeyValuePair<string, string>>();
                    postData.Add(new KeyValuePair<string, string>("grant_type", "authorization_code"));
                    postData.Add(new KeyValuePair<string, string>("code", $"{code}"));
                    postData.Add(new KeyValuePair<string, string>("redirect_uri", $"{UrlRetornoGovBr}"));
                    postData.Add(new KeyValuePair<string, string>("code_verifier", $"{CodeVerifier}"));

                    using (var content = new FormUrlEncodedContent(postData))
                    {
                        content.Headers.Clear();
                        content.Headers.Add("Content-Type", "application/x-www-form-urlencoded");

                        HttpResponseMessage response = await httpClient.PostAsync($"{Configuracao.UrlProviderGovBr}/token", content);

                        if (response.IsSuccessStatusCode) token = await response.Content.ReadAsAsync<TokenGovBr>();
                    }
                }
            }
            catch
            {
                token = null;
            }
            return token;
        }

        private string ObterNivel(string cpf, string access_token)
        {
            string retorno = null;

            try
            {
                var httpClientHandler = new HttpClientHandler { SslProtocols = SslProtocols.Tls12 };
                using (var httpClient = new HttpClient(httpClientHandler))
                {
                    string urlApiServicosNivelGovBr = $"{Configuracao.UrlServicoSeloGovBr}/confiabilidades/v3/contas/{cpf}/niveis?response-type=ids";
                    HttpRequestMessage request = new HttpRequestMessage();
                    request.RequestUri = new Uri(urlApiServicosNivelGovBr);
                    request.Method = HttpMethod.Get;
                    request.Headers.Add("Authorization", $"Bearer {access_token}");
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage response = httpClient.SendAsync(request).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        dynamic result = response.Content.ReadAsAsync<object>();

                        int id = 0;
                        foreach (var r in result.Result)
                            if (r.id > id) id = r.id;

                        retorno = id.ToString();
                    }
                    else
                        retorno = null;
                }
            }
            catch (Exception)
            {
                retorno = null;
            }
            return retorno;
        }

        private string ObterNumeroRandomico()
        {
            return new Random().Next(Int32.MaxValue).ToString();
        }

        private static bool CustomValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors error)
        {
            return true;
        }
    }
}