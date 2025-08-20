namespace Application.Logic.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using global::AutoMapper;
    using ViewModel.Processo.AutoInfracao;
    using ViewModel.Processo.AutoInfracao.Julgamento;

    public partial class ProcessoAutoInfracaoApplication
    {
        public ProcessoAutoInfracaoViewModel ObterParaInformarJulgamento(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = _service.ObterParaInformarJulgamento(processoAutoInfracaoID);

            var viewModel = Mapper.Map<ProcessoAutoInfracaoViewModel>(processoAutoInfracao);
            viewModel.EhValido = processoAutoInfracao.EhValido;
            viewModel.AdicionarMensagens(processoAutoInfracao.ObterMensagens());
            return viewModel;
        }

        public InformarJulgamentoProcessoAIViewModel InformarJulgamento(InformarJulgamentoProcessoAIViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = _service.InformarJulgamento(Mapper.Map<ProcessoAIJulgamento>(viewModel), Mapper.Map<ControlePostagem>(viewModel), viewModel.DocumentoRecurso, nomeBanco, usuarioLogado);

            viewModel.EhValido = processoAutoInfracao.EhValido;
            viewModel.AdicionarMensagens(processoAutoInfracao.ObterMensagens());
            return viewModel;
        }
    }
}