namespace Application.Logic.Diaria.DeslocamentoTerrestre
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.DeslocamentoTerrestre;
    using ViewModel.Diaria.DeslocamentoTerrestre;
    using ViewModel.Diaria.DeslocamentoTerrestre.Visualizar;

    public class DiariaDeslocamentoTerrestreApplication : BaseApplication<DiariaDeslocamentoTerrestre>, IDiariaDeslocamentoTerrestreApplication
    {
        private readonly IDiariaDeslocamentoTerrestreService _service;
        private readonly IDiariaDeslocamentoTerrestreRepository _repository;

        public DiariaDeslocamentoTerrestreApplication(IDiariaDeslocamentoTerrestreService service, IDiariaDeslocamentoTerrestreRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public InserirDiariaDeslocamentoTerrestreViewModel Inserir(InserirDiariaDeslocamentoTerrestreViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<DiariaDeslocamentoTerrestre>(viewModel), viewModel.CadastrarRetornoInvertendoMunicipios == EBoleano.SIM, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDiariaDeslocamentoTerrestreViewModel ObterParaVisualizar(int diariaDeslocamentoTerrestreID)
        {
            Entidade = _service.ObterPorID(diariaDeslocamentoTerrestreID);

            var viewModel = Mapper.Map<VisualizarDiariaDeslocamentoTerrestreViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDiariaDeslocamentoTerrestreViewModel Ativar(int diariaDeslocamentoTerrestreID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Ativar(diariaDeslocamentoTerrestreID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDiariaDeslocamentoTerrestreViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDiariaDeslocamentoTerrestreViewModel Cancelar(int diariaDeslocamentoTerrestreID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(diariaDeslocamentoTerrestreID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDiariaDeslocamentoTerrestreViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public int? ObterDistancia(int municipioOrigemID, int municipioDestinoID)
        {
            return _repository.ObterDistanciaAtiva(municipioOrigemID, municipioDestinoID);
        }
    }
}