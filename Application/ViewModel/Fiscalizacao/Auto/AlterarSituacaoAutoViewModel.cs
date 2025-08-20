using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Fiscalizacao.Auto
{
    public class AlterarSituacaoAutoViewModel
    {
        public AlterarSituacaoAutoViewModel()
        {
            Motivos = new List<SelectListItem>();
        }

        public int AutoInfracaoID { get; set; }
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Informe o Motivo!")]
        public int? MotivoFiscalizacaoID { get; set; }
        public List<SelectListItem> Motivos { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Informe a Justificativa!")]
        public string JustificativaArquivamento { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Selecione a Situação!")]
        public ESituacaoAutoInfracaoAlterar? Situacao { get; set; }
    }
}
