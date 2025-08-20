namespace Application.ViewModel.Processo.Administrativo
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class AnexarRelacionarProcessoAdmViewModel : BaseViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Protocolo:")]
        [Required(ErrorMessage = "Informe o nº do protocolo!")]
        public string NumeroProtocolo { get; set; }

        public int ProcessoAdministrativoAnexadoID { get; set; }
    }
}