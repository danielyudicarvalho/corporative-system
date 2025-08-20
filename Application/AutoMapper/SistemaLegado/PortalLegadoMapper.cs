namespace Application.AutoMapper.SistemaLegado
{
    using Application.ViewModel.SistemaLegado.Portal;
    using global::AutoMapper;
    using Domain.Logic.Entities.Legado.Portal;

    public class PortalLegadoMapper : Profile
    {
        public PortalLegadoMapper()
        {
            CreateMap<UsuarioPortalLegado, UsuarioPortalLegadoViewModel>();
        }
    }
}
