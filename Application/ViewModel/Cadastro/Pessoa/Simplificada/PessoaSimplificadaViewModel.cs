namespace Application.ViewModel.Cadastro.Pessoa.Simplificada
{
    using Base;
    using Componentes.Endereco;
    using Componentes.Telefone;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class PessoaSimplificadaViewModel : BaseViewModel
    {
        public PessoaSimplificadaViewModel()
        {
            Enderecos = new List<EnderecoViewModel>();
            Telefones = new List<TelefoneViewModel>();
        }

        public int PessoaID { get; set; }

        [Display(Name = "E-mail:"), EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string Email { get; set; }

        [Display(Name = "Informar Telefone?")]
        public bool InformarTelefone { get; set; }

        public EnderecoViewModel Endereco { get; set; }
        public TelefoneViewModel Telefone { get; set; }

        public List<EnderecoViewModel> Enderecos { get; set; }
        public List<TelefoneViewModel> Telefones { get; set; }
    }
}