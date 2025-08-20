namespace Application.Logic.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using global::AutoMapper;
    using ViewModel.Processo.AutoInfracao;
    using ViewModel.Processo.AutoInfracao.Julgamento;

    public partial class ProcessoAutoInfracaoApplication
    {
        public ProcessoAutoInfracaoViewModel ObterParaEnviarParaJulgamento(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = _service.ObterParaEnviarParaJulgamento(processoAutoInfracaoID);

            var viewModel = Mapper.Map<ProcessoAutoInfracaoViewModel>(processoAutoInfracao);
            viewModel.EhValido = processoAutoInfracao.EhValido;
            viewModel.AdicionarMensagens(processoAutoInfracao.ObterMensagens());
            return viewModel;
        }

        public EnviarParaJulgamentoProcessoAIViewModel EnviarParaJulgamento(EnviarParaJulgamentoProcessoAIViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = _service.EnviarParaJulgamento(Mapper.Map<ProcessoAIJulgamento>(viewModel), viewModel.DocumentoRecurso, viewModel.Justificativa, nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = processoAutoInfracao.EhValido;
            viewModel.AdicionarMensagens(processoAutoInfracao.ObterMensagens());
            return viewModel;
        }
    }
}