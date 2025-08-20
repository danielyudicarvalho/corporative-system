namespace Application.ViewModel.Autenticacao.Metodo
{
    using System.ComponentModel.DataAnnotations;

    public class AtribuirAliasMetodoViewModel : PesquisaMetodoViewModel
    {
        public int MetodoID { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), StringLength(50, ErrorMessage = "Aliás deve possuir no máximo 50 caracteres!"), Display(Name = "Aliás:")]
        public string Alias { get; set; }
    }
}