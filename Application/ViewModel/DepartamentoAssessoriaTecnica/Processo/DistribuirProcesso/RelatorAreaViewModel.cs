namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo.DistribuirProcesso
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    [Serializable]
    public class RelatorAreaViewModel
    {
        public int AreaID { get; set; }
        public string AreaDescricao { get; set; }

        [Display(Name = "Assessor Técnico/Conselheiro:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int PessoaAreaID { get; set; }

        public List<SelectListItem> Pessoas { get; set; } = new List<SelectListItem>();
    }
}