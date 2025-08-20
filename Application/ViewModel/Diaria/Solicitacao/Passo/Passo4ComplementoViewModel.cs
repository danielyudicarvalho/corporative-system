namespace Application.ViewModel.Diaria.Solicitacao.Passo
{
    using Cadastro.Arquivo.Anexo;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class Passo4ComplementoViewModel : PassoSolicitacaoDiariaViewModel
    {
        public bool DeveInformarJustificativaComplemento { get; internal set; }
        public int QtdDiasSolicitacao { get; internal set; }
        public int QtdDiasPrevisaoVoo { get; internal set; }

        [Display(Name = "Objetivo da Viagem:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Objetivo { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Justificativa { get; set; }

        [Display(Name = "Anexos:")]
        public List<NovoAnexoViewModel> Anexos { get; set; } = new List<NovoAnexoViewModel>();

        public string StyleDivMeioTransporteAereo => DeveInformarJustificativaComplemento ? string.Empty : "style=display:none";
    }
}