namespace Application.Interfaces.Modules.DividaAtiva.Administrativa
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using System;
    using ViewModel.DividaAtiva.Administrativa;
    using ViewModel.DividaAtiva.Administrativa.Passo2;
    using ViewModel.DividaAtiva.Visualizar;

    public interface IDividaAtivaAdmFisicaApplication : IBaseApplication<DividaAtiva>
    {
        DividaAtivaFisicaPasso2ViewModel ObterParaInformarDadosPasso2(int dividaAtivaID);
        DividaAtivaAnuidadeFisicaPasso2ViewModel ConfigurarValoresDataPrescricaoAnuidadePasso2(DividaAtivaAnuidadeFisicaPasso2ViewModel viewModel);
        DividaAtivaFisicaPasso1ViewModel Nova(DividaAtivaFisicaPasso1ViewModel viewModel, UsuarioLogado usuarioLogado);
        DividaAtivaFisicaPasso1ViewModel ObterParaAlterarPasso1(int dividaAtivaID);
        DividaAtivaFisicaPasso1ViewModel Alterar(DividaAtivaFisicaPasso1ViewModel viewModel, UsuarioLogado usuarioLogado);
        decimal ObterValorAnuidadePasso2(int dividaAtivaID, int exercicio);
        DividaAtivaFisicaPasso2ViewModel SalvarDadosPasso2(DividaAtivaFisicaPasso2ViewModel viewModel, UsuarioLogado usuarioLogado);
        DateTime CalcularDataTermoInicialPasso2(DateTime data);
        decimal CalcularValorAtualizadoMultaAIPasso2(DateTime dataTermoInicial, DateTime dataAutuacao, decimal valorMulta);
        bool JaCadastrouOSegundoPasso(int dividaAtivaID);
        DividaAtivaAdmFisicaMenuViewModel ObterPassosParaOMenu(int dividaAtivaID);
        DividaAtivaFisicaPasso3ViewModel ObterParaInformarDadosPasso3(int dividaAtivaID);
        DividaAtivaFisicaPasso3ViewModel SalvarDadosPasso3(DividaAtivaFisicaPasso3ViewModel viewModel, UsuarioLogado usuarioLogado);
        DividaAtivaFisicaPasso4ViewModel ObterParaInformarDadosPasso4(int dividaAtivaID);
        DividaAtivaFisicaPasso4ViewModel SalvarDadosPasso4(DividaAtivaFisicaPasso4ViewModel viewModel, UsuarioLogado usuarioLogado);
        DividaAtivaFisicaPasso5ViewModel ObterParaInformarCadin(int dividaAtivaID);
        DividaAtivaFisicaPasso5ViewModel InformarCadin(DividaAtivaFisicaPasso5ViewModel viewModel, UsuarioLogado usuarioLogado);
        DividaAtivaFisicaPasso6ViewModel ObterParaInformarDadosPasso6(int dividaAtivaID);
        DividaAtivaFisicaPasso6ViewModel SalvarDadosPasso6(DividaAtivaFisicaPasso6ViewModel viewModel, UsuarioLogado usuarioLogado);
        DividaAtivaFisicaPasso7ViewModel ObterParaInformarPagamento(int dividaAtivaID);
        DividaAtivaFisicaPasso7ViewModel InformarPagamento(DividaAtivaFisicaPasso7ViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarDividaAtivaViewModel ObterParaVisualizarPasso8(int dividaAtivaID);
        VisualizarDividaAtivaViewModel SalvarPasso8(VisualizarDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}