namespace Application.AutoMapper.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using ViewModel.DividaAtiva.Administrativa;

    public partial class DividaAtivaMapper
    {
        public void MapearPasso1()
        {
            CreateMap<DividaAtivaFisicaPasso1ViewModel, DividaAtiva>();
            CreateMap<DividaAtiva, DividaAtivaFisicaPasso1ViewModel>()
                .ForMember(x => x.NumeroProcesso, vm => vm.MapFrom(u => u.ProcessoAdministrativo.NumeroProtocoloFormatado))
                .ForMember(p => p.Interessado, o =>
                {
                    o.PreCondition(x => x.ObterInteressado() != null);
                    o.MapFrom(x => x.ObterInteressado().ToString());
                });
        }
    }
}