namespace Domain.Logic.Entities.Financeiro.Boleto
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System;

    public class BoletoHistorico : BaseEntity
    {
        public BoletoHistorico() { }

        public BoletoHistorico(ESituacaoBoleto situacao, int usuarioID)
        {
            SituacaoValorID = situacao;
            AtribuirUsuarioEData(usuarioID);
        }

        public BoletoHistorico(bool executouRotinaAposBaixa, int usuarioID)
        {
            ExecutouRotinaAposBaixa = executouRotinaAposBaixa;
            AtribuirUsuarioEData(usuarioID);
        }

        public int BoletoHistoricoID { get; set; }
        public int BoletoID { get; set; }
        public ESituacaoBoleto? SituacaoValorID { get; set; }
        public bool? ExecutouRotinaAposBaixa { get; set; }
        public DateTime Data { get; set; }
        public int UsuarioID { get; set; }
        public virtual Boleto Boleto { get; set; }
        public virtual Usuario Usuario { get; set; }

        public override bool EstadoValido()
        {
            if (SituacaoValorID == null && ExecutouRotinaAposBaixa == null)
                AdicionarQuebraDeRegra("Informe a Situação ou Execução Rotina após baixa!");

            if (Data == DateTime.MinValue)
                AdicionarQuebraDeRegra("Data não informada!");

            if (UsuarioID <= 0)
                AdicionarQuebraDeRegra("Usuário não informado!");

            return EhValido;
        }

        private void AtribuirUsuarioEData(int usuarioID)
        {
            Data = DateTime.Now;
            UsuarioID = usuarioID;
        }
    }
}