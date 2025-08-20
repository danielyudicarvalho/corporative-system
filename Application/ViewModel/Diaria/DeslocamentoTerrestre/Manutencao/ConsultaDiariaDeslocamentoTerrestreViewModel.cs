namespace Application.ViewModel.Diaria.DeslocamentoTerrestre.Manutencao
{
    using Base;
    using Cadastro.Municipio;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaDiariaDeslocamentoTerrestreViewModel : BaseViewModel
    {
        [Display(Name = "Município Origem:")]
        public int? MunicipioOrigemID { get; set; }
        public List<MunicipioViewModel> MunicipiosOrigem { get; set; } = new List<MunicipioViewModel>();

        [Display(Name = "Município Destino:")]
        public int? MunicipioDestinoID { get; set; }
        public List<MunicipioViewModel> MunicipiosDestino { get; set; } = new List<MunicipioViewModel>();

        [Display(Name = "Quilometragem:")]
        public int? Quilometro { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDiariaDeslocamentoTerrestre? SituacaoValorID { get; set; }

        public List<ResultadoConsultaDiariaDeslocamentoTerrestreViewModel> Deslocamentos { get; set; } = new List<ResultadoConsultaDiariaDeslocamentoTerrestreViewModel>();
    }
}