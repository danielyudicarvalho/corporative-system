namespace Application.ViewModel.Fiscalizacao.Cadastro.MotivoFiscalizacao
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    public class MotivoFiscalizacaoViewModel
    {
        public int MotivoFiscalizacaoID { get; set; }
       
        [StringLength(500, ErrorMessage = "Máximo 200 caracteres!")]
        [Required(ErrorMessage = "Informe a descrição!")]
        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Required(ErrorMessage = "Selecione o tipo!")]
        [Display(Name = "Tipo:")]
        public ETipoMotivoFiscalizacao? TipoMotivoFiscalizacaoValorID { get; set; }

        [Display(Name = "Apresentar motivo no mapa da fiscalização?")]
        public bool PermiteVisualizarMapa { get; set; }

        [Display(Name = "Tipo restrição:")]
        public int? TipoRestricaoValorID { get; set; }
        public List<SelectListItem> TiposRestricoes  { get; set; } = new List<SelectListItem>();

        public int? TipoLocalObraServico { get; set; }
    }
}