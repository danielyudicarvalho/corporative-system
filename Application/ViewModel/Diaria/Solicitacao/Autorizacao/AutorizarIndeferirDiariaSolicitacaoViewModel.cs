namespace Application.ViewModel.Diaria.Solicitacao.Autorizacao
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class AutorizarIndeferirDiariaSolicitacaoViewModel : BaseViewModel
    {
        public int DiariaSolicitacaoID { get; set; }
        public NovoAnexoViewModel Anexo { get; private set; }

        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Beneficiário:")]
        public string Beneficiario { get; set; }

        [Display(Name = "Situação:")]
        public string SituacaoMotivo { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? DiariaMotivoID { get; set; }
        public List<SelectListItem> MotivosIndeferimento { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), AllowHtml, Required(ErrorMessage = "Campo obrigatório!")]
        public string JustificativaRejeicaoCorrecao { get; set; }

        [Display(Name = "Justificativa:"), AllowHtml, Required(ErrorMessage = "Campo obrigatório!")]
        public string JustificativaAutorizacao { get; set; }

        public void AdicionarRelatorio(byte[] relatorio)
        {
            Anexo = new NovoAnexoViewModel
            {
                Arquivo = relatorio,
                NomeArquivo = $"Solicitação de Diária {DiariaSolicitacaoID}.pdf"
            };
        }
    }
}