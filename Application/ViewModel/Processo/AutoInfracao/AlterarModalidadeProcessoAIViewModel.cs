namespace Application.ViewModel.Processo.AutoInfracao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class AlterarModalidadeProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public EModalidadeCurso? ModalidadeAtualValorID { get; set; }

        [Display(Name = "Modalidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EModalidadeCurso? ModalidadeValorID { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string JustificativaModalidade { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoMotivoModalidadeID { get; set; }
        public List<ProcessoMotivoViewModel> Motivos { get; set; } = new List<ProcessoMotivoViewModel>();
    }
}