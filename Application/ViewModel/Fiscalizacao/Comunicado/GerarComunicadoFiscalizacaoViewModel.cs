using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Base;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class GerarComunicadoFiscalizacaoViewModel : BaseViewModel
    {
        public GerarComunicadoFiscalizacaoViewModel()
        {
            Fiscais = new List<SelectListItem>();
            Fichas = new List<Domain.Logic.Entities.Fiscalizacao.FichaVisita.FichaVisita>();
        }

        [Display(Name = "Fiscal:")]
        public int? FiscalID { get; set; }
        public int[] FichasDeVisita { get; set; }

        public IEnumerable<SelectListItem> Fiscais { get; set; }
        public IEnumerable<Domain.Logic.Entities.Fiscalizacao.FichaVisita.FichaVisita> Fichas { get; set; }
    }
}