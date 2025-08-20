namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Web.Mvc;
    public class ArquivarFichaVisitaViewModel
    {
        public int FichaVisitaID { get; set; }

        [Display(Name = "Tipo Justificativa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? MotivoFiscalizacaoArquivamentoID { get; set; }
        //public ETipoJustificativaArquivamento TipoJustificativaArquivamentoValorID { get; set; }
        public IEnumerable<SelectListItem> Motivos { get; set; }

        [Display(Name = "Justificativa:"), StringLength(80, ErrorMessage = "Máximo 80 caracteres!")]
        [Required(ErrorMessage = "Campo Obrigatório!")]
        public string JustificativaArquivamento { get; set; }
    }
}