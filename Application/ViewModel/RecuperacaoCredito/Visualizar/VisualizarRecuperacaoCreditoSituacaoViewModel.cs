namespace Application.ViewModel.RecuperacaoCredito.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarRecuperacaoCreditoSituacaoViewModel
    {
        public ESituacaoRecuperacaoCredito SituacaoValorID { get; set; }
        public string NomeUsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}