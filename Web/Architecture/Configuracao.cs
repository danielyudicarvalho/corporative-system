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
    /// <summary>
    /// 
    /// </summary>
    public static class Configuracao
    {
        private static IConfiguracao CONFIGURACAO = null;
        private const string NaoInformado = "Não informado";

        /// <summary>
        /// 
        /// </summary>
        public static IConfiguracao Instancia
        {
            get { return CONFIGURACAO; }
            set { CONFIGURACAO = CONFIGURACAO ?? value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public static string EnderecoDaAplicacao => CONFIGURACAO.EnderecoDaAplicacao ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string ChaveDeAcessoConfea => CONFIGURACAO.ChaveDeAcessoConfea ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string TipoPublicacao => CONFIGURACAO.TipoPublicacao ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string GabaritoEmailNovoUsuario => CONFIGURACAO.GabaritoEmailNovoUsuario ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string GabaritoEmailCadastroUsuario => CONFIGURACAO.GabaritoEmailCadastroUsuario ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string GabaritoEmailAlteracaoSenha => CONFIGURACAO.GabaritoEmailAlteracaoSenha ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string GabaritoEmailRelembrarSenha => CONFIGURACAO.GabaritoEmailRelembrarSenha ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string GabaritoEmailArtVinculada => CONFIGURACAO.GabaritoEmailArtVinculada ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string GabaritoEmailManifesto => CONFIGURACAO.GabaritoEmailManifesto ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string NomeDoSistema => CONFIGURACAO.NomeDoSistema ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string EnderecoReportService => CONFIGURACAO.EnderecoReportService;

        /// <summary>
        /// 
        /// </summary>
        public static string VersaoRelatorio => CONFIGURACAO.VersaoRelatorio;

        /// <summary>
        /// 
        /// </summary>
        public static string UsuarioReportService => CONFIGURACAO.UsuarioReportService;

        /// <summary>
        /// 
        /// </summary>
        public static string SenhaReportService => CONFIGURACAO.SenhaReportService;

        /// <summary>
        /// 
        /// </summary>
        public static string ChaveCriptografica => CONFIGURACAO.ChaveCriptografica;

        /// <summary>
        /// 
        /// </summary>
        public static string VersaoPublicacao => CONFIGURACAO.VersaoPublicacao ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string DataPublicacao => CONFIGURACAO.DataPublicacao ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string RevisaoSubversion => CONFIGURACAO.RevisaoSubversion ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string PaginaDeErroFatal => CONFIGURACAO.PaginaDeErroFatal;

        /// <summary>
        /// 
        /// </summary>
        public static string PaginaLogin => CONFIGURACAO.PaginaLogin;

        /// <summary>
        /// 
        /// </summary>
        public static string PaginaVersaoNaoConfere => CONFIGURACAO.PaginaVersaoNaoConfere;

        /// <summary>
        /// 
        /// </summary>
        public static string PaginaAutenticacao => CONFIGURACAO.PaginaAutenticacao;

        /// <summary>
        /// 
        /// </summary>
        public static int TimeOutSessaoUsuario => CONFIGURACAO.TimeOutSessaoUsuario;

        /// <summary>
        /// 
        /// </summary>
        public static int ValidadeCookieEmMinutos => CONFIGURACAO.ValidadeCookieEmMinutos;

        /// <summary>
        /// 
        /// </summary>
        public static bool FinalizarComBeep => CONFIGURACAO.FinalizarComBeep;

        /// <summary>
        /// 
        /// </summary>
        public static string TXT => CONFIGURACAO.TXT;

        /// <summary>
        /// 
        /// </summary>
        public static string EmailDoSistema => CONFIGURACAO.EmailDoSistema;

        /// <summary>
        /// 
        /// </summary>
        public static string SenhaEmailDoSistema => CONFIGURACAO.SenhaEmailDoSistema;

        /// <summary>
        /// 
        /// </summary>
        public static string SmtpHost => CONFIGURACAO.SmtpHost;

        /// <summary>
        /// 
        /// </summary>
        public static string SmtpPorta => CONFIGURACAO.SmtpPorta ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string TelefoneDeSuporte => CONFIGURACAO.TelefoneDeSuporte ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string EmailDeSuporte => CONFIGURACAO.EmailDeSuporte ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string De => CONFIGURACAO.EmailDoSistema ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string PathImagensUsuario => CONFIGURACAO.PathImagensUsuario ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string CodigoCreaConfea => CONFIGURACAO.CodigoCreaConfea ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string UrlSiteCrea => CONFIGURACAO.UrlSiteCrea ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string ChaveDeAcessoUsuarioWbsCrea => CONFIGURACAO.ChaveDeAcessoUsuarioWbsCrea ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string EnderecoWbs => CONFIGURACAO.EnderecoWbs ?? NaoInformado;

        
        /// <summary>
        /// 
        /// </summary>
        public static string ClientIdGovBr => CONFIGURACAO.ClientIdGovBr ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string ClientSecretGovBr => CONFIGURACAO.ClientSecretGovBr ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string ClientIdClienteSecretGovBr => CONFIGURACAO.ClientIdClienteSecretGovBr ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string CodeChallengeGovBr => CONFIGURACAO.CodeChallengeGovBr ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string CodeVerifierGovBr => CONFIGURACAO.CodeVerifierGovBr ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string UrlProviderGovBr => CONFIGURACAO.UrlProviderGovBr ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string UrlServicoSeloGovBr => CONFIGURACAO.UrlServicoSeloGovBr ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string ClientIdGovBrAssinatura => CONFIGURACAO.ClientIdGovBrAssinatura ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string SecretGovBrAssinatura => CONFIGURACAO.SecretGovBrAssinatura ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string ServidorOAuthGovBr => CONFIGURACAO.ServidorOAuthGovBr ?? NaoInformado;

        /// <summary>
        /// 
        /// </summary>
        public static string ServidorCertificadoGovBr => CONFIGURACAO.ServidorCertificadoGovBr ?? NaoInformado;
    }
}
