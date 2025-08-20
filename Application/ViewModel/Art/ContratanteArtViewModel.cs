namespace Application.ViewModel.Art
{
    using Domain.Logic.ConstantTypes;
    using System.ComponentModel.DataAnnotations;

    public class ContratanteArtViewModel : BaseArtViewModel
    {
        [Display(Name = "Tipo do Contratante:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ETipoContratante? TipoContratanteValorID { get; set; }

        [Display(Name = "Nome:"), StringLength(170, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NomeContratante { get; set; }

        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CpfCnpjContratante { get; set; }

        private EnderecoArtViewModel enderecoArt;
        public EnderecoArtViewModel EnderecoArt
        {
            get { return enderecoArt ?? (enderecoArt = new EnderecoArtViewModel()); }
            set { enderecoArt = value; }
        }
    }
}