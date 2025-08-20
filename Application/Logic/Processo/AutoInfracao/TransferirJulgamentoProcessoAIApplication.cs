namespace Application.Logic.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo;
    using ViewModel.Processo.AutoInfracao;

    public partial class ProcessoAutoInfracaoApplication
    {
        public TransferirJulgamentoProcessoAIViewModel CarregarModalParaTransferirJulgamento(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = _service.ObterParaTransferirJulgamento(processoAutoInfracaoID);

            var viewModel = new TransferirJulgamentoProcessoAIViewModel { ProcessoAutoInfracaoID = processoAutoInfracao.ProcessoAutoInfracaoID };
            if (processoAutoInfracao.EhValido)
            {
                viewModel.Motivos = Mapper.Map<List<ProcessoMotivoViewModel>>(_processoMotivoRepository.ObterAtivosPorSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO));
                viewModel.InstanciasJulgadoras = Mapper.Map<List<ProcessoAIInstanciaJulgadoraViewModel>>(_processoAIInstanciaJulgadoraRepository.ObterTodasAtivasPorNivel(ENivelInstanciaProcesso.Primeira_Instância).Where(i => i.ProcessoAIInstanciaJulgadoraID != processoAutoInfracao.ProcessoAIInstanciaJulgadoraID));
                return viewModel;
            }

            viewModel.EhValido = false;
            viewModel.AdicionarMensagens(processoAutoInfracao.ObterMensagens());
            return viewModel;
        }

        public TransferirJulgamentoProcessoAIViewModel TransferirJulgamento(TransferirJulgamentoProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = _service.TransferirJulgamento(Mapper.Map<ProcessoAutoInfracao>(viewModel), usuarioLogado);

            viewModel.EhValido = processoAutoInfracao.EhValido;
            viewModel.AdicionarMensagens(processoAutoInfracao.ObterMensagens());
            return viewModel;
        }
    }
}