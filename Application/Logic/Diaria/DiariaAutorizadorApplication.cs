namespace Application.Logic.Diaria
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria;
    using ViewModel.Diaria.Autorizador;

    public class DiariaAutorizadorApplication : BaseApplication<DiariaAutorizador>, IDiariaAutorizadorApplication
    {
        private readonly IDiariaAutorizadorService _service;
        private readonly IDiariaAutorizadorRepository _repository;

        public DiariaAutorizadorApplication(IDiariaAutorizadorService service, IDiariaAutorizadorRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public InserirDiariaAutorizadorViewModel Inserir(InserirDiariaAutorizadorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<DiariaAutorizador>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public string ObterCargoAutorizadorAtual()
        {
            return _repository.ObterUltimoAtivo()?.Cargo?.ToString();
        }

        public DiariaAutorizadorViewModel VerificaSeUsuarioLogadoPodeAutorizarDiaria(UsuarioLogado usuarioLogado)
        {
            Entidade = _service.VerificaSeUsuarioLogadoPodeAutorizarDiaria(usuarioLogado);
            var viewModel = Mapper.Map<DiariaAutorizadorViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }
    }
}