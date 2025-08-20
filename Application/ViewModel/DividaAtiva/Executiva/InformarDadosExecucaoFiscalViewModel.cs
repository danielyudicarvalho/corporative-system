namespace Application.ViewModel.DividaAtiva.Executiva
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Base;
    public class InformarDadosExecucaoFiscalViewModel : BaseViewModel
    {
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }

        [Display(Name = "Número do processo judicial:")]
        [Required(ErrorMessage = "Informe o Número do processo!")]
        [StringLength(50, ErrorMessage = "Máximo 50 caractéres!")]
        public string NumeroProcessoJudicial { get; set; }

        [Display(Name = "Data da distribuição:")]
        [Required(ErrorMessage = "Informe a Data da distribuição!")]
        public DateTime? DataDistribuicao { get; set; }

        [Display(Name = "Data da petição:")]
        [Required(ErrorMessage = "Informe a Data da petição!")]
        public DateTime? DataPeticao { get; set; }

        [Display(Name = "Foro:")]
        [Required(ErrorMessage = "Informe o Foro!")]
        public int? OrgaoJulgadorID { get; set; }
        public List<SelectListItem> Orgaos { get; set; }
    }
}
