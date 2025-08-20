using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes.Art;

namespace Application.ViewModel.Art.Atividade
{
    public class PesquisaAtividadeArtViewModel : BaseViewModel
    {
        public PesquisaAtividadeArtViewModel()
        {
            Atividades = new List<AtividadeArtViewModel>();
        }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Código Galéra:")]
        public int? GaleraCodigo { get; set; }

        [Display(Name = "Grupo Atividade:")]
        public EGrupoAtividadeArt? GrupoAtividadeArtID { get; set; }

        [Display(Name = "Tipo Art:")]
        public ETipoArt? TipoArt { get; set; }

        public List<AtividadeArtViewModel> Atividades { get; set; }

    }
}
