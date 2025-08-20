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
//  * Modificado por: Willyan
//  * Data da modificação: 05/02/2016
//  * Observação: 
//  * ***********************************************************
// */
namespace MVC.Architecture
{
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Ouvidoria;
    using System;
    using System.Net;
    using System.Net.Mail;

    public class EnviarEmail
    {
        /// <summary>
        /// Envia a senha gerado ao e-mail do usuário
        /// </summary>
        internal bool EnviarEmailSenha(Usuario usuario, bool usuarioNovo)
        {
            string nomeArquivo = usuarioNovo ? Configuracao.GabaritoEmailCadastroUsuario : Configuracao.GabaritoEmailAlteracaoSenha;
            string msgFormatada = Util.Gabarito.Carregar(nomeArquivo);

            if (msgFormatada == string.Empty)
            {
                string msg = string.Format(@"O sistema não consegue usar o layout de email proveniente do arquivo '{0}'. Confira a exatidão do 
                    caminho especificado e da formatação do arquivo.", nomeArquivo);
                new NLogLogger().Error(msg);
                return false;
            }

            string corpoMensagem = Funcoes.Formatar(msgFormatada, usuario.Senha, Configuracao.TelefoneDeSuporte, Configuracao.EmailDeSuporte, usuario.PessoaFisica.Nome.ToUpper(),
                Configuracao.EnderecoDaAplicacao);

            return EnviarEmailNotificador(usuario.Email, corpoMensagem, true);
        }

        /// <summary>
        /// Envia um e-mail com uma nova senha para o usuário
        /// </summary>
        internal bool RelembrarSenha(string email, string urlResetSenha)
        {
            string nomeArquivo = Configuracao.GabaritoEmailRelembrarSenha;
            string msgFormatada = Util.Gabarito.Carregar(nomeArquivo);

            if (msgFormatada == string.Empty)
            {
                string msg = string.Format(@"O sistema não consegue usar o layout de email proveniente do arquivo '{0}'. Confira a exatidão do 
                    caminho especificado e da formatação do arquivo.", nomeArquivo);
                new NLogLogger().Info(msg);
                return false;
            }

            string link = string.Format("{0}/{1}?{2}={3}", Configuracao.EnderecoDaAplicacao, urlResetSenha, "TOKEN", Criptografar.Criptografa(DateTime.Now.AddHours(1) + "|" + email));
            string corpoMensagem = Funcoes.Formatar(msgFormatada, link, Configuracao.TelefoneDeSuporte, Configuracao.EmailDeSuporte);

            if (!EnviarEmailNotificador(email, corpoMensagem, true))
                return false;

            return true;

        }

        internal bool EnviarEmailNotificadorArt(Art art)
        {
            string nomeArquivo = Configuracao.GabaritoEmailArtVinculada;
            string msgFormatada = Util.Gabarito.Carregar(nomeArquivo);

            if (msgFormatada == string.Empty)
            {
                string msg = string.Format(@"O sistema não consegue usar o layout de email proveniente do arquivo '{0}'. Confira a exatidão do 
                    caminho especificado e da formatação do arquivo.", nomeArquivo);
                new NLogLogger().Info(msg);
                return false;
            }
            string corpoMensagem = Funcoes.Formatar(msgFormatada, art.Numero, art.ArtVinculada.Numero, art.TipoVinculoParticipacaoTecnicaValorID.Descricao(), art.ArtVinculada.Profissional.Nome.ToUpper(), Configuracao.TelefoneDeSuporte, Configuracao.EmailDeSuporte);
            return EnviarEmailNotificador(art.ArtVinculada.Profissional.Email, corpoMensagem, true);
        }

        internal bool EnviarEmailNotificador(string email, string corpoMensagem, bool ehHtml)
        {
            try
            {
                if (Configuracao.TipoPublicacao != "Producao")
                {
                    // se não for ambiente de produção, só manda email se for do crea // emails de teste
                    if (!email.Contains("@creams.org.br"))
                        return true;
                }

                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(RemoteServerCertificateValidationCallback);
                SmtpClient clientSMTP = new SmtpClient(Configuracao.SmtpHost, int.Parse(Configuracao.SmtpPorta));
                clientSMTP.Credentials = new NetworkCredential(Configuracao.EmailDoSistema, Configuracao.SenhaEmailDoSistema);

                MailMessage message = new MailMessage(new MailAddress(Configuracao.De.ToLower()), new MailAddress(email.ToLower()))
                {
                    IsBodyHtml = ehHtml,
                    BodyEncoding = System.Text.Encoding.UTF8,
                    Body = corpoMensagem,
                    Subject = Configuracao.NomeDoSistema
                };
                clientSMTP.EnableSsl = true;
                //clientSMTP.DeliveryMethod = SmtpDeliveryMethod.Network;
                clientSMTP.Send(message);
                message.Dispose();                
            }
            catch (Exception e)
            {
                const string msg = @"O e-mail '{0}' não pôde ser enviado do sistema porque este  não consegue enviar e-mail's. Reveja as configurações de host SMTP, firewall, 
                    antivirus dentre outras prováveis causas.";

                new NLogLogger().Error(string.Format(msg, email));
                new NLogLogger().Error(e);
                return false;
            }
            return true;
        }
        
        private bool RemoteServerCertificateValidationCallback(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
        
        internal bool EnviarEmailNotificadorManifesto(Manifesto m)
        {   
            if (m.Anonimo)
                return true;

            string nomeArquivo = Configuracao.GabaritoEmailManifesto;
            string msgFormatada = Util.Gabarito.Carregar(nomeArquivo);

            if (msgFormatada == string.Empty)
            {
                string msg = string.Format(@"O sistema não consegue usar o layout de email proveniente do arquivo '{0}'. Confira a exatidão do 
                    caminho especificado e da formatação do arquivo.", nomeArquivo);
                new NLogLogger().Info(msg);
                return false;
            }

            string estadoManifesto = string.Empty;
            if (m.SituacaoValorID == ESituacaoManifesto.AGUARDANDO_TRÂMITE)
                estadoManifesto = "registrada";
            else if (m.SituacaoValorID == ESituacaoManifesto.FINALIZADO)
                estadoManifesto = "finalizada";

            string corpoMensagem = Funcoes.Formatar(msgFormatada,
                                                    estadoManifesto, // {0}
                                                    m.ProtocoloManifesto.ProtocoloFormatado, // {1}
                                                    Configuracao.EnderecoDaAplicacao + "/ConsultaPublica/Manifesto", //{2}
                                                    Configuracao.EnderecoDaAplicacao + "/Manifesto"); //{3}

            return EnviarEmailNotificador(m.Email, corpoMensagem, true);
        }

        internal bool EnviarEmailNotificadorComunicado(string email, string mensagem)
        {
            return EnviarEmailNotificador(email, mensagem, true);
        }

        internal bool EnviarEmailNotificadorDenuncia(string email, string mensagem)
        {
            return EnviarEmailNotificador(email, mensagem, true);
        }

        //public bool EnviarEmailSendGrid()
        //{
        //    try
        //    {
        //        var minhaMensagemEmail = new SendGridMessage();
        //        minhaMensagemEmail.AddTo("joao.zago@creams.org.br");
        //        minhaMensagemEmail.From = new MailAddress("dti@creams.org.br");
        //        minhaMensagemEmail.Subject = "Teste";
        //        minhaMensagemEmail.Text = "Teste envio SendGrid novo.";
        //        /* Envia a menssasgem
        //         * ===================================================*/
        //        //var credentials = new NetworkCredential("creams", "Cvw@12$#");
        //        // Cria um transporte web para enviar email
        //        var transporteWeb = new SendGrid.Web("5u6cr0-aQy69ZtRIWnC7wg");
        //        // Enviar email
        //        transporteWeb.DeliverAsync(minhaMensagemEmail);

        //    }
        //    catch (Exception ex)
        //    {
        //        return false; 

        //    }

        //    return true;

        //}
    }
}