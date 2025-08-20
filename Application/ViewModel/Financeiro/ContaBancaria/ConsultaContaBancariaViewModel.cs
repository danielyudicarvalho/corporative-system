namespace Application.ViewModel.Financeiro.ContaBancaria
{
    using Base;
    using Pix;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaContaBancariaViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        public List<ResultadoConsultaContaBancariaViewModel> ContasBancarias { get; set; } = new List<ResultadoConsultaContaBancariaViewModel>();
        public List<ResultadoConsultaChavePixViewModel> ChavesPix { get; set; } = new List<ResultadoConsultaChavePixViewModel>();
    }
}