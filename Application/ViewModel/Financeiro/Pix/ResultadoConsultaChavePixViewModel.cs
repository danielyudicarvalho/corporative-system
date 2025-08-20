namespace Application.ViewModel.Financeiro.Pix
{
    using Domain.Logic.ConstantTypes.Financeiro;

    public class ResultadoConsultaChavePixViewModel
    {
        public string Chave { get; set; }
        public string ChaveFormatada { get; set; }
        public ETipoChavePix TipoValorID { get; set; }
    }
}