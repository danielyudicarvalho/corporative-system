namespace Application.Interfaces.Modules.Anuidade.Cobranca
{
    using Architecture;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using System.Collections.Generic;
    using ViewModel.Anuidade.Cobranca;
    using ViewModel.Anuidade.Cobranca.EnviarDividaAtiva;
    using ViewModel.Anuidade.Cobranca.Gerar;
    using ViewModel.Anuidade.Cobranca.Gerar.Individual;
    using ViewModel.Anuidade.Cobranca.Visualizar;

    public interface IAnuidadeCobrancaApplication : IBaseApplication<AnuidadeCobranca>
    {
        VisualizarAnuidadeCobrancaViewModel ObterPorIDVerificandoSePodeAcessarInformacao(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        GerarCobrancaAnuidadeViewModel GerarCobrancas(GerarCobrancaAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado);
        List<EnviarDividaAtivaAnuidadeCobrancaViewModel> ObterTodasCobrancasComSituacaoEncaminharParaDividaAtiva();
        GerarCobrancaIndividualAnuidadeViewModel GerarCobrancaIndividual(GerarCobrancaIndividualAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado);
        List<int> ObterCobrancasAguardandoGeracaoDeProcesso();
        GerarDocumentoAnuidadeCobrancaViewModel ObterParaGerarNotificacaoLancamento(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        GerarDocumentoAnuidadeCobrancaViewModel ObterParaGerarDespachoCancelamento(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        GerarDocumentoAnuidadeCobrancaViewModel GerarDespachoCancelamento(GerarDocumentoAnuidadeCobrancaViewModel viewModel, UsuarioLogado usuarioLogado);
        GerarDocumentoAnuidadeCobrancaViewModel GerarNotificacaoLancamento(GerarDocumentoAnuidadeCobrancaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarAnuidadeCobrancaViewModel Arquivar(ArquivarAnuidadeCobrancaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarAnuidadeCobrancaViewModel EncaminharParaDivida(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        void AtualizarAndamento(Action<AnuidadeCobranca, int, int> atualizacaoAndamento, Action<string> fimAtualizacaoAndamento, UsuarioLogado usuarioLogado);
        void AtualizarCobrancasComSituacaoEncaminharParaDividaQueHouvePagamento(Action<int, int> atualizacaoAndamento, Action<string> fimAtualizacaoAndamento, UsuarioLogado usuarioLogado);
    }
}