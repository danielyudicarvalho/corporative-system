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
    public interface IConfiguracao
    {
        /// <summary>
        /// 
        /// </summary>
        string NomeDoSistema { get; }

        /// <summary>
        /// 
        /// </summary>
        string EnderecoDaAplicacao { get; }

        /// <summary>
        /// 
        /// </summary>
        string ChaveDeAcessoConfea { get; }
        /// <summary>
        /// 
        /// </summary>
        string TipoPublicacao { get; }

        /// <summary>
        /// 
        /// </summary>
        string EnderecoReportService { get; }

        /// <summary>
        /// 
        /// </summary>
        string VersaoRelatorio { get; }

        /// <summary>
        /// 
        /// </summary>
        string UsuarioReportService { get; }

        /// <summary>
        /// 
        /// </summary>
        string SenhaReportService { get; }

        /// <summary>
        /// 
        /// </summary>
        string RevisaoSubversion { get; }

        /// <summary>
        /// 
        /// </summary>
        string VersaoPublicacao { get; }

        /// <summary>
        /// 
        /// </summary>
        string DataPublicacao { get; }

        /// <summary>
        /// 
        /// </summary>
        string ChaveCriptografica { get; }

        /// <summary>
        /// 
        /// </summary>
        string PaginaLogin { get; }

        /// <summary>
        /// 
        /// </summary>
        string PaginaVersaoNaoConfere { get; }

        /// <summary>
        /// 
        /// </summary>
        string PaginaAutenticacao { get; }

        /// <summary>
        /// 
        /// </summary>
        string PaginaDeErroFatal { get; }

        /// <summary>
        /// 
        /// </summary>
        int TimeOutSessaoUsuario { get; }

        /// <summary>
        /// 
        /// </summary>
        int ValidadeCookieEmMinutos { get; }

        /// <summary>
        /// 
        /// </summary>
        bool FinalizarComBeep { get; }

        /// <summary>
        /// 
        /// </summary>
        string TXT { get; }

        /// <summary>
        /// 
        /// </summary>
        string SmtpHost { get; }

        /// <summary>
        /// 
        /// </summary>
        string SmtpPorta { get; }

        /// <summary>
        /// 
        /// </summary>
        string TelefoneDeSuporte { get; }

        /// <summary>
        /// 
        /// </summary>
        string EmailDeSuporte { get; }

        /// <summary>
        /// 
        /// </summary>
        string SenhaEmailDoSistema { get; }
        /// <summary>
        /// 
        /// </summary>
        string EmailDoSistema { get; }

        /// <summary>
        /// 
        /// </summary>
        string GabaritoEmailNovoUsuario { get; }

        /// <summary>
        /// 
        /// </summary>
        string GabaritoEmailCadastroUsuario { get; }

        /// <summary>
        /// 
        /// </summary>
        string GabaritoEmailRelembrarSenha { get; }

        /// <summary>
        /// 
        /// </summary>
        string GabaritoEmailAlteracaoSenha { get; }

        /// <summary>
        /// 
        /// </summary>
        string GabaritoEmailArtVinculada { get; }

        /// <summary>
        /// 
        /// </summary>
        string GabaritoEmailManifesto { get; }

        /// <summary>
        /// 
        /// </summary>
        string CodigoCreaConfea { get; }

        /// <summary>
        /// 
        /// </summary>
        string PathImagensUsuario { get; }

        /// <summary>
        /// 
        /// </summary>
        string NomeDoBancoArquivoAtivo { get; }

        /// <summary>
        /// 
        /// </summary>
        string UrlWsIagroAgrotoxicoCulturasCULTURAS { get; }

        /// <summary>
        /// 
        /// </summary>
        string UrlWsIagroAgrotoxicoCulturasPRAGASDIAGNOSTICOS { get; }

        /// <summary>
        /// 
        /// </summary>
        string UrlWsIagroAgrotoxicoCulturasPRODUTOS { get; }

        
        
        string UrlCartaoAsteroide { get; }


        /// <summary>
        /// 
        /// </summary>
        /// 
        string UrlSiteCrea { get; }

        /// <summary>
        /// 
        /// </summary>
        string ChaveDeAcessoProfissionalSistemaService { get; }

        /// <summary>
        /// 
        /// </summary>
        string ChaveDeAcessoUsuarioWbsCrea { get; }

        /// <summary>
        /// 
        /// </summary>

        string EnderecoWbs { get; }



        /// <summary>
        /// 
        /// </summary>
        string ClientIdGovBr { get;  }

        /// <summary>
        /// 
        /// </summary>
        string ClientSecretGovBr { get; }

        /// <summary>
        /// 
        /// </summary>
        string ClientIdClienteSecretGovBr { get; }

        /// <summary>
        /// 
        /// </summary>
        string CodeChallengeGovBr { get; }

        /// <summary>
        /// 
        /// </summary>
        string CodeVerifierGovBr { get; }


        /// <summary>
        /// 
        /// </summary>
        string UrlProviderGovBr { get; }

        /// <summary>
        /// 
        /// </summary>

        string UrlServicoSeloGovBr { get; }

        /// <summary>
        /// 
        /// </summary>

        string ClientIdGovBrAssinatura { get; }

        /// <summary>
        /// 
        /// </summary>

        string SecretGovBrAssinatura { get; }

        /// <summary>
        /// 
        /// </summary>

        string ServidorOAuthGovBr { get; }

        /// <summary>
        /// 
        /// </summary>

        string ServidorCertificadoGovBr { get; }

    }
}