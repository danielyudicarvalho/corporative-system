// /*************************************************************
//  *eCrea
//  *************************************************************
//  *
//  * 
//  * Sistema 
//  * All rights reserved ©. 
//  * 
//  * Criado por: João
// *  Data da criação: 10/09/2015
//  * Modificado por: 
//  * Data da modificação: 
//  * Observação: 
//  * ***********************************************************
// */

namespace MVC.Architecture
{
    using Application.ViewModel.Base;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Poco.Autenticacao;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http.Headers;
    using System.Net.Http;
    using System.Net;
    using System.Threading.Tasks;
    using System.Web.Mvc;
    using System.Security.Authentication;
    using Commons.Log;

    using IExternalSignatureContainer = iText.Signatures.IExternalSignatureContainer;
    using iText.Kernel.Pdf;
    using iText.Signatures;



    /// <summary>
    /// Classe base para a toda página da aplicação.
    /// </summary>
    //[BrowserCompativel]
    [HandleError]
    public abstract class BaseController : Controller
    {
        private readonly List<Mensagem> _mensagensDoController;
        private readonly EnviarEmail _enviarEmail;
        protected BaseController()
        {
            _mensagensDoController = new List<Mensagem>();
            _enviarEmail = new EnviarEmail();
        }
        protected EmissorDeRelatorio RelatorioDaSessao
        {
            get { return (EmissorDeRelatorio)Session["EmissorDeRelatorio"]; }
            private set { Session["EmissorDeRelatorio"] = value; }
        }

        protected FileContentResult PdfDaSessao
        {
            get { return (FileContentResult)Session["PdfDaSessao"]; }
            private set { Session["PdfDaSessao"] = value; }
        }

        protected void LimparRelatorioDaSessao()
        {
            RelatorioDaSessao = null;
        }

        protected void LimparPDFDaSessao()
        {
            PdfDaSessao = null;
        }

        protected void AdicionarRelatorioNaSessao(EmissorDeRelatorio relatorio)
        {
            LimparPDFDaSessao();
            RelatorioDaSessao = relatorio;
        }
        protected void AdicionarPDFNaSessao(FileContentResult pdf)
        {
            LimparRelatorioDaSessao();
            PdfDaSessao = pdf;
        }

        /// <summary>
        /// Acesso direto aos parâmetros do Web.config
        /// </summary>
        internal WebConfig WebConfig => WebConfig.Instancia;

        /// <summary>
        /// Acesso à sessãoWeb da aplicação (Esta sessão é diferente daquela sessão
        /// disponível pelo framework .net.
        /// </summary>
        protected SessaoWeb Sessao => Session[Session.SessionID] as SessaoWeb;

        /// <summary>
        /// Acesso direto à instância do usuário logado.
        /// </summary>
        internal UsuarioLogado UsuarioLogado => Sessao?.Usuario;

        /// <summary>
        /// Indica se o usuário está logado no sistema ou não.
        /// </summary>
        internal bool UsuarioEstaLogado => UsuarioLogado != null;

        /// <summary>
        /// Indica se o usuário está logado no sistema e é profissional do sistema e emite ra.
        /// </summary>
        internal bool UsuarioLogadoEmitRa => UsuarioEstaLogado && UsuarioLogado.EmiteRA;

        /// <summary>
        /// Indica se o usuário está logado no sistema e é profissional do sistema e emite ra.
        /// </summary>
        internal bool UsuarioLogadoGovBr => UsuarioEstaLogado && UsuarioLogado.UsuarioAcessoGovBrID != null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ehMensagemLocal"></param>
        private void MensagensDoControllerNaSession(bool ehMensagemLocal)
        {
            if (ehMensagemLocal)
                Session["MensagemLocal"] = _mensagensDoController;
            else
                Session["Mensagem"] = _mensagensDoController;
        }

        private void LimparMensagensDaSession()
        {
            Session["MensagemLocal"] = null;
            Session["Mensagem"] = null;
        }

        /// <summary>
        /// 
        /// </summary>
        protected void ConfigurarRelatorio()
        {
            RelatorioDaSessao?.AdicionarParametro("usuario", UsuarioLogado.Nome);
        }

        /// <summary>
        /// Adiciona um objeto mensagem na lista de mensagens.
        /// </summary>
        /// <param name="mensagem">Mensagem</param>
        protected void AdicionarMensagem(Mensagem mensagem)
        {
            _mensagensDoController.Add(mensagem);
        }

        /// <summary>
        /// Adiciona uma mensagem.
        /// </summary>
        /// <param name="mensagem">string</param>
        /// <param name="mensagemTipo">ETipoMensagem</param>
        protected void AdicionarMensagem(string mensagem, ETipoMensagem mensagemTipo)
        {
            if (mensagemTipo == ETipoMensagem.ERRO)
                mensagem = "Não foi possível realizar a operação! " + mensagem;

            _mensagensDoController.Add(new Mensagem(mensagem, mensagemTipo));
        }

        /// <summary>
        /// Adiciona umna lista de mensagens.
        /// </summary>
        protected void AdicionarMensagens(List<Mensagem> mensagens)
        {
            foreach (var msg in mensagens)
                _mensagensDoController.Add(msg);
        }

        /// <summary>
        /// Retorna as mensagens.
        /// </summary>
        public List<Mensagem> ObterMensagens()
        {
            return _mensagensDoController;
        }

        /// <summary>
        /// Retorna o total de mensagens existentes.
        /// </summary>
        protected int ContarMensagens()
        {
            return _mensagensDoController.Count;
        }

        /// <summary>
        /// Lança as mensagens de outras na camadas para exibição em uma View
        /// </summary>
        protected void EmiteMensagem(List<Mensagem> mensagens)
        {
            EmiteMensagem(mensagens, false);
        }

        /// <summary>
        /// Lança as mensagens de outras na camadas na Session["mensagem"] para exibição na View
        /// </summary>
        protected void EmiteMensagem()
        {
            MensagensDoControllerNaSession(false);
        }

        /// <summary>
        /// Lança as mensagens de outras na camadas na View (Session["mensagem"]) quando ehMensagemLocal for igual a false
        /// ou em uma Partial View (Session["MensagemLocal"]) quando ehMensagemLocal for igual a true
        /// </summary>
        protected void EmiteMensagem(bool ehMensagemLocal)
        {
            MensagensDoControllerNaSession(ehMensagemLocal);
        }

        /// <summary>
        /// Lança as mensagens de outras na camadas na View (Session["mensagem"]) quando ehMensagemLocal for igual a false
        /// ou em uma Partial View (Session["MensagemLocal"]) quando ehMensagemLocal for igual a true
        /// </summary>
        protected void EmiteMensagem(List<Mensagem> mensagens, bool ehMensagemLocal)
        {
            AdicionarMensagens(mensagens);
            MensagensDoControllerNaSession(ehMensagemLocal);
        }

        protected void LimparMensagens()
        {
            _mensagensDoController.Clear();
            LimparMensagensDaSession();
        }

        protected void AdicionarCaptcha(string valor)
        {
            HttpContext.Session?.Add("Captcha", valor);
        }

        protected string ValorCaptcha => Session["Captcha"] == null ? string.Empty : Session["Captcha"].ToString();

        /// <summary>
        /// Redireciona para a página Sessao expirada
        /// </summary>
        public ActionResult UsuarioNaoEstaLogado()
        {
            return RedirectToAction("SessaoExpirada", "Autenticacao");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous, ChildActionOnly]
        public PartialViewResult ApresentarMensagem()
        {
            var mensagens = new List<Mensagem>();
            var mensagemPartial = false;

            if (Session["MensagemLocal"] != null)
            {
                mensagens = (List<Mensagem>)Session["MensagemLocal"];
                mensagemPartial = true;
                Session["MensagemLocal"] = null;
            }
            else if (Session["Mensagem"] != null)
            {
                mensagens = (List<Mensagem>)Session["Mensagem"];
                Session["Mensagem"] = null;
            }
            var viewModel = new MensagemViewModel();
            viewModel.AdicionarMensagens(mensagens, mensagemPartial);

            return PartialView("_ApresentarMensagem", viewModel);
        }

        [AllowAnonymous, ChildActionOnly]
        public PartialViewResult ApresentarMensagemBootstrap5()
        {
            var mensagens = new List<Mensagem>();

            if (Session["Mensagem"] != null)
            {
                mensagens = (List<Mensagem>)Session["Mensagem"];
                Session["Mensagem"] = null;
            }

            var viewModel = new MensagemViewModel();
            viewModel.AdicionarMensagens(mensagens, false);

            return PartialView("_ApresentarMensagemBootstrap5", viewModel);
        }

        [AllowAnonymous, ChildActionOnly]
        public PartialViewResult ApresentarMensagemPartialBootstrap5()
        {
            var mensagens = new List<Mensagem>();

            if (Session["MensagemLocal"] != null)
            {
                mensagens = (List<Mensagem>)Session["MensagemLocal"];
                Session["MensagemLocal"] = null;
            }

            var viewModel = new MensagemViewModel();
            viewModel.AdicionarMensagens(mensagens, true);

            return PartialView("_ApresentarMensagemBootstrap5", viewModel);
        }

        //[ChildActionOnly]
        //public PartialViewResult ApresentarCaminho()
        //{
        //    if (UsuarioEstaLogado)
        //    {
        //        string path = HttpContext.Request.RawUrl;

        //        var modulo = UsuarioLogado.Menu.FirstOrDefault(z => z.UrlAcesso == path);

        //        if (modulo == null && !string.IsNullOrEmpty(UsuarioLogado.UrlSolicitada))
        //        {
        //            string[] url = UsuarioLogado.UrlSolicitada.Split('/');
        //            path = "/" + url[1] + "/" + url[2];
        //            modulo = UsuarioLogado.Menu.Modulos.FirstOrDefault(z => z.FilhosDoModulo.Any(x => x.NiveisFilhos.Any(y => y.NivelUrl == path)));
        //        }
        //        if (modulo != null)
        //        {
        //            var nivel = modulo.FilhosDoModulo.Where(x => x.NiveisFilhos.Any(y => y.NivelUrl == path));
        //            var html = new StringBuilder();
        //            html.Append("<li>" + modulo.Descricao + string.Empty);
        //            html.Append("<span class=\"divider\"> ></span></li><li>");
        //            html.Append(nivel.Select(x => x.NivelDescricao).FirstOrDefault());
        //            html.Append("<span class=\"divider\"> > </span></li><li class=\"active\">");
        //            html.Append(nivel.Select(x => x.NiveisFilhos.FirstOrDefault(y => y.NivelUrl == path).NivelDescricao).FirstOrDefault() + "</li>");
        //            ViewBag.Caminho = html.ToString();
        //        }
        //        else
        //            ViewBag.Caminho = null;


        //        UsuarioLogado.UrlSolicitada = null;
        //    }

        //    return PartialView("_Caminho");
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controller"></param>
        /// <returns></returns>
        public List<Metodo> ObtemLinkPermitidoNaPagina(string controller)
        {
            if (!UsuarioEstaLogado) return null;

            var metodoPaiID = UsuarioLogado.Menu.Where(x => x.Controle == controller && !x.MetodoPaiID.HasValue).Select(m => m.MetodoID).FirstOrDefault();
            return UsuarioLogado.Menu.Where(x => x.Controle == controller | x.MetodoPaiID == metodoPaiID).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public PartialViewResult Menu()
        {
            return PartialView("_Menu", UsuarioEstaLogado ? UsuarioLogado.Menu : null);
        }

        [ChildActionOnly]
        public PartialViewResult MenuFuncionario()
        {
            return PartialView("_MenuFuncionario", UsuarioEstaLogado ? UsuarioLogado.Menu : null);
        }

        [ChildActionOnly]
        public PartialViewResult MenuAcessoRapido()
        {
            return PartialView("_MenuAcessoRapido", UsuarioEstaLogado ? UsuarioLogado : null);
        }

        [ChildActionOnly]
        public PartialViewResult MenuFuncionarioBootstrap5()
        {
            return PartialView("_MenuFuncionarioBootstrap5", UsuarioEstaLogado ? UsuarioLogado.Menu : null);
        }

        [ChildActionOnly]
        public PartialViewResult MenuAcessoRapidoBootstrap5()
        {
            return PartialView("_MenuAcessoRapidoBootstrap5", UsuarioEstaLogado ? UsuarioLogado : null);
        }

        [ChildActionOnly]
        public PartialViewResult MenuLateral()
        {
            return PartialView("_MenuLateral", UsuarioEstaLogado ? UsuarioLogado.Menu : null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mensagens"></param>
        /// <returns></returns>
        protected ErrorResult AlertErro(List<Mensagem> mensagens)
        {
            return new ErrorResult(Helpers.MensagemPadrao.GeraMensagens(mensagens));
        }

        protected ErrorResult AlertErroBootstrap5(List<Mensagem> mensagens)
        {
            var json = JsonConvert.SerializeObject(mensagens);

            return new ErrorResult(json);
        }

        protected FileContentResult ObterImagemInexistente()
        {
            var pathToTheFile = Server.MapPath("~/Content/images/thumb_img-inexistente.png");
            var fileStream = new FileStream(pathToTheFile, FileMode.Open, FileAccess.Read);
            var bytes = new byte[fileStream.Length];
            return File(bytes, "image/png");
        }

        /// <summary>
        /// Envia e adiciona mensagem na basecontroller
        /// </summary>
        /// <param name="email"></param>
        /// <param name="mensagemPadrao"></param>
        /// <returns></returns>
        protected bool EnviarEmailNotificador(string email, MensagemPadrao mensagemPadrao)
        {
            var enviou = _enviarEmail.EnviarEmailNotificador(email, mensagemPadrao.MensagemFormatada, mensagemPadrao.EhHtml);

            if (!enviou)
                AdicionarMensagem($"Não foi possível enviar o e-mail de notificação para <strong>{email}</strong>!", ETipoMensagem.ERRO);
            else
                AdicionarMensagem($"Um e-mail de notificação foi enviado para <strong>{email}</strong>!", ETipoMensagem.SUCESSO);

            return enviou;
        }

        protected string ObterIP()
        {
            var ip = HttpContext.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null
                     && HttpContext.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != ""
                     ? HttpContext.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]
                     : HttpContext.Request.ServerVariables["REMOTE_ADDR"];
            if (ip.Contains(","))
                ip = ip.Split(',').First().Trim();
            return ip;
        }

        protected string GetContentType(string fileName)
        {
            var extension = System.IO.Path.GetExtension(fileName);
            return string.IsNullOrWhiteSpace(extension) ? null : extension.GetMimeTypeExtension();
        }

        public string RenderRazorViewToString(string viewName, object model)
        {
            ViewData.Model = model;
            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewName);
                var viewContext = new ViewContext(ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(ControllerContext, viewResult.View);
                return sw.GetStringBuilder().ToString();
            }
        }

        /// <summary>
        /// Obtem o Certificado GovBr
        /// </summary>
        protected async Task<CertificadoGovBr> ObterCertificadoGovBr(string code)
        {
            CertificadoGovBr certificado = new CertificadoGovBr();

            Domain.Logic.Entities.Poco.Autenticacao.Token token = await ObterTokenApiAssinaturaGovBr(code, certificado);

            if (token != null)
                certificado = ObterCertificadoApiAssinaturaGovBr(token.access_token);
            else
                certificado.Mensagem += "NÃO foi possível FAZER o ACESSO aos serviços GOV.BR!";

            return certificado;
        }

        protected Task<string> AssinarDocumentoNoGovBr(string arquivoBase64, CertificadoGovBr certificado)
        {
            string documentoAssinado = null;
            try
            {
                using (var ms = new MemoryStream())
                {
                    var pdfReader = new iText.Kernel.Pdf.PdfReader(new MemoryStream(Convert.FromBase64String(arquivoBase64)));
                    PdfSigner pdfSigner = new PdfSigner(pdfReader, ms, new StampingProperties().UseAppendMode());

                    // Definir o campo de assinatura
                    IExternalSignatureContainer signatureContainer = new GovBrAssinaturaContainer(certificado);
                    pdfSigner.SignExternalContainer(signatureContainer, 8192);
                    documentoAssinado = Convert.ToBase64String(ms.ToArray());
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                certificado.Mensagem += "Não foi Possível Assinar o(s) Documentos - AssinarDocumentoNoGovBr(Ex)!";
                return Task.FromResult<string>(null);
            }
            return Task.FromResult(documentoAssinado);
        }

        protected CertificadoGovBr ObterCertificadoApiAssinaturaGovBr(string acessToken)
        {
            CertificadoGovBr certificado = new CertificadoGovBr();
            try
            {
                var httpClientHandler = new HttpClientHandler { SslProtocols = SslProtocols.Tls12 };
                using (var httpClient = new HttpClient(httpClientHandler))
                {
                    string certificadoUri = $"{Configuracao.ServidorCertificadoGovBr}/externo/v2/certificadoPublico";

                    HttpRequestMessage request = new HttpRequestMessage();
                    request.RequestUri = new Uri(certificadoUri);
                    request.Method = HttpMethod.Get;
                    request.Headers.Add("Authorization", $"Bearer {acessToken}");
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));

                    HttpResponseMessage response = httpClient.SendAsync(request).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        certificado.AcessToken  = acessToken;
                        certificado.Certificado = $"{response.Content.ReadAsStringAsync().Result}";
                        certificado.EhValido = true;
                    }
                    else
                    {
                        if (response.StatusCode == HttpStatusCode.Forbidden) // RETORNA 403 - CONFORME ROTEIRO DE INTEGRAÇÃO (inconsistências de identidade ou cpf)
                            certificado.Mensagem = "Usuário NÃO POSSUI identidade (PRATA ou OURO) ou CPF NÃO PERMITE Assinatura Digital!";
                        else
                            certificado.Certificado = "ERRO ao OBTER o Certificado GOV.BR!";
                    }
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                certificado.Mensagem = "ERRO ao OBTER Certificado GOV.BR(Ex)!";
            }
            return certificado;
        }

        protected async Task<Domain.Logic.Entities.Poco.Autenticacao.Token> ObterTokenApiAssinaturaGovBr(string code, CertificadoGovBr certificado)
        {
            Domain.Logic.Entities.Poco.Autenticacao.Token token = null;
            try
            {
                var httpClientHandler = new HttpClientHandler { SslProtocols = SslProtocols.Tls12 };
                using (var httpClient = new HttpClient(httpClientHandler))
                {
                    string redirectUri = $"{Configuracao.EnderecoDaAplicacao}/ProcessoAdministrativo/BloquearDocumentoAssinaturaGovBr";
                    string tokenUri = $"{Configuracao.ServidorOAuthGovBr}/oauth2.0/token";

                    List<KeyValuePair<string, string>> postData;
                    postData = new List<KeyValuePair<string, string>>();
                    postData.Add(new KeyValuePair<string, string>("code", $"{code}"));
                    postData.Add(new KeyValuePair<string, string>("client_id", $"{Configuracao.ClientIdGovBrAssinatura}"));
                    postData.Add(new KeyValuePair<string, string>("grant_type", "authorization_code"));
                    postData.Add(new KeyValuePair<string, string>("client_secret", $"{Configuracao.SecretGovBrAssinatura}"));
                    postData.Add(new KeyValuePair<string, string>("redirect_uri", $"{redirectUri}"));

                    using (var content = new FormUrlEncodedContent(postData))
                    {
                        content.Headers.Clear();
                        content.Headers.ContentType  = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                        HttpResponseMessage response = await httpClient.PostAsync(tokenUri, content);
                        if (response.IsSuccessStatusCode)
                            token = await response.Content.ReadAsAsync<Domain.Logic.Entities.Poco.Autenticacao.Token>();
                        else
                            certificado.Mensagem = $"ERRO ao OBTER Token!";
                    }
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                token = null;
            }
            return token;
        }
    }
}
        
