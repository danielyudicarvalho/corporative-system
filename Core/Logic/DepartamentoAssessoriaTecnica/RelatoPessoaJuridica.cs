namespace Core.Logic.DepartamentoAssessoriaTecnica
{
    using System;
    using System.Collections.Generic;

    public class RelatoPessoaJuridica
    {
        public RelatoPessoaJuridica()
        {
            Itens = new List<RelatoPessoaJuridicaItem>();
        }

        public int RelatoID { get; set; }
        public int? GrauRisco { get; set; }
        public int? Pontuacao { get; set; }
        public DateTime? DataValidade { get; set; }
        public string RestricaoPJ { get; set; }

        public virtual Relato Relato { get; set; }
        public virtual ICollection<RelatoPessoaJuridicaItem> Itens { get; set; }
    }
}
