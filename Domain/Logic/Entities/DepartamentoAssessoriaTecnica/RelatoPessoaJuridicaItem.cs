namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using ConstantTypes;

    public class RelatoPessoaJuridicaItem
    {
        public RelatoPessoaJuridicaItem()
        {
        }

        public int RelatoPessoaJuridicaItemID { get; set; }
        public int RelatoPessoaJuridicaID { get; set; }
        public int ResponsavelTecnicoProcessoPessoaJuridicaID { get; set; }
        public ESituacaoRelatoPessoaJuridicaItem? SituacaoValorID { get; set; }

        public virtual RelatoPessoaJuridica RelatoPessoaJuridica { get; set; }
        public virtual ResponsavelTecnicoProcessoPessoaJuridica ResponsavelTecnicoProcessoPessoaJuridica { get; set; }
    }
}
