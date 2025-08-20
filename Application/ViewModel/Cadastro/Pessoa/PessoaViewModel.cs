namespace Application.ViewModel.Cadastro.Pessoa
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Componentes.Endereco;
    using Componentes.Telefone;
    using Domain.Logic.ConstantTypes;
    using Commons.Util;

    [Serializable]
    public class PessoaViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Nome:"), Required(ErrorMessage = "Informe o nome!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Informe o CPF/CNPJ!"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "E-mail:"), Required(ErrorMessage = "Informe o e-mail!"), EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string Email { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Informe a Situação!")]
        public ESituacao SituacaoValorID { get; set; }

        public EnderecoViewModel EnderecoViewModel
        {
            get { return enderecoViewModel ?? (enderecoViewModel = new EnderecoViewModel()); }
            set { enderecoViewModel = value; }
        }
        public TelefoneViewModel TelefoneViewModel
        {
            get { return telefoneViewModel ?? (telefoneViewModel = new TelefoneViewModel()); }
            set { telefoneViewModel = value; }
        }

        private EnderecoViewModel enderecoViewModel;
        private TelefoneViewModel telefoneViewModel;

        public void ValidarCpfCnpj()
        {
            CpfCnpj = CpfCnpj.RemoveMascara();

            if (string.IsNullOrWhiteSpace(CpfCnpj))
                AdicionarQuebraDeRegra("Obrigatório informar o <strong>CPF/CNPJ</strong>!");
            else if (!CpfCnpj.ValidaCpfCnpj())
                AdicionarQuebraDeRegra($"O CPF/CNPJ <strong>{CpfCnpj.FormatarCPF()}</strong> está inválido!");
        }

        public string CpfCnpjNomeFormatado => $"{CpfCnpj.FormatarIeCpfCnpj()} - {Nome}";
    }
}