namespace Application.ViewModel.Diaria.Reembolso
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Solicitacao.Visualizar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class AnalisarReembolsoDiariaViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public int DiariaReembolsoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string NumeroProtocoloReembolsoFormatado { get; set; }
        public string Beneficiario { get; set; }
        public VisualizarDiariaReembolsoViewModel Reembolso { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoDiariaReembolsoAnalise? SituacaoAnaliseValorID { get; set; }

        [Display(Name = "Motivos:"), Required(ErrorMessage = "Campo obrigatório!")]
        public List<int> MotivosID { get; set; } = new List<int>();
        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string JustificativaAnalise { get; set; }

        public string StyleDivMotivoRejeicao => SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.REJEITADO ? string.Empty : "style=display:none";
    }
}