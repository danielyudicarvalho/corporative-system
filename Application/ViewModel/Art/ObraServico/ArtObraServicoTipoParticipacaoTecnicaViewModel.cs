namespace Application.ViewModel.Art.ObraServico
{
    using Domain.Logic.ConstantTypes.Art;
    using System.ComponentModel.DataAnnotations;

    public class ArtObraServicoTipoParticipacaoTecnicaViewModel : BaseArtViewModel
    {
        [Display(Name = "Tipo de Participação Técnica:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ETipoParticipacaoTecnica? TipoParticipacaoTecnicaValorID { get; set; }

        [Display(Name = "Tipo do Vínculo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ETipoVinculoParticipacaoTecnica? TipoVinculoParticipacaoTecnicaValorID { get; set; }

        [Display(Name = "Número da ART:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(13, ErrorMessage = "O {0} deve possuir no máximo {2} caracteres!")]
        public string NumeroArtVinculada { get; set; }

        [Display(Name = "Existe Vínculo Com Outra ART?")]
        public bool ExisteVinculo { get; set; }

        public string StyleDivVinculo => !string.IsNullOrWhiteSpace(NumeroArtVinculada) ? string.Empty : "style=display:none;";
        public string StyleDivParticipacao => !string.IsNullOrWhiteSpace(NumeroArtVinculada) && TipoParticipacaoTecnicaValorID == ETipoParticipacaoTecnica.INDIVIDUAL ? string.Empty : "style=display:none;";
        public string StyleDivExisteVinculo => !string.IsNullOrWhiteSpace(NumeroArtVinculada) && TipoParticipacaoTecnicaValorID == ETipoParticipacaoTecnica.INDIVIDUAL ? string.Empty : "style=display:none;";
    }
}