namespace Application.ViewModel.Diaria.DeslocamentoTerrestre
{
    using Base;
    using Cadastro.Municipio;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class InserirDiariaDeslocamentoTerrestreViewModel : BaseViewModel
    {
        [Display(Name = "UF Origem:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EUF? UFOrigemID { get; set; }

        [Display(Name = "Município Origem:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? MunicipioOrigemID { get; set; }
        public List<MunicipioViewModel> MunicipiosOrigem { get; set; } = new List<MunicipioViewModel>();

        [Display(Name = "UF Destino:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EUF? UFDestinoID { get; set; }

        [Display(Name = "Município Destino:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? MunicipioDestinoID { get; set; }
        public List<MunicipioViewModel> MunicipiosDestino { get; set; } = new List<MunicipioViewModel>();

        [Display(Name = "Quilometragem:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Quilometro { get; set; }

        [Display(Name = "Cadastrar o retorno invertendo os municípios?"), Required(ErrorMessage = "Campo obrigatório!")]
        public EBoleano? CadastrarRetornoInvertendoMunicipios { get; set; }
    }
}