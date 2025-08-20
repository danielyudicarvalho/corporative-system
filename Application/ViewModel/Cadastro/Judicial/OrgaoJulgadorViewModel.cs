using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;

namespace Application.ViewModel.Cadastro.Judicial
{
    public class OrgaoJulgadorViewModel : BaseViewModel
    {
        public int OrgaoJulgadorID { get; set; }

        [Display(Name = "Descrição:")]
        [Required(ErrorMessage = "Informe a descrição!")]
        [MaxLength(200,ErrorMessage = "Máximo 200 caractéres!")]
        public string Descricao { get; set; }
    }
}
