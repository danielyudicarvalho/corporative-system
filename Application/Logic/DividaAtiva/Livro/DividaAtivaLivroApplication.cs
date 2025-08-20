namespace Application.Logic.DividaAtiva.Livro
{
    using global::AutoMapper;
    using Architecture;
    using Application.Interfaces.Modules.DividaAtiva.Livro;
    using Application.ViewModel.DividaAtiva.Livro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva;

    public class DividaAtivaLivroApplication : BaseApplication<DividaAtivaLivro>, IDividaAtivaLivroApplication
    {
        private readonly IDividaAtivaLivroService service;
        private readonly IDividaAtivaLivroRepository repository;

        public DividaAtivaLivroApplication(IDividaAtivaLivroService service, IDividaAtivaLivroRepository repository)
        {
            this.service = service;
            this.repository = repository;
        }

        public VisualizarDividaAtivaLivroViewModel ObterParaVisualizar(int id)
        {
            return Mapper.Map<VisualizarDividaAtivaLivroViewModel>(repository.ObterPorID(id));
        }

        public VisualizarDividaAtivaLivroViewModel Finalizar(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Finalizar(id, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDividaAtivaLivroViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());            
            return viewModel;
        }

        public NovoLivroDividaAtivaViewModel Novo(NovoLivroDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Novo(viewModel.Exercicio ?? 0, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }
    }
}
