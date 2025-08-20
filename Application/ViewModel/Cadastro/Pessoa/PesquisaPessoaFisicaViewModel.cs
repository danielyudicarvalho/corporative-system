namespace Application.ViewModel.Cadastro.Pessoa
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using Fisica;

    public class PesquisaPessoaFisicaViewModel : BaseViewModel
    {
        [Display(Name = "Nome:"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "CPF:"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPesquisaPessoa? SituacaoValorID { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        public IList<ResultadoPesquisaPessoaFisicaViewModel> Pessoas { get; set; } = new List<ResultadoPesquisaPessoaFisicaViewModel>();
    }
}