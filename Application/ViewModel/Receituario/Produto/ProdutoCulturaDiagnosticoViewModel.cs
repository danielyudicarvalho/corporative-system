using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Domain.Logic.Entities.Receituario;

namespace Application.ViewModel.Receituario.Produto
{
    public class ProdutoCulturaDiagnosticoViewModel
    {
        public int CodigoProdutoIagroID { get; set; }

        [Display(Name = "Cultura:")]
        [Required(ErrorMessage = "Selecione a cultura.")]
        public int? CodigoCulturaIagroID { get; set; }
        public IQueryable<Cultura> CulturasAgronomicas { get; set; }

        [Display(Name = "Diagnóstico:")]
        [Required(ErrorMessage = "Selecione o diagnóstico.")]
        public int? CodigoDiagnosticoIagroID { get; set; }
        public IQueryable<Domain.Logic.Entities.Receituario.Diagnostico> Diagnosticos { get; set; }


        public IEnumerable<ProdutoCulturaDiagnostico> CulturasDiagnosticos { get; set; }

    }
}
