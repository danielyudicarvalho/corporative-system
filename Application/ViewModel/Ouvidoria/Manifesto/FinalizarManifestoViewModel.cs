namespace Application.ViewModel.Ouvidoria.Manifesto
{

    using Base;
    using Domain.Logic.ConstantTypes;
    using Manutencao;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class FinalizarManifestoViewModel : BaseViewModel
    {
        public ConsultaManifestoViewModel ConsultaManifestoViewModel { get; set; }
        public int ManifestoID { get; set; }

        [Display(Name = "Solicitação foi Atendida?"), Required(ErrorMessage = "Campo obrigatório!")]
        public EBoleano? SolicitacaoAtendida { get; set; }

        [AllowHtml,Display(Name = "Resposta da Ouvidoria:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string RespostaOuvidoria { get; set; }

        [Display(Name = "Nº do Protocolo:")]
        public string NumeroProtocolo { get; set; }
    }
}