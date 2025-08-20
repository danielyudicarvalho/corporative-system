namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class ReuniaoSituacao : BaseEntity
    {
        public ReuniaoSituacao() { }

        public ReuniaoSituacao(ESituacaoReuniao situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ReuniaoSituacaoID { get; set; }
        public int ReuniaoID { get; set; }
        public ESituacaoReuniao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual Reuniao Reuniao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }
    }
}