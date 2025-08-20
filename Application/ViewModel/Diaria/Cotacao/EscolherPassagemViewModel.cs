namespace Application.ViewModel.Diaria.Cotacao
{
    using Base;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class EscolherPassagemViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public VisualizarDiariaCotacaoViewModel Cotacao { get; set; }

        [Display(Name = "Retornar para Cotação?")]
        public bool RetornarParaCotacao { get; set; }

        [Display(Name = "Opção:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Opcao { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Justificativa { get; set; }

        public string StyleDivOpcao => !RetornarParaCotacao ? string.Empty : "style=display:none";
        public string StyleDivJustificativa => RetornarParaCotacao ? string.Empty : "style=display:none";
    }
}