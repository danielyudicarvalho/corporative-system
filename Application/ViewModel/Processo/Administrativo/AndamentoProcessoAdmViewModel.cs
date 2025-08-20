namespace Application.ViewModel.Processo.Administrativo
{
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class AndamentoProcessoAdmViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Informe a descrição!"), AllowHtml]
        public string Descricao { get; set; }
    }
}