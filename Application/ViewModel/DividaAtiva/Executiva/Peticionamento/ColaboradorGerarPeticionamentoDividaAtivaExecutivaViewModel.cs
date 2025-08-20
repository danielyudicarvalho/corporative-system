namespace Application.ViewModel.DividaAtiva.Executiva.Peticionamento
{
    using Domain.Logic.ConstantTypes.GestaoPessoal;

    public class ColaboradorGerarPeticionamentoDividaAtivaExecutivaViewModel
    {
        public bool Selecionado { get; set; }
        public int ColaboradorID { get; set; }
        public string Nome { get; set; }
        public string NomeCargoEnquadramentoFuncional { get; set; }
        public ETipoConselho? TipoConselhoValorID { get; set; }
        public string NumeroConselho { get; set; }
    }
}