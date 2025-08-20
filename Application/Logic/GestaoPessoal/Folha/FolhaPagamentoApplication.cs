namespace Application.Logic.GestaoPessoal.Folha
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoPessoal;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Folha;
    using global::AutoMapper;
    using Interfaces.Modules.GestaoPessoal.Folha;
    using ViewModel.GestaoPessoal.Folha;

    public class FolhaPagamentoApplication : BaseApplication<FolhaPagamento>, IFolhaPagamentoApplication
    {
        private readonly IFolhaPagamentoService _folhaPagamentoService;
        private readonly IFolhaPagamentoRepository _repository;

        public FolhaPagamentoApplication(IFolhaPagamentoService folhaPagamentoService, IFolhaPagamentoRepository repository)
        {
            _folhaPagamentoService = folhaPagamentoService;
            _repository = repository;
        }

        public void Inserir(FolhaPagamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _folhaPagamentoService.InserirFolha(Mapper.Map<FolhaPagamento>(viewModel), usuarioLogado);
        }

        public void Editar(FolhaPagamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _folhaPagamentoService.EditarFolha(Mapper.Map<FolhaPagamento>(viewModel), usuarioLogado);
        }

        public void AlterarSituacao(int folhaPagamentoID, ESituacaoFolhaPagamento situacao, UsuarioLogado usuarioLogado)
        {
            Entidade = _folhaPagamentoService.AlterarSituacao(folhaPagamentoID, situacao, usuarioLogado);
        }
    }
}