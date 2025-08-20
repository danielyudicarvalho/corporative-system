using Application.ViewModel.DividaAtiva.ConsultaPublica;

namespace Application.Interfaces.Modules.DividaAtiva.ConsultaPublica
{
    using Architecture;

    public interface IConsultaPublicaDividaAtivaAdmApplication : IBaseApplication<ConsultaPublicaDividaAtivaAdmViewModel>
    {
        ConsultaPublicaDividaAtivaAdmViewModel ConsultaDetalhadaDividaAdm(ConsultaPublicaDividaAtivaAdmViewModel viewModel);

        ConsultaPublicaDividaAtivaAdmViewModel ConsultaDividaAdm(ConsultaPublicaDividaAtivaAdmViewModel viewModel);
    }
}
