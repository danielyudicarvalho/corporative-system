namespace Application.AutoMapper.Diaria
{
    using Application.ViewModel.Diaria.Especie;
    using Application.ViewModel.Diaria.Especie.Manutencao;
    using Domain.Logic.Entities.Diaria.EspeciePagamento;
    public partial class DiariaMapper
    {
        private void EspeciePagamentoMapper()
        {
            CreateMap<DiariaEspeciePagamento, ResultadoConsultaDiariaEspeciePagamentoViewModel>();

            CreateMap<DiariaEspeciePagamento, DiariaEspeciePagamentoViewModel>();
            CreateMap<DiariaEspeciePagamentoViewModel, DiariaEspeciePagamento>();

            CreateMap<DiariaEspeciePagamento, VisualizarDiariaEspeciePagamentoViewModel>();
        }
    }
}