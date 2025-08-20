using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Fiscalizacao.Denuncia
{
    public class AnalisarViewModel : BaseViewModel
    {
        public AnalisarViewModel()
        {
            Motivos = new List<SelectListItem>();
        }

        public Domain.Logic.Entities.Fiscalizacao.Denuncia.DenunciaFiscalizacao DenunciaFiscalizacao { get; set; }
        public int DenunciaFiscalizacaoID { get; set; }

        [Display(Name = "Decisão:")]
        [Required(ErrorMessage = "Campo Obrigatório!")]
        public ESituacaoAnaliseDenuncia? Decisao { get; set; } //Para o campo Deferiu

        [Display(Name = "Motivo:")]
        [Required(ErrorMessage = "Campo Obrigatório!")]
        public int? MotivoFiscalizacaoIndeferimentoID { get; set; }
        public List<SelectListItem> Motivos { get; set; }

        [Display(Name = "Justificativa:")]
        [Required(ErrorMessage = "Campo Obrigatório!")]
        public string JustificativaIndeferimento { get; set; }
    }
}