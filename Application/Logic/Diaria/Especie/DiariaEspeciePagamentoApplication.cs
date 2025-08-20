namespace Application.Logic.Diaria.Especie
{
    using Architecture;
    using Application.Interfaces.Modules.Diaria.Especie;
    using Application.ViewModel.Diaria.Especie;
    using global::AutoMapper;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.EspeciePagamento;
    using Domain.Logic.Interfaces.Service.Modules.Diaria;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    public class DiariaEspeciePagamentoApplication : BaseApplication<DiariaEspeciePagamento>, IDiariaEspeciePagamentoApplication
    {
        private readonly IDiariaEspeciePagamentoService service;
        private readonly IDiariaEspeciePagamentoRepository repository;

        public DiariaEspeciePagamentoApplication(IDiariaEspeciePagamentoService service, IDiariaEspeciePagamentoRepository repository)
        {
            this.service = service;
            this.repository = repository;
        }

        public DiariaEspeciePagamentoViewModel Inserir(DiariaEspeciePagamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Inserir(Mapper.Map<DiariaEspeciePagamento>(viewModel),viewModel.UfsSelecionadas, usuarioLogado);
            
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public VisualizarDiariaEspeciePagamentoViewModel ObterParaVisualizar(int id)
        {
            return Mapper.Map<VisualizarDiariaEspeciePagamentoViewModel>(repository.ObterPorID(id));
        }

        public DiariaEspeciePagamentoViewModel Ativar(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Ativar(id, usuarioLogado);
            var viewModel = new DiariaEspeciePagamentoViewModel {EhValido = Entidade.EhValido};
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;

        }

        public DiariaEspeciePagamentoViewModel Cancelar(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Cancelar(id, usuarioLogado);
            var viewModel = new DiariaEspeciePagamentoViewModel { EhValido = Entidade.EhValido };
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}
