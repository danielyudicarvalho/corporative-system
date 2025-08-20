namespace Application.Logic.DividaAtiva.Administrativa.Fisica
{
    using Architecture;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.Administrativa;
    using ViewModel.DividaAtiva.Administrativa;

    public partial class DividaAtivaAdmFisicaApplication : BaseApplication<DividaAtiva>, IDividaAtivaAdmFisicaApplication
    {
        private readonly IDividaAtivaAdmFisicaService _service;
        private readonly IDividaAtivaRepository _repository;

        public DividaAtivaAdmFisicaApplication(IDividaAtivaAdmFisicaService service, IDividaAtivaRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public bool JaCadastrouOSegundoPasso(int dividaAtivaID)
        {
            return _repository.JaCadastrouOSegundoPasso(dividaAtivaID);
        }

        public DividaAtivaAdmFisicaMenuViewModel ObterPassosParaOMenu(int dividaAtivaID)
        {
            return Mapper.Map<DividaAtivaAdmFisicaMenuViewModel>(_repository.ObterPorID(dividaAtivaID)) ?? new DividaAtivaAdmFisicaMenuViewModel { DividaAtivaID = dividaAtivaID };
        }
    }
}