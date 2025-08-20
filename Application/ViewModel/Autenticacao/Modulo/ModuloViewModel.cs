using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Autenticacao.Modulo
{
    public class ModuloViewModel
    {
        public int ModuloID { get; set; }

        [Required(ErrorMessage = "Informe o nome."), StringLength(50, ErrorMessage = "Nome deve possuir no máximo 50 caracteres!"), Display(Name = "Nome:")]
        public string Descricao { get; set; }
    }
}