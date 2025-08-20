namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Domain.Logic.Entities.Cadastro.Arquivo;

    public class DiligenciaRelatoViewModel
    {
        public DiligenciaRelatoViewModel()
        {
            Areas = new List<SelectListItem>();
            Anexos = new List<Anexo>();
        }

        public int RelatoID { get; set; }
        public int DiligenciaRelatoID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Motivo { get; set; }

        [Display(Name = "Área:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int AreaDiligenciaID { get; set; }
        public IEnumerable<SelectListItem> Areas { get; set; }

        [Display(Name = "Resposta:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Resposta { get; set; }

        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public List<Anexo> Anexos { get; set; }

        public AreaDiligenciaViewModel AreaDiligencia { get; set; }
    }
}