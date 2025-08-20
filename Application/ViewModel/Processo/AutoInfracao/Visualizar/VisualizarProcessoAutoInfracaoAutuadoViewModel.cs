namespace Application.ViewModel.Processo.AutoInfracao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;

    public class VisualizarProcessoAutoInfracaoAutuadoViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public ESituacaoProcessoAutoInfracao SituacaoValorID { get; set; }
        public ESituacaoPenalidade? SituacaoPenalidadeValorID { get; set; }
        public string DescricaoProcessoAIInstanciaJulgadora { get; set; }
        public DateTime DataAutuacao { get; set; }
        public int IrregularidadeFiscalizadaID { get; set; }
    }
}