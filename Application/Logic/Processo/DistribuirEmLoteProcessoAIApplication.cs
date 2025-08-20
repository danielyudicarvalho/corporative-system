namespace Application.Logic.Processo
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.AutoInfracao.Distribuicao;
    using ViewModel.Processo.AutoInfracao.Distribuir.Lote;
    using ViewModel.Processo.AutoInfracao.Distribuir.Lote.Visualizar;

    public class DistribuirEmLoteProcessoAIApplication : BaseApplication<ProcessoAIDistribuicaoLote>, IDistribuirEmLoteProcessoAIApplication
    {
        private readonly IDistribuirEmLoteProcessoAIService _service;
        private readonly IProcessoAIDistribuicaoLoteRepository _repository;

        public DistribuirEmLoteProcessoAIApplication(IDistribuirEmLoteProcessoAIService service, IProcessoAIDistribuicaoLoteRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public DistribuirProcessoAIEmLoteViewModel GerarLote(DistribuirProcessoAIEmLoteViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarLote(Mapper.Map<ProcessoAIDistribuicaoLote>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public DistribuirProcessoAIEmLoteViewModel ProcessarDistribuicao(int processoAIDistribuicaoLoteID, UsuarioLogado usuarioLogado)
        {
            var viewModel = new DistribuirProcessoAIEmLoteViewModel();
            Entidade = _service.ProcessarDistribuicao(processoAIDistribuicaoLoteID, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public VisualizarProcessoAIDistribuicaoLoteViewModel ObterPorID(int processoAIDistribuicaoLoteID)
        {
            return Mapper.Map<VisualizarProcessoAIDistribuicaoLoteViewModel>(_repository.ObterPorID(processoAIDistribuicaoLoteID));
        }
    }
}