namespace Application.ViewModel.Diaria.Solicitacao.Aprovacao
{
    using Manutencao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel : ConsultaDiariaAprovacaoViewModel
    {
        public int DiariaSolicitacaoID { get; set; }
        public bool Rejeitar { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? DiariaMotivoRejeicaoID { get; set; }
        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string JustificativaRejeicaoCorrecao { get; set; }

        public string ObterAcao()
        {
            return Rejeitar ? "Rejeitar" : "SolicitarCorrecao";
        }
    }
}