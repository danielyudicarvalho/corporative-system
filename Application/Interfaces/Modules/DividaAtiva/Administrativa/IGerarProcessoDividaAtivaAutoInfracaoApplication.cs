namespace Application.Interfaces.Modules.DividaAtiva.Administrativa
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using System;
    using ViewModel.DividaAtiva.Administrativa;
    using ViewModel.DividaAtiva.Visualizar;

    public interface IGerarProcessoDividaAtivaAutoInfracaoApplication : IBaseApplication<DividaAtiva>
    {
        GerarProcessoDividaAtivaAIViewModel ObterParaGerarProcessoDividaAtivaOuDevolverParaInstrucao(int processoAutoInfracaoID);
        VisualizarDividaAtivaAIViewModel CalcularValoresDataPrescricaoDividaAtiva(DateTime dataTermoInicial, DateTime dataAutuacao, decimal valorMulta);
        GerarProcessoDividaAtivaAIViewModel Gerar(GerarProcessoDividaAtivaAIViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarDividaAtivaViewModel RevisaoDecisaoAI(int dividaAtivaID, UsuarioLogado usuarioLogado);
    }
}