namespace Wcf.Financeiro.Boleto
{
    using System.Configuration;
    using System.Net;
    using System.Xml;
    using Application.ViewModel.Financeiro.Boleto.WbsBancos;
    using System.Security.Cryptography.X509Certificates;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Domain.Logic.Entities.Autenticacao;
    using Commons.Log;
    using Application.Interfaces.Modules.Autenticacao;
    using Domain.Logic.ConstantTypes.Autenticacao;

    public abstract class BaseBoletoCaixaService
    {
        protected string UrlWbsCaixaBoleto => ConfigurationManager.AppSettings["UrlWbsCaixaBoleto"];
        protected string UrlWbsCaixaConsultaBoleto => ConfigurationManager.AppSettings["UrlWbsCaixaConsultaBoleto"];
        protected string UrlAcessoWbsCrea => "TransmitirBoletos";
        protected string UsuarioWbsCaixaBoleto => ConfigurationManager.AppSettings["UsuarioWbsCaixaBoleto"];
        protected readonly ITransmitirBoletoApplication TransmitirBoletoApp;
        protected readonly ILogger Logger;
        protected readonly IUsuarioWbsApplication UsuarioWbsApp;
        protected readonly UsuarioLogado UsuarioLogado;

        protected BaseBoletoCaixaService(ITransmitirBoletoApplication transmitirBoletoApp, ILogger logger, IUsuarioWbsApplication usuarioWbsApp)
        {
            UsuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Sistema" };
            TransmitirBoletoApp = transmitirBoletoApp;
            Logger = logger;
            UsuarioWbsApp = usuarioWbsApp;
            ServicePointManager.ServerCertificateValidationCallback += CustomValidation;
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        }

        protected HttpWebRequest CreateWebRequest(string action, bool ehConsulta = false)
        {
            var webRequest = (HttpWebRequest)WebRequest.Create(ehConsulta ? UrlWbsCaixaConsultaBoleto : UrlWbsCaixaBoleto);
            webRequest.Headers.Add("SOAPAction", action);
            webRequest.ContentType = "text/xml;charset='utf-8'";
            webRequest.Accept = "text/xml";
            webRequest.Method = "POST";           

            return webRequest;
        }
        protected XmlDocument CreateSoapEnvelope(BoletoWbsBancoViewModel boleto, EOperacao operacao)
        {
            var soapEnvelopeDocument = new XmlDocument();

            switch (operacao)
            {
                case EOperacao.INCLUIR:
                    soapEnvelopeDocument.LoadXml(boleto.GerarXmlTransmissao(UsuarioWbsCaixaBoleto));
                    break;
                case EOperacao.ALTERAR:
                    soapEnvelopeDocument.LoadXml(boleto.GerarXmlTransmissaoSegundaVia(UsuarioWbsCaixaBoleto));
                    break;
                case EOperacao.CANCELAR:
                    soapEnvelopeDocument.LoadXml(boleto.GerarXmlTransmissaoCancelamento(UsuarioWbsCaixaBoleto));
                    break;
                case EOperacao.MANUTENÇÃO:
                    soapEnvelopeDocument.LoadXml(boleto.GerarXmlConsultaBoletoCaixa(UsuarioWbsCaixaBoleto));
                    break;
            }

            return soapEnvelopeDocument;
        }
        protected void InsertSoapEnvelopeIntoWebRequest(XmlDocument soapEnvelopeXml, HttpWebRequest webRequest)
        {
            using (var stream = webRequest.GetRequestStream())
            {
                soapEnvelopeXml.Save(stream);
            }
        }
        protected static bool CustomValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors error)
        {
            return true;
        }
    }
}