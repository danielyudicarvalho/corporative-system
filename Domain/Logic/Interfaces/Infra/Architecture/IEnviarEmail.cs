namespace Domain.Logic.Interfaces.Infra.Architecture
{
    using Entities.Art;
    using Entities.Autenticacao;
    using ConstantTypes.Cadastro;
    using Entities.Ouvidoria;
    using System.Collections.Generic;
    using Commons.Util;

    public interface IEnviarEmail
    {
        bool EhValido { get; set; }

        List<Mensagem> ObterMensagens();
        void AdicionarMensagens(List<Mensagem> mensagens);
        void AdicionarMensagem(string mensagem, ETipoMensagem mensagemTipo);
        void EnviarEmailSenha(Usuario usuario, bool usuarioNovo);
        void RelembrarSenha(string email, string urlResetSenha);
        void EnviarEmailNotificadorArt(Art art);
        void EnviarEmailNotificadorManifesto(Manifesto manifesto);
        void EnviarEmailNotificador(string email, string corpoMensagem, bool ehHtml);
        void EnviarEmailNotificador(string email, string corpoMensagem, bool ehHtml, string assunto);
        void EnviarEmailNotificador(string email, ETipoMensagemPadrao tipoMensagemPadrao, object[] argumentos);
        void EnviarEmailNotificador(string email, ETipoMensagemPadrao tipoMensagemPadrao, object[] argumentos, string assunto);
        void TrocaEmail(string email, string urlConfirmacao);
    }
}