namespace Application.Logic.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using global::AutoMapper;
    using ViewModel.Processo.AutoInfracao.Julgamento;

    public partial class ProcessoAutoInfracaoApplication
    {
        public RelatarJulgamentoProcessoAIViewModel Relatar(RelatarJulgamentoProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var relato = Mapper.Map<ProcessoAIJulgamentoRelator>(viewModel);
            var processoAutoInfracao = viewModel.EnviandoParaJulgamento ? _service.RelatarEnviandoParaJulgamento(viewModel.ProcessoAutoInfracaoID, relato, usuarioLogado) : _service.Relatar(viewModel.ProcessoAutoInfracaoID, relato, usuarioLogado);

            viewModel.EhValido = processoAutoInfracao.EhValido;
            viewModel.AdicionarMensagens(processoAutoInfracao.ObterMensagens());
            return viewModel;
        }

        public RelatarJulgamentoProcessoAIViewModel ObterParaRelatar(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAIJulgamentoRelator = _service.ObterParaRelatar(processoAutoInfracaoID, usuarioLogado);

            var viewModel = Mapper.Map<RelatarJulgamentoProcessoAIViewModel>(processoAIJulgamentoRelator);
            viewModel.AdicionarMensagens(processoAIJulgamentoRelator.ObterMensagens());
            return viewModel;
        }

        public AlterarSituacaoRelatoJulgamentoProcessoAIViewModel AlterarSituacaoRelato(AlterarSituacaoRelatoJulgamentoProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarSituacaoRelato(viewModel.ProcessoAutoInfracaoID, Mapper.Map<ProcessoAIJulgamentoRelator>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}