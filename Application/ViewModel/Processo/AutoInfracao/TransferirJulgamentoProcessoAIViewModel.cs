namespace Application.ViewModel.Processo.AutoInfracao
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class TransferirJulgamentoProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoMotivoID { get; set; }
        public List<ProcessoMotivoViewModel> Motivos { get; set; } = new List<ProcessoMotivoViewModel>();

        [Display(Name = "Instância Julgadora:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoAIInstanciaJulgadoraID { get; set; }
        public List<ProcessoAIInstanciaJulgadoraViewModel> InstanciasJulgadoras { get; set; } = new List<ProcessoAIInstanciaJulgadoraViewModel>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Justificativa { get; set; }
    }
}