namespace Application.ViewModel.Anuidade.Cobranca
{
    using Base;
    using Processo;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ArquivarAnuidadeCobrancaViewModel : BaseViewModel
    {
        public int AnuidadeCobrancaID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoMotivoID { get; set; }
        public List<ProcessoMotivoViewModel> Motivos { get; set; } = new List<ProcessoMotivoViewModel>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Justificativa { get; set; }
    }
}