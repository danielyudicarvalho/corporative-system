namespace Application.ViewModel.Cadastro.Componentes
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Endereco;

    [Serializable]
    public class PessoaSimplificadaViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Informe o CPF/CNPJ!"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpjPesquisa { get; set; }

        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Informe o CPF/CNPJ!"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:"), Required(ErrorMessage = "Informe o Nome!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }
        public string Mensagem { get; set; }
        public EnderecoViewModel EnderecoViewModel { get; set; }
    }
}