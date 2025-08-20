namespace Application.ViewModel.Cadastro.Pessoa.Fisica
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Calendario;
    using Componentes.Endereco;
    using Componentes.Telefone;
    public class AtualizacaoCadastralPessoaFisicaViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Nome Completo:"), Required(ErrorMessage = "Informe o nome!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "CPF:"), Required(ErrorMessage = "Informe o CPF!"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "E-mail:"), Required(ErrorMessage = "Informe o e-mail!"), EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string Email { get; set; }

        [Display(Name = "Declaro que as informações fornecidas são verdadeiras e estou ciente de estar sujeito às penas da legislação pertinente em caso de fornecimento de dados falsos.")]
        public bool AceiteTermo { get; set; }

        [Required(ErrorMessage = "Informe a sua senha.")]
        [Display(Name = "Senha:")]
        [StringLength(80, ErrorMessage = "A {0} deve possuir no mínimo {2} caracteres.", MinimumLength = 6)]
        public string Senha { get; set; }

        public VisualizarCalendarioViewModel Calendario { get; set; }


        private EnderecoViewModel enderecoViewModel;
        public EnderecoViewModel EnderecoViewModel
        {
            get { return enderecoViewModel ?? (enderecoViewModel = new EnderecoViewModel()); }
            set { enderecoViewModel = value; }
        }

        private TelefoneViewModel telefoneViewModel;
        public TelefoneViewModel TelefoneViewModel
        {
            get { return telefoneViewModel ?? (telefoneViewModel = new TelefoneViewModel()); }
            set { telefoneViewModel = value; }
        }

        public string VoltarActionOrigem { get; set; } // para onde vai depois de salvar
        public string VoltarControllerOrigem { get; set; } // para onde vai depois de salvar

    }
}
