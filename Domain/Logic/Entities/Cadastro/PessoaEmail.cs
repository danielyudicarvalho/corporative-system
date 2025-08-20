namespace Domain.Logic.Entities.Cadastro
{
    using Commons.Util;
    using ConstantTypes;
    using System.Linq;
    using static System.DateTime;

    public partial class Pessoa
    {
        public bool EnviarEmailConfirmacao()
        {
            return !string.IsNullOrEmpty(NovoEmail);
        }

        public bool PossuiEmailValidoPreenchido()
        {
            return !string.IsNullOrEmpty(Email) && Email.ValidaEmail();
        }

        internal void GerarNovoLogDeEmail(string novoEmail, int usuarioID)
        {
            SubstituirLogEmailPendente(usuarioID);

            var logEmail = new PessoaLogEmail(this, novoEmail, usuarioID);
            if (logEmail.EstadoValido())
                LogEmails.Add(logEmail);
            else
            {
                AdicionarMensagens(logEmail.ObterMensagens());
                EhValido = false;
            }
        }

        private void ValidarEmail()
        {
            //novo email informado na edicao
            if (string.IsNullOrEmpty(NovoEmail))
            {
                if (string.IsNullOrEmpty(Email))
                    AdicionarQuebraDeRegra("Informe o e-mail!");
                else if (!Email.ValidaEmail())
                    AdicionarQuebraDeRegra("Informe um e-mail válido!");
            }
            else if (!NovoEmail.ValidaEmail())
                AdicionarQuebraDeRegra("Informe um e-mail válido!");
        }
        private void SubstituirLogEmailPendente(int usuarioID)
        {
            if (!ExisteLogPendente) return;

            foreach (var logEmail in LogEmails.Where(l => l.SituacaoEmailValorID == ESituacaoEmail.PENDENTE))
            {
                logEmail.SituacaoEmailValorID = ESituacaoEmail.SUBSTITUÍDO;
                logEmail.DataAtualizacao = Now;
                logEmail.UsuarioAtualizacaoID = usuarioID;
            }
        }
    }
}