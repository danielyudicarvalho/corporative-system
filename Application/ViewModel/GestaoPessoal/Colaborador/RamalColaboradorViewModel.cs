namespace Application.ViewModel.GestaoPessoal.Colaborador
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class RamalColaboradorViewModel : BaseViewModel
    {
        public int ColaboradorAreaLotacaoRamalID { get; set; }
        public int ColaboradorID { get; set; }
        public int PessoaAreaID { get; set; }

        [Display(Name = "Ramal:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Ramal { get; set; }
    }
}
