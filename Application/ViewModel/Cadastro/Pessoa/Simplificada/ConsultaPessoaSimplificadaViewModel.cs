namespace Application.ViewModel.Cadastro.Pessoa.Simplificada
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaPessoaSimplificadaViewModel : BaseViewModel
    {
        public ConsultaPessoaSimplificadaViewModel()
        {
            Pessoas = new List<ResultadoConsultaPessoaSimplificadaViewModel>();
        }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPessoa? SituacaoValorID { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        public List<ResultadoConsultaPessoaSimplificadaViewModel> Pessoas { get; set; }
    }
}