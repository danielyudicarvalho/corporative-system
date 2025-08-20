using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    public class FiscalViewModel
    {
        public FiscalViewModel()
        {
            AbasMenuInserirViewModel = new AbasMenuInserirViewModel() { EAbasFichaVisitaAtual = EAbasFichaVisita.Fiscal };
            Fiscais = new List<SelectListItem>();
            SalvarConcluir = ESalvarConcluir.Salvar;
        }

        public AbasMenuInserirViewModel AbasMenuInserirViewModel { get; set; } // AbasMenuInserirViewModel = new AbasMenuInserirViewModel() { EAbasFichaVisitaAtual = EAbasFichaVisita.Responsavel };
        public int FichaVisitaID { get; set; }

        public ESalvarConcluir SalvarConcluir { get; set; }

        [Display(Name = "Fiscal:")]
        public int? FiscalPessoaID { get; set; }
        public List<SelectListItem> Fiscais { get; set; }
    }
}
