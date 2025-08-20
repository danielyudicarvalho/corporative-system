namespace Application.ViewModel.Processo.AutoInfracao.Distribuir.Parecer
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Base;
    public class DistribuirInstrucaoTecnicaProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }

        [Display(Name = "Analista Técnico:")]
        [Required(ErrorMessage = "Selecione um Analista Técnico!")]
        public int? AnalistaTecnicoPessoaID { get; set; }
        public IList<SelectListItem> SelectListAnalistas { get; set; } = new List<SelectListItem>();
    }
}
