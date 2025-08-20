namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    using Administracao;
    using Base;
    using Domain.Logic.Entities.Atendimento;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ProcessoInserirTramitarAreaViewModel : BaseViewModel
    {
        public ProcessoInserirTramitarAreaViewModel()
        {
            Relatores = new List<SelectListItem>();
            Titulos = new List<SelectListItem>();
            Instancias = new List<AreaViewModel>();
        }

        public int ProcessoID { get; set; }
        public Processo Processo { get; set; }

        public int? AreaResponsavelProcessoIDOrigem { get; set; }

        [Display(Name = "Área:"), Required(ErrorMessage = "Informe a Área!")]
        public int? AreaID { get; set; } // destino(tramitar) ou nova area(inserir)
        public List<AreaViewModel> Instancias { get; set; }

        [Display(Name = "Relator:"), Required(ErrorMessage = "Informe o Relator!")]
        public int? PessoaAreaID { get; set; } // se as areas do processo já foram distribuidas, vai ter que setar o relator        
        public List<SelectListItem> Relatores { get; set; }

        [Display(Name = "Título:"), Required(ErrorMessage = "Informe o Título!")]
        public int? TituloProfissionalID { get; set; } // se o serviço pedir titulo, deve ser informado         
        public List<SelectListItem> Titulos { get; set; }

        public bool PrecisaInformarRelator { get; set; }
    }
}