namespace Application.ViewModel.Processo.AutoInfracao.Distribuir
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Base;
    using System.ComponentModel.DataAnnotations;

    public class DistribuirProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }
        public int AreaAtualID { get; set; }

        [Display(Name = "Relator:")]
        [Required(ErrorMessage = "Selecione um relator!")]
        public int? RelatorPessoaID { get; set; }
        public IEnumerable<SelectListItem> SelectListRelatores { get; set; }
    }
}