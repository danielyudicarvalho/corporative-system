namespace Application.Logic.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using global::AutoMapper;
    using ViewModel.Processo.AutoInfracao.Julgamento;

    public partial class ProcessoAutoInfracaoApplication
    {
        public GerarOficioJulgamentoProcessoAIViewModel CarregarTextoPadraoGerarOficioJulgamento(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracaoID, usuarioLogado);

            var viewModel = new GerarOficioJulgamentoProcessoAIViewModel();
            if (processoAIJulgamentoOficio.EhValido)
                viewModel = Mapper.Map<GerarOficioJulgamentoProcessoAIViewModel>(processoAIJulgamentoOficio);
            else
            {
                viewModel.EhValido = processoAIJulgamentoOficio.EhValido;
                viewModel.AdicionarMensagens(processoAIJulgamentoOficio.ObterMensagens());
            }

            return viewModel;
        }

        public GerarOficioJulgamentoProcessoAIViewModel SalvarOficio(GerarOficioJulgamentoProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = _service.SalvarOficio(viewModel.ProcessoAutoInfracaoID, Mapper.Map<ProcessoAIJulgamentoOficio>(viewModel), usuarioLogado);

            viewModel.EhValido = processoAutoInfracao.EhValido;
            viewModel.AdicionarMensagens(processoAutoInfracao.ObterMensagens());
            return viewModel;
        }

        public GerarOficioJulgamentoProcessoAIViewModel SalvarEmitindoOficio(GerarOficioJulgamentoProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = _service.SalvarEmitindoOficio(viewModel.ProcessoAutoInfracaoID, Mapper.Map<ProcessoAIJulgamentoOficio>(viewModel), usuarioLogado);

            viewModel.EhValido = processoAutoInfracao.EhValido;
            viewModel.AdicionarMensagens(processoAutoInfracao.ObterMensagens());
            return viewModel;
        }
    }
}