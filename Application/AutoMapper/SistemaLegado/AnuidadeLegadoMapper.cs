namespace Application.AutoMapper.SistemaLegado
{
    using Domain.Logic.Entities.Galera.Financeiro;
    using global::AutoMapper;
    using ViewModel.SistemaLegado.Anuidade.Visualizar;

    public class AnuidadeLegadoMapper : Profile
    {
        public AnuidadeLegadoMapper()
        {
            CreateMap<AnuidadeProfissionalGaleraPoco, VisualizarAnuidadeProfissionalSistemaLegadoViewModel>();
            CreateMap<AnuidadeEmpresaGaleraPoco, VisualizarAnuidadeEmpresaSistemaLegadoViewModel>();
        }
    }
}