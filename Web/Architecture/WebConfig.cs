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

using System;
using System.Collections.Specialized;
using System.Configuration;

// Summary description for WebConfig
namespace MVC.Architecture
{

    /// <summary>
    /// Esta classe implementa um Wrapper para acesso ao arquivo de configuração Web.config
    /// </summary>
    internal class WebConfig : IConfiguracao
    {
        private static WebConfig INSTANCIA = null;
        private static NameValueCollection CONFIGURACAO = null;

        /// <summary>
        /// O singleton do Web.config
        /// </summary>
        public static WebConfig Instancia => INSTANCIA ?? (INSTANCIA = new WebConfig(ConfigurationManager.AppSettings));

        /// <summary>
        /// Informa o endereço em que a aplicação foi publicada.
        /// </summary>
        public string EnderecoDaAplicacao => CONFIGURACAO.Get("EnderecoDaAplicacao");

        /// <summary>
        /// Informa a chave de acesso do wcf confea
        /// </summary>
        public string ChaveDeAcessoConfea => CONFIGURACAO.Get("ChaveDeAcessoConfea");

        /// <summary>
        /// Informa o caminho físico em que a aplicação está sendo executada (muito útil, por sinal).
        /// </summary>
        public string CaminhoFisicoAplicacao => AppDomain.CurrentDomain.BaseDirectory;

        /// <summary>
        /// Informa o nome do sistema. Este nome é utilizado como subject nos e-mails enviados pelo sistema
        /// e como nome do arquivo de log mantido pela aplicação.
        /// </summary>
        public string NomeDoSistema => CONFIGURACAO.Get("NomeDoSistema");

        /// <summary>
        /// Informa url do servidor de relatórios.
        /// </summary>
        public string EnderecoReportService => CONFIGURACAO.Get("EnderecoReportService");

        /// <summary>
        /// Informa Usuario do servidor de relatórios.
        /// </summary>
        public string UsuarioReportService => CONFIGURACAO.Get("UsuarioReportService");

        /// <summary>
        /// Informa a Senha do usuario do servidor de relatórios.
        /// </summary>
        public string SenhaReportService => CONFIGURACAO.Get("SenhaReportService");

        /// <summary>
        /// Informa a versão do ambiente de relatórios.
        /// </summary>
        public string VersaoRelatorio => CONFIGURACAO.Get("VersaoRelatorio");

        /// <summary>
        /// Informa a página de erro fatal que a aplicação utilizará se não for capaz de 
        /// tratar adequadamente o erro informado.
        /// </summary>
        public string PaginaDeErroFatal => CONFIGURACAO.Get("PaginaDeErroFatal");

        /// <summary>
        /// Informa a página de login que o usuário será direcionado.
        /// </summary>
        public string PaginaLogin => CONFIGURACAO.Get("PaginaLogin");

        /// <summary>
        /// Informa a página quando a versão do sistema não é a mesma do web config  que o usuário será direcionado.
        /// </summary>
        public string PaginaVersaoNaoConfere => CONFIGURACAO.Get("PaginaVersaoNaoConfere");

        /// <summary>
        /// Informa o período máximo de tempo que um usuário inativo manterá uma sessão aberta
        /// na aplicação.
        /// </summary>
        public int TimeOutSessaoUsuario
        {
            get
            {
                int timeOut;
                if (Int32.TryParse(CONFIGURACAO.Get("TimeOutSessaoUsuario"), out timeOut))
                    return timeOut;
                return 20;
            }
        }

        /// <summary>
        /// Informa o período máximo de tempo que um cookie deverá existir
        /// na aplicação.
        /// </summary>
        public int ValidadeCookieEmMinutos
        {
            get
            {
                int timeOut;
                if (Int32.TryParse(CONFIGURACAO.Get("ValidadeCookieEmMinutos"), out timeOut))
                    return timeOut;
                return 10;
            }
        }

        /// <summary>
        /// Informa o link para o manual do usuário.
        /// </summary>
        public string LinkManualDoUsuario => CONFIGURACAO.Get("LinkManualDoUsuario");

        /// <summary>
        /// Informa o caminho onde é mantido imagens de segurança utilizadas para
        /// atrapalhar possíveis OCR's quando do pedido de alteração de senha.
        /// </summary>
        public string CaminhoImagensSeguranca => CaminhoFisicoAplicacao + CONFIGURACAO.Get("CaminhoImagensSeguranca");

        /// <summary>
        /// Informa o tipo de publicação. Desenvolvimento, Protótipo ou Produção. O sistema
        /// minimamente irá se adequar ao tipo de publicação informado.
        /// </summary>
        public string TipoPublicacao => CONFIGURACAO.Get("TipoPublicacao");

        /// <summary>
        /// Informa a chave de criptográfica utilizada pela aplicação para criptografias
        /// internas.
        /// </summary>
        public string ChaveCriptografica => ".::50R$ D 1956076823 A - Deus seja louvado::.";

        /// <summary>
        /// Informa a revisão do subversion que foi submetida esta versão da aplicação.
        /// </summary>
        public string RevisaoSubversion => CONFIGURACAO.Get("RevisaoSubversion");

        /// <summary>
        /// Informa se é para ser emitido um som de beep quando do restart do servidor 
        /// Web.
        /// </summary>
        public bool FinalizarComBeep
        {
            get
            {
                bool comBeep;
                if (Boolean.TryParse(CONFIGURACAO.Get("FinalizarComBeep"), out comBeep))
                    return comBeep;
                return false;
            }
        }

        /// <summary>
        /// Informa a MQuery String utilizada para testar a aplicação
        /// </summary>
        public string TXT => CONFIGURACAO.Get("TXT");

        /// <summary>
        /// Informa a versão da publicação
        /// </summary>
        public string VersaoPublicacao => CONFIGURACAO.Get("VersaoPublicacao");

        /// <summary>
        /// Informa a data da publicação
        /// </summary>
        public string DataPublicacao => CONFIGURACAO.Get("DataPublicacao");

        /// <summary>
        /// Informa a url da página para autenticação do sistema
        /// </summary>
        public string PaginaAutenticacao => CONFIGURACAO.Get("PaginaAutenticacao");

        /// <summary>
        /// Informa o email que o sistema terá.
        /// </summary>
        public string EmailDoSistema => CONFIGURACAO.Get("EmailDoSistema");

        /// <summary>
        /// Informa o email do suporte da IAGRO.
        /// </summary>
        public string EmailSuporteIagro => CONFIGURACAO.Get("EmailSuporteIagro");

        /// <summary>
        /// Informa a senha de e-mail que o sistema terá.
        /// </summary>
        public string SenhaEmailDoSistema => CONFIGURACAO.Get("SenhaEmailDoSistema");

        /// <summary>
        /// Informa o host smtp utilizado pela aplicação para envio de emails.
        /// </summary>
        public string SmtpHost => CONFIGURACAO.Get("SmtpHost");

        /// <summary>
        /// Informa o caminho físico em que é mantido o gabarito do email a ser
        /// enviado pela página de suporte.
        /// </summary>
        public string GabaritoEmailSuporte => CaminhoFisicoAplicacao + CONFIGURACAO.Get("GabaritoEmailSuporte");

        /// <summary>
        /// Informa o host smtp utilizado pela aplicação para envio de emails.
        /// </summary>
        public string SmtpPorta => CONFIGURACAO.Get("SmtpPorta");

        /// <summary>
        /// Informa o telefone de suporte do sistema.
        /// </summary>
        public string TelefoneDeSuporte => CONFIGURACAO.Get("TelefoneDeSuporte");

        /// <summary>
        /// Informa o email de suporte do sistema. 
        /// </summary>
        public string EmailDeSuporte => CONFIGURACAO.Get("EmailDeSuporte");

        /// <summary>
        /// Informa o caminho físico em que é mantido o gabarito do email a ser
        /// enviado para o usuário quando do seu cadastro.
        /// </summary>
        public string GabaritoEmailNovoUsuario => CaminhoFisicoAplicacao + CONFIGURACAO.Get("GabaritoEmailNovoUsuario");

        /// <summary>
        /// Informa o caminho físico em que é mantido o gabarito do email a ser
        /// enviado para o usuário quando do seu cadastro.
        /// </summary>
        public string GabaritoEmailCadastroUsuario => CaminhoFisicoAplicacao + CONFIGURACAO.Get("GabaritoEmailCadastroUsuario");

        /// <summary>
        /// Informa o caminho físico em que é mantido o gabarito do email a ser 
        /// enviado para o usuário quando do pedido para relembrar sua senha.
        /// </summary>
        public string GabaritoEmailRelembrarSenha => CaminhoFisicoAplicacao + CONFIGURACAO.Get("GabaritoEmailRelembrarSenha");

        /// <summary>
        /// Informa o caminho físico em que é mantido o gabarito do email a ser
        /// enviado para o usuárioquando do pedido de alteração da sua senha.
        /// </summary>
        public string GabaritoEmailAlteracaoSenha => CaminhoFisicoAplicacao + CONFIGURACAO.Get("GabaritoEmailAlteracaoSenha");

        /// <summary>
        /// 
        /// </summary>
        public string GabaritoEmailManifesto => CaminhoFisicoAplicacao + CONFIGURACAO.Get("GabaritoEmailManifesto");

        /// <summary>
        /// Informa o caminho físico em que é mantido a imagem do usuário
        /// </summary>
        public string PathImagensUsuario => CONFIGURACAO.Get("PathImagensUsuario");

        /// <summary>
        /// Informa o nome do banco de imagens ativo
        /// </summary>
        public string NomeDoBancoArquivoAtivo => CONFIGURACAO.Get("NomeDoBancoArquivoAtivo");

        /// <summary>
        /// 
        /// </summary>
        public string GabaritoEmailArtVinculada => CaminhoFisicoAplicacao + CONFIGURACAO.Get("GabaritoEmailArtVinculada");

        /// <summary>
        /// 
        /// </summary>
        public string CodigoCreaConfea => CONFIGURACAO.Get("CodigoCreaConfea");

        /// <summary>
        /// 
        /// </summary>
        public string UrlWsIagroAgrotoxicoCulturasCULTURAS => CONFIGURACAO.Get("UrlWsIagroAgrotoxicoCulturasCULTURAS");

        public string UrlWsESaniagroToken
        {
            get { return CONFIGURACAO.Get("UrlWsESaniagroToken"); }
        }
        /// <summary>
        /// 
        /// </summary>
        public string UrlWsIagroAgrotoxicoCulturasPRAGASDIAGNOSTICOS => CONFIGURACAO.Get("UrlWsIagroAgrotoxicoCulturasPRAGASDIAGNOSTICOS");

        public string UrlWsESaniagroTokenChave
        {
            get { return CONFIGURACAO.Get("UrlWsESaniagroTokenChave"); }
        }

        /// <summary>
        /// 
        /// </summary>
        public string UrlWsIagroAgrotoxicoCulturasPRODUTOS => CONFIGURACAO.Get("UrlWsIagroAgrotoxicoCulturasPRODUTOS");



        public string UrlCartaoAsteroide => CONFIGURACAO.Get("UrlCartaoAsteroide");


        /// <summary>
        /// 
        /// </summary>
        public string UrlSiteCrea => CONFIGURACAO.Get("UrlSiteCrea");

        /// <summary>
        /// 
        /// </summary>
        public string ChaveDeAcessoProfissionalSistemaService => CONFIGURACAO.Get("ChaveDeAcessoProfissionalSistemaService");

        /// <summary>
        /// Informa a chave de acesso do wcf confea
        /// </summary>
        public string ChaveDeAcessoUsuarioWbsCrea => CONFIGURACAO.Get("ChaveDeAcessoUsuarioWbsCrea");

        /// <summary>
        ///
        /// </summary>
        public string EnderecoWbs => CONFIGURACAO.Get("EnderecoWbs");

        
        /// <summary>
        /// 
        /// </summary>
        public string ClientIdGovBr => CONFIGURACAO.Get("ClientIdGovBr");

        /// <summary>
        /// 
        /// </summary>
        public string ClientSecretGovBr => CONFIGURACAO.Get("ClientSecretGovBr");

        /// <summary>
        /// 
        /// </summary>
        public string CodeChallengeGovBr => CONFIGURACAO.Get("CodeChallengeGovBr");

        /// <summary>
        /// 
        /// </summary>
        public string ClientIdClienteSecretGovBr => CONFIGURACAO.Get("ClientIdClienteSecretGovBr");

        /// <summary>
        /// 
        /// </summary>
        public string CodeVerifierGovBr => CONFIGURACAO.Get("CodeVerifierGovBr");

        /// <summary>
        /// 
        /// </summary>
        public string UrlProviderGovBr => CONFIGURACAO.Get("UrlProviderGovBr");

        /// <summary>
        /// 
        /// </summary>
        public string UrlServicoSeloGovBr => CONFIGURACAO.Get("UrlServicoSeloGovBr");

        /// <summary>
        /// 
        /// </summary>
        public string ServidorOAuthGovBr => CONFIGURACAO.Get("ServidorOAuthGovBr");

        /// <summary>
        /// 
        /// </summary>
        public string ServidorCertificadoGovBr => CONFIGURACAO.Get("ServidorCertificadoGovBr");


        /// <summary>
        /// 
        /// </summary>
        public string ClientIdGovBrAssinatura => CONFIGURACAO.Get("ClientIdGovBrAssinatura");

        /// <summary>
        /// 
        /// </summary>
        public string SecretGovBrAssinatura => CONFIGURACAO.Get("SecretGovBrAssinatura");

        /// <summary>
        /// Inicializa o singleton do Web.config.
        /// </summary>
        private WebConfig(NameValueCollection config)
        {
            CONFIGURACAO = config;
        }
    }
}