namespace Application.ViewModel.Processo.AutoInfracao.Visualizar
{
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;

    public class VisualizarProcessoAIJulgamentoHistoricoPenalidadeViewModel
    {
        public ESituacaoPenalidade SituacaoPenalidadeValorID { get; set; }
        public string Motivo { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}