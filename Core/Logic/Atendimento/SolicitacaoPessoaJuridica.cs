namespace Core.Logic.Atendimento
{
    using System.Collections.Generic;

    public class SolicitacaoPessoaJuridica
    {
        public SolicitacaoPessoaJuridica()
        {
            ResponsaveisTecnicos = new List<SolicitacaoPessoaJuridicaItem>();
        }

        public int SolicitacaoID { get; set; }
        public string GrauRisco { get; set; }
        public int? NumeroEmpregados { get; set; }

        public virtual Solicitacao Solicitacao { get; set; }
        public virtual ICollection<SolicitacaoPessoaJuridicaItem> ResponsaveisTecnicos { get; set; }
    }
}
