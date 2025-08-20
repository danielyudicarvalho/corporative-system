using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.Valor
{
    public class TipoViewModel
    {
        [Display(Name = "ID:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? TipoID { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Descricao { get; set; }
    }
}
