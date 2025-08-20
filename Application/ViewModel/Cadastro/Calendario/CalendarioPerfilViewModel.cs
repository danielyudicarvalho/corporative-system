namespace Application.ViewModel.Cadastro.Calendario
{
    using System.ComponentModel.DataAnnotations;
    public class CalendarioPerfilViewModel
    {
        public int CalendarioPerfilID { get; set; }

        [Required(ErrorMessage = "Informe o Perfil!")]
        [Display(Name = "Perfil:")]
        public int? PerfilID { get; set; }
        public string Perfil { get; set; }
        [Required(ErrorMessage = "Informe o Método!")]
        [Display(Name = "Método:")]
        public int? MetodoID { get; set; }
        public string Metodo { get; set; }
    }
}
