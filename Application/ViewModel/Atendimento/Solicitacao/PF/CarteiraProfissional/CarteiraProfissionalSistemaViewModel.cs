namespace Application.ViewModel.Atendimento.Solicitacao.PF.CarteiraProfissional
{
    using Domain.Logic.ConstantTypes.Atendimento;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class CarteiraProfissionalSistemaViewModel
    {
        public int ProcessoID { get; set; }

        [Display(Name = "Data da Confecção:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataConfeccao { get; set; }

        [Display(Name = "Data da Entrega:")]
        public DateTime? DataEntrega { get; set; }

        [Display(Name = "Inspetoria:")]
        public int? MunicipioInspetoriaID { get; set; }
        public IEnumerable<SelectListItem> Municipios { get; set; } = new List<SelectListItem>();

        [Display(Name = "Data de Envio:")]
        public DateTime? DataEnvioInspetoria { get; set; }

        [Display(Name = "Data da Devolução:")]
        public DateTime? DataDevolucao { get; set; }

        public ETipoCarteiraProfissional TipoCarteira { get; set; }
    }
}