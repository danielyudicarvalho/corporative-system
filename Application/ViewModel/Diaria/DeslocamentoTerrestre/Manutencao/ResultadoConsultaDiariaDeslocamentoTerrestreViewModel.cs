namespace Application.ViewModel.Diaria.DeslocamentoTerrestre.Manutencao
{
    using Domain.Logic.ConstantTypes;

    public class ResultadoConsultaDiariaDeslocamentoTerrestreViewModel
    {
        public int DiariaDeslocamentoTerrestreID { get; set; }
        public string MunicipioOrigem { get; set; }
        public string MunicipioDestino { get; set; }
        public int Quilometro { get; set; }
        public ESituacaoDiariaDeslocamentoTerrestre SituacaoValorID { get; set; }
    }
}