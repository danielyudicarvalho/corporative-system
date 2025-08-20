namespace Application.ViewModel.Art
{
    using Base;
    using Cadastro.ProfissionalSistema;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using System.ComponentModel.DataAnnotations;

    public class BaseArtViewModel : BaseViewModel
    {
        public int ArtID { get; set; }
        public string Numero { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public ESituacaoART SituacaoValorID { get; set; }
        public decimal Passo { get; set; }
        public bool EhSubstituicao { get; set; }
        public bool EhSubstituicaoLegado { get; set; }
        public bool SubstituicaoDoSistemaLegado { get; set; }
        public ProfissionalSistemaViewModel Profissional { get; set; }

        [Display(Name = "ART a posteriori?")]
        public bool EhAposteriori { get; set; }
    }
}