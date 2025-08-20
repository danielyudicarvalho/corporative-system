namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using Base;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;

    public class DividaAtivaAdmFisicaPassoViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }
        public DateTime DataRecebimento { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public ETipoPessoa TipoPessoaValorID { get; set; }
    }
}