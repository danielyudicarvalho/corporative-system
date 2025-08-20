namespace Application.ViewModel.Diaria.Solicitacao.Passo.DemonstrativoDespesa
{
    using Domain.Logic.ConstantTypes.Diaria;

    public class Passo6DemonstrativoDespesaRoteiroCalculoViewModel
    {
        public EEspeciePagamento EspeciePagamentoValorID { get; set; }
        public bool MeiaDiaria { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Quantidade { get; set; }
    }
}