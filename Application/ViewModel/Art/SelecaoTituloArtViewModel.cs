using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes.Art;
using Domain.Logic.Entities.Cadastro.PF.Profissional;

namespace Application.ViewModel.Art
{
    public class SelecaoTituloArtViewModel : CabecalhoArtViewModel
    {
        public int ArtID { get; set; }

        public ETipoArt TipoArtValorID { get; set; }

        [Display(Name = "Título Profissional:"), Required(ErrorMessage = "Selecione um título!")]
        public int ProfissionalTituloID { get; set; }

        public IEnumerable<ProfissionalTitulo> TitulosProfissional { get; set; }

    }
}