namespace Domain.Logic.Entities.Atendimento
{
    public partial class SolicitacaoMotivo
    {
        public int  SolicitacaoID { get; set; }
        public string Motivo { get; set; }

        public Solicitacao Solicitacao { get; set; } 
    }
}
