namespace Core.Logic.DepartamentoAssessoriaTecnica
{
    using Administracao;
    using ConstantTypes;
    using System.Collections.Generic;

    public class Relato
    {
        public int RelatoID { get; set; }
        public string DescricaoRelato { get; set; }
        public string Voto { get; set; }
        public ESituacaoRelato? SituacaoRelatoValorID { get; set; }
        public bool? AprovacaoAdReferendum { get; set; }
        public int? PessoaAreaID { get; set; }
        
        public virtual PessoaArea PessoaArea { get; set; }
        public virtual RelatoPessoaFisica RelatoPessoaFisica { get; set; }
        public virtual RelatoPessoaJuridica RelatoPessoaJuridica { get; set; }

        public virtual ICollection<RestricaoRelato> Restricoes { get; set; }
    }
}
