using Core.Logic.ConstantTypes.Art;

namespace Core.Logic.DepartamentoAssessoriaTecnica
{
    using ConstantTypes;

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

        public virtual RelatoPessoaFisica RelatoPessoaFisica { get; set; }
    }
}
