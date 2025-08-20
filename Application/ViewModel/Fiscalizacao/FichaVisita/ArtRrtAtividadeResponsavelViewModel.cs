using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    public class ArtRrtAtividadeResponsavelViewModel
    {
        public ArtRrtAtividadeResponsavelViewModel()
        {
            ArtRrtAtividadesResponsavelFichaVisitaID = new List<int>();
            NumerosArtRrt = new List<string>();
        }

        public int AtividadeResponsavelFichaVisitaID { get; set; }
        public List<int> ArtRrtAtividadesResponsavelFichaVisitaID { get; set; }

        [Display(Name = "ART/RRT:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public List<string> NumerosArtRrt { get; set; }
    }
}