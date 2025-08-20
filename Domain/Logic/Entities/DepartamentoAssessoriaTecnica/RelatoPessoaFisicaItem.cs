namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using ConstantTypes;
    using ConstantTypes.Art;

    public class RelatoPessoaFisicaItem
    {
        public int RelatoPessoaFisicaItemID { get; set; }
        public int RelatoPessoaFisicaID { get; set; }
        public string NumeroArt { get; set; }
        public ESituacaoRelatoPessoaFisicaItem? SituacaoValorID { get; set; }
        public bool? AtestadoVinculadoAoProcesso { get; set; }
        public EMotivoIndeferimentoItemRelato? MotivoIndeferimentoValorID { get; set; }
        public EMotivosCancelamentoART? MotivoCancelamentoValorID { get; set; }
        public bool? AtestadoPossuiRestricao { get; set; }
        public string Restricao { get; set; }
        public int? ProcessoPFExclusaoResponsabilidadeID { get; set; }

        public virtual RelatoPessoaFisica RelatoPessoaFisica { get; set; }
        public virtual ProcessoPFExclusaoResponsabilidade ProcessoPFExclusaoResponsabilidade { get; set; }
    }
}