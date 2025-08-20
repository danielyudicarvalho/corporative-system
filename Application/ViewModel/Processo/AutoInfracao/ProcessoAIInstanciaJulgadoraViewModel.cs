namespace Application.ViewModel.Processo.AutoInfracao
{
    using Administracao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;

    public class ProcessoAIInstanciaJulgadoraViewModel
    {
        public int ProcessoAIInstanciaJulgadoraID { get; set; }
        public string Descricao { get; set; }
        public int? AreaID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public ETipoInstanciaJulgadora TipoInstanciaJulgadoraValorID { get; set; }
        public int? ProcessoAIProximaInstanciaJulgadoraID { get; set; }
        public string DescricaoProximaInstanciaJulgadora { get; set; }
        public ETipoInstanciaJulgadora TipoInstanciaJulgadoraProximaInstanciaValorID { get; set; }
        public string SiglaArea { get; protected set; }
        public string SiglaComDescricao { get; protected set; }

        public AreaViewModel Area { get; set; }
    }
}