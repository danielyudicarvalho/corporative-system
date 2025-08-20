namespace Domain.Logic.Entities.Diaria.Reembolso
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System;
    using static System.DateTime;

    public class DiariaReembolsoHistorico : BaseEntity
    {
        public DiariaReembolsoHistorico() { }

        public DiariaReembolsoHistorico(EAcaoDiariaReembolso acaoValorID, ESituacaoDiariaReembolso situacaoValorID, int usuarioID)
        {
            AcaoValorID = acaoValorID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = situacaoValorID;
        }

        public int DiariaReembolsoHistoricoID { get; set; }
        public int DiariaReembolsoID { get; set; }
        public EAcaoDiariaReembolso AcaoValorID { get; set; }
        public ESituacaoDiariaReembolso SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual DiariaReembolso Reembolso { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (AcaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a ação!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }
    }
}