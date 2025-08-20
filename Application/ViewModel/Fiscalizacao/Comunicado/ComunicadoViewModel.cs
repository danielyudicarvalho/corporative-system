using System.ComponentModel.DataAnnotations;
using System.Linq;
using Domain.Logic.Entities.Cadastro.PF;
using Domain.Logic.Entities.Fiscalizacao.FichaVisita;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class ComunicadoViewModel
    {
        [Display(Name = "Fiscal:")]
        public int? FiscalPessoaID { get; set; }
        public IQueryable<PessoaFisica> Fiscais { get; set; }

        public IQueryable<AtividadeResponsavelFichaVisita> AtividadeResponsavelFichaVisitas { get; set; }


    }
}