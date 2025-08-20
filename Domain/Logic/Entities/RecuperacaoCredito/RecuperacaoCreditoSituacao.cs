namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class RecuperacaoCreditoSituacao : BaseEntity
    {
        public RecuperacaoCreditoSituacao() { }

        public RecuperacaoCreditoSituacao(ESituacaoRecuperacaoCredito situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int RecuperacaoCreditoSituacaoID { get; set; }
        public int RecuperacaoCreditoID { get; set; }
        public ESituacaoRecuperacaoCredito SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual RecuperacaoCredito RecuperacaoCredito { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro");

            return EhValido;
        }
    }
}