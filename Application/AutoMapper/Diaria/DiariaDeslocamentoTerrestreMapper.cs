namespace Application.AutoMapper.Diaria
{
    using Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using ViewModel.Diaria.DeslocamentoTerrestre;
    using ViewModel.Diaria.DeslocamentoTerrestre.Manutencao;
    using ViewModel.Diaria.DeslocamentoTerrestre.Visualizar;

    public partial class DiariaMapper
    {
        private void DeslocamentoTerrestreMapper()
        {
            CreateMap<DiariaDeslocamentoTerrestre, ResultadoConsultaDiariaDeslocamentoTerrestreViewModel>();
            CreateMap<InserirDiariaDeslocamentoTerrestreViewModel, DiariaDeslocamentoTerrestre>();
            CreateMap<DiariaDeslocamentoTerrestre, VisualizarDiariaDeslocamentoTerrestreViewModel>()
                .ForMember(x => x.PodeSerCancelado, y => y.MapFrom(z => z.PodeSerCancelado()))
                .ForMember(x => x.PodeSerAtivado, y => y.MapFrom(z => z.PodeSerAtivado()));
        }
    }
}