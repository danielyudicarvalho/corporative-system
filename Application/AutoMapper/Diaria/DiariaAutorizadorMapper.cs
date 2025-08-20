namespace Application.AutoMapper.Diaria
{
    using Domain.Logic.Entities.Diaria;
    using ViewModel.Diaria.Autorizador;

    public partial class DiariaMapper
    {
        private void AutorizadorMapper()
        {
            CreateMap<DiariaAutorizador, InserirDiariaAutorizadorViewModel>();
            CreateMap<InserirDiariaAutorizadorViewModel, DiariaAutorizador>();
            CreateMap<DiariaAutorizador, DiariaAutorizadorViewModel>();
        }
    }
}