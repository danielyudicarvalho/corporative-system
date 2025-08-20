namespace Infra.Architecture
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
    using Domain.Logic.Interfaces.Infra.Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Service.Modules.Administracao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;

    public class EnviarEmail : BaseEntity, IEnviarEmail
    {
        private ConfiguracaoSistema _configuracaoSistema;
        private readonly IMensagemPadraoService _mensagemPadraoService;
        private readonly IConfiguracaoSistemaService _configuracaoSistemaService;

        public EnviarEmail(IConfiguracaoSistemaService configuracaoSistemaService, IMensagemPadraoService mensagemPadraoService)
        {
            _mensagemPadraoService = mensagemPadraoService;
            _configuracaoSistemaService = configuracaoSistemaService;
        }

        /// <summary>
        /// Envia a senha gerado ao e-mail do usuário
        /// </summary>
        public void EnviarEmailSenha(Usuario usuario, bool usuarioNovo)
        {
            ObterConfiguracaoSistema();
            if (!EhValido) return;

            var nomeArquivo  = ObterEnderecoFisicoDaAplicacao();
            nomeArquivo += usuarioNovo ? _configuracaoSistema.GabaritoEmailCadastroUsuario : _configuracaoSistema.GabaritoEmailAlteracaoSenha;

            var msgFormatada = Util.Gabarito.Carregar(nomeArquivo);
            if (msgFormatada == string.Empty)
            {
                AdicionarMensagem($"O sistema não consegue usar o layout de email proveniente do arquivo '{nomeArquivo}'. Confira a exatidão do caminho especificado e da formatação do arquivo.", ETipoMensagem.ERRO_DE_VALIDAÇÃO); ;
                EhValido = false;
                return;
            }

            var corpoMensagem = Funcoes.Formatar(msgFormatada, usuario.NovaSenhaGerada, _configuracaoSistema.TelefoneDeSuporte, _configuracaoSistema.EmailDeSuporte, usuario.PessoaFisica.Nome.ToUpper(), _configuracaoSistema.EnderecoDaAplicacao);
            EnviarEmailNotificador(usuario.Email, corpoMensagem, true);
        }

        /// <summary>
        /// Envia um e-mail com uma nova senha para o usuário
        /// </summary>
        public void RelembrarSenha(string email, string urlResetSenha)
        {
            ObterConfiguracaoSistema();
            if (!EhValido) return;

            var nomeArquivo = _configuracaoSistema.GabaritoEmailRelembrarSenha;
            var msgFormatada = Util.Gabarito.Carregar(nomeArquivo);

            if (msgFormatada == string.Empty)
            {
                AdicionarMensagem($"O sistema não consegue usar o layout de email proveniente do arquivo '{nomeArquivo}'. Confira a exatidão do caminho especificado e da formatação do arquivo.", ETipoMensagem.ERRO_DE_VALIDAÇÃO); ;
                EhValido = false;
                return;
            }

            var link = $"{_configuracaoSistema.EnderecoDaAplicacao}/{urlResetSenha}?{"TOKEN"}={Criptografar.Criptografa(DateTime.Now.AddHours(1) + "|" + email)}";
            var corpoMensagem = Funcoes.Formatar(msgFormatada, link, _configuracaoSistema.TelefoneDeSuporte, _configuracaoSistema.EmailDeSuporte);

            EnviarEmailNotificador(email, corpoMensagem, true);
        }

        public void TrocaEmail(string email, string urlConfirmacao)
        {
            ObterConfiguracaoSistema();
            if (!EhValido) return;

            var link = $"{_configuracaoSistema.EnderecoDaAplicacao}/{urlConfirmacao}";
            EnviarEmailNotificador(email, ETipoMensagemPadrao.Troca_De_E___mail, new object[] { link, _configuracaoSistema.TelefoneDeSuporte, _configuracaoSistema.EmailDeSuporte });
        }

        public void EnviarEmailNotificadorArt(Art art)
        {
            ObterConfiguracaoSistema();
            if (!EhValido) return;

            var nomeArquivo = _configuracaoSistema.GabaritoEmailArtVinculada;
            var msgFormatada = Util.Gabarito.Carregar(nomeArquivo);
            if (msgFormatada == string.Empty)
            {
                AdicionarMensagem($"O sistema não consegue usar o layout de email proveniente do arquivo '{nomeArquivo}'. Confira a exatidão do caminho especificado e da formatação do arquivo.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var corpoMensagem = Funcoes.Formatar(msgFormatada, art.Numero, art.ArtVinculada.Numero, art.TipoVinculoParticipacaoTecnicaValorID.Descricao(), art.ArtVinculada.Profissional.Nome.ToUpper(), _configuracaoSistema.TelefoneDeSuporte, _configuracaoSistema.EmailDeSuporte);
            EnviarEmailNotificador(art.ArtVinculada.Profissional.Email, corpoMensagem, true);
        }

        public void EnviarEmailNotificador(string email, string corpoMensagem, bool ehHtml)
        {
            EnviarEmailNotificador(email, corpoMensagem, ehHtml, null);
        }

        public void EnviarEmailNotificador(string email, string corpoMensagem, bool ehHtml, string assunto)
        {
            ObterConfiguracaoSistema();
            if (!EhValido) return;

            try
            {
                // se não for ambiente de produção, só manda email se for do crea // emails de teste
                if (_configuracaoSistema.TipoPublicacaoEnum != ETipoPublicacao.PRODUÇÃO && !email.Contains("@creams.org.br")) return;

                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(RemoteServerCertificateValidationCallback);
                var clientSmtp = new SmtpClient(_configuracaoSistema.SmtpHost, int.Parse(_configuracaoSistema.SmtpPorta))
                {
                    Credentials = new NetworkCredential(_configuracaoSistema.EmailDoSistema, _configuracaoSistema.SenhaEmailDoSistema)
                    , EnableSsl = true
                };
                var message = new MailMessage(new MailAddress(_configuracaoSistema.EmailDoSistema.ToLower()), new MailAddress(email.ToLower()))
                {
                    IsBodyHtml = ehHtml,
                    BodyEncoding = System.Text.Encoding.UTF8,
                    Body = corpoMensagem,
                    Subject = string.IsNullOrEmpty(assunto) ? _configuracaoSistema.NomeDoSistema : $"{_configuracaoSistema.NomeDoSistema} - {assunto}"
                };

                clientSmtp.Send(message);
                message.Dispose();
            }
            catch (Exception e)
            {
                AdicionarMensagem("O e-mail '{0}' não pôde ser enviado do sistema porque este  não consegue enviar e-mail's. Reveja as configurações de host SMTP, firewall, antivirus dentre outras prováveis causas.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                new NLogLogger().Error(e);
            }
        }

        private bool RemoteServerCertificateValidationCallback(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        public void EnviarEmailNotificadorManifesto(Manifesto m)
        {
            ObterConfiguracaoSistema();
            if (!EhValido || m.Anonimo) return;

            var nomeArquivo = _configuracaoSistema.GabaritoEmailManifesto;
            var msgFormatada = Util.Gabarito.Carregar(nomeArquivo);

            if (msgFormatada == string.Empty)
            {
                AdicionarMensagem($"O sistema não consegue usar o layout de email proveniente do arquivo '{nomeArquivo}'. Confira a exatidão do caminho especificado e da formatação do arquivo.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var estadoManifesto = string.Empty;
            switch (m.SituacaoValorID)
            {
                case ESituacaoManifesto.AGUARDANDO_TRÂMITE:
                    estadoManifesto = "registrada";
                    break;
                case ESituacaoManifesto.FINALIZADO:
                    estadoManifesto = "finalizada";
                    break;
            }

            var corpoMensagem = Funcoes.Formatar(msgFormatada, estadoManifesto, m.ProtocoloManifesto.ProtocoloFormatado, _configuracaoSistema.EnderecoDaAplicacao + "/ConsultaPublica/Manifesto", _configuracaoSistema.EnderecoDaAplicacao + "/Manifesto");
            EnviarEmailNotificador(m.Email, corpoMensagem, true);
        }

        public void EnviarEmailNotificador(string email, ETipoMensagemPadrao tipoMensagemPadrao, object[] argumentos)
        {
            EnviarEmailNotificador(email, tipoMensagemPadrao, argumentos, null);
        }

        public void EnviarEmailNotificador(string email, ETipoMensagemPadrao tipoMensagemPadrao, object[] argumentos, string assunto)
        {
            ObterConfiguracaoSistema();
            if (!EhValido) return;

            var mensagemPadrao = _mensagemPadraoService.ObterMensagemPadraoAtiva(tipoMensagemPadrao, argumentos);
            if (!mensagemPadrao.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(mensagemPadrao.ObterMensagens());
                return;
            }

            EnviarEmailNotificador(email, mensagemPadrao.MensagemFormatada, mensagemPadrao.EhHtml, assunto);
            if (EhValido)
                AdicionarMensagem($"Um e-mail de notificação foi enviado para <strong>{email}</strong>!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem($"Não foi possível enviar o e-mail de notificação para <strong>{email}</strong>!", ETipoMensagem.ERRO);
        }

        private void ObterConfiguracaoSistema()
        {
            if (_configuracaoSistema != null) return;

            _configuracaoSistema = _configuracaoSistemaService.ObterConfiguracaoAtiva();

            EhValido = _configuracaoSistema.EhValido;
            if (!_configuracaoSistema.EhValido) AdicionarMensagens(_configuracaoSistema.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        private string ObterEnderecoFisicoDaAplicacao()
        {
            return AppDomain.CurrentDomain.BaseDirectory;
        }
    }
}