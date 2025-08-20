namespace Application.Logic.DividaAtiva.Administrativa
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.Administrativa;
    using System;
    using ViewModel.DividaAtiva.Administrativa;
    using ViewModel.DividaAtiva.Visualizar;
    using static System.DateTime;

    public class GerarProcessoDividaAtivaAutoInfracaoApplication : BaseApplication<DividaAtiva>, IGerarProcessoDividaAtivaAutoInfracaoApplication
    {
        private readonly IGerarProcessoDividaAtivaAutoInfracaoService service;

        public GerarProcessoDividaAtivaAutoInfracaoApplication(IGerarProcessoDividaAtivaAutoInfracaoService service)
        {
            this.service = service;
        }

        public GerarProcessoDividaAtivaAIViewModel ObterParaGerarProcessoDividaAtivaOuDevolverParaInstrucao(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = service.ObterParaGerarProcessoDividaAtivaOuDevolverParaInstrucao(processoAutoInfracaoID);

            var viewModel = Mapper.Map<GerarProcessoDividaAtivaAIViewModel>(processoAutoInfracao);
            if (viewModel.EhValido)
            {
                viewModel.ValorOriginal = service.ObterValorMulta(processoAutoInfracaoID);
                return AtribuirValoresDataPrescricaoDividaAtiva(viewModel);
            }

            viewModel.AdicionarMensagens(processoAutoInfracao.ObterMensagens());
            return viewModel;
        }

        public VisualizarDividaAtivaAIViewModel CalcularValoresDataPrescricaoDividaAtiva(DateTime dataTermoInicial, DateTime dataAutuacao, decimal valorMulta)
        {
            var dividaAtivaAI = service.ValoresDataPrescricaoDividaAtiva(dataTermoInicial, dataAutuacao, valorMulta);

            var viewModel = Mapper.Map<VisualizarDividaAtivaAIViewModel>(dividaAtivaAI);
            viewModel.AdicionarMensagens(dividaAtivaAI.ObterMensagens());
            return viewModel;
        }

        public GerarProcessoDividaAtivaAIViewModel Gerar(GerarProcessoDividaAtivaAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Gerar(viewModel.ProcessoAutoInfracaoID, viewModel.DataTermoInicial ?? MinValue, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;

            if (!viewModel.EhValido)
            {
                var dataTermoInicial = viewModel.DataTermoInicial;
                viewModel = ObterParaGerarProcessoDividaAtivaOuDevolverParaInstrucao(viewModel.ProcessoAutoInfracaoID);
                viewModel.LimparMensagem();

                if (dataTermoInicial != viewModel.DataTermoInicial)
                {
                    viewModel.DataTermoInicial = dataTermoInicial;
                    viewModel = AtribuirValoresDataPrescricaoDividaAtiva(viewModel);
                }
            }

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDividaAtivaViewModel RevisaoDecisaoAI(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.RevisaoDecisao(dividaAtivaID, usuarioLogado);
            var viewModel = Mapper.Map<VisualizarDividaAtivaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        private GerarProcessoDividaAtivaAIViewModel AtribuirValoresDataPrescricaoDividaAtiva(GerarProcessoDividaAtivaAIViewModel viewModel)
        {
            if (!viewModel.JulgamentoDataRecebimentoAR.HasValue && !viewModel.JulgamentoDataPublicaoDiarioOficial.HasValue) return viewModel;

            viewModel.DataTermoInicial = service.CalcularDataTermoInicialDividaAtiva(viewModel.JulgamentoDataPublicaoDiarioOficial ?? viewModel.JulgamentoDataRecebimentoAR.Value);

            var calcularValoresDataPrescricaoDividaAtivaAI = CalcularValoresDataPrescricaoDividaAtiva(viewModel.DataTermoInicial.Value, viewModel.DataAutuacao, viewModel.ValorOriginal);
            if (!calcularValoresDataPrescricaoDividaAtivaAI.EhValido)
            {
                viewModel.AdicionarMensagens(calcularValoresDataPrescricaoDividaAtivaAI.ObterMensagens());
                return viewModel;
            }

            viewModel.DataPrescricao = calcularValoresDataPrescricaoDividaAtivaAI.DataPrescricao;
            viewModel.DataInicioJuros = calcularValoresDataPrescricaoDividaAtivaAI.DataInicioJuros;
            viewModel.ValorAtualizadoMulta = calcularValoresDataPrescricaoDividaAtivaAI.ValorDevido;
            return viewModel;
        }
    }
}