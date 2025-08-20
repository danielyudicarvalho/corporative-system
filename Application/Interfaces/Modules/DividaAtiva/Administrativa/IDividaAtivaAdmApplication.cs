namespace Application.Interfaces.Modules.DividaAtiva.Administrativa
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using System;
    using ViewModel.DividaAtiva.Administrativa;
    using ViewModel.DividaAtiva.Administrativa.Cobranca;
    using ViewModel.DividaAtiva.Administrativa.Cobranca.Financeiro;
    using ViewModel.DividaAtiva.Visualizar;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca.Notificacao;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca.TermoInscricao;
    public interface IDividaAtivaAdmApplication : IBaseApplication<DividaAtiva>
    {
        VisualizarDividaAtivaViewModel ObterParaVisualizarVerificandoSePodeAcessarInformacao(int dividaAtivaID, UsuarioLogado usuarioLogado);
        AtualizarSituacaoDividaAtivaViewModel AtualizarSituacaoManual(AtualizarSituacaoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarDividaAtivaMemoriaCalculoViewModel ObterMemoriaCalculoValorAtualizadoCobranca(int dividaAtivaID, UsuarioLogado usuarioLogado);
        GerarCartaCobrancaDividaAtivaViewModel ObterParaGerarCartaCobranca(int dividaAtivaID, UsuarioLogado usuarioLogado);
        void GerarCartaCobranca(GerarCartaCobrancaDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado);
        AnexoCobrancaDividaAtivaViewModel InformarAnexoECriarVinculoDePostagemCartaCobranca(AnexoCobrancaDividaAtivaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        void CancelarCartaCobranca(int dividaAtivaID, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioCartaDeCobranca(int dividaAtivaID);
        GerarNotificacaoInscricaoDividaAtivaViewModel ObterParaGerarNotificacaoInscricao(int dividaAtivaID, UsuarioLogado usuarioLogado);
        VisualizarDividaAtivaViewModel CancelarNotificacaoInscricao(int dividaAtivaID, UsuarioLogado usuarioLogado);
        GerarNotificacaoInscricaoDividaAtivaViewModel GerarNotificacaoInscricao(GerarNotificacaoInscricaoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado);
        AnexoCobrancaDividaAtivaViewModel InformarAnexoECriarVinculoDePostagemNotificacaoInscricao(AnexoCobrancaDividaAtivaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioNotificacaoInscricao(int dividaAtivaID);
        GerarTermoInscricaoDividaAtivaViewModel ObterParaGerarTermoInscricao(int dividaAtivaID, UsuarioLogado usuarioLogado);
        GerarTermoInscricaoDividaAtivaViewModel GerarTermoInscricao(GerarTermoInscricaoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado);
        AnexoCobrancaDividaAtivaViewModel InformarAnexoTermoInscricao(AnexoCobrancaDividaAtivaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioTermoInscricao(int dividaAtivaID);
        VisualizarDividaAtivaViewModel CancelarTermoInscricao(int dividaAtivaID, UsuarioLogado usuarioLogado);
        GerarCDADividaAtivaAdmViewModel CarregarMemoriaDeCalculoGeracaoCDADividaAtiva(int dividaAtivaID, UsuarioLogado usuarioLogado);
        GerarCDADividaAtivaAdmViewModel GerarCDA(GerarCDADividaAtivaAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioCDA(int dividaAtivaID);
        AnexoCobrancaDividaAtivaViewModel InformarAnexoCDA(AnexoCobrancaDividaAtivaViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        VisualizarDividaAtivaViewModel PodeInformarAnexoCDA(int dividaAtivaID);
        void CancelarCDA(int dividaAtivaID, UsuarioLogado usuarioLogado);
        void EnviarParaProtesto(EnviarProcessoParaProtestoViewModel viewModel, UsuarioLogado usuarioLogado);
        void InformarDataPagamentoCartorio(InformarDataPagamentoCartorioViewModel viewModel, UsuarioLogado usuarioLogado);
        void InformarCartorioEDataProtesto(InformarCartorioDataProtestoViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarDividaAtivaViewModel CancelarProtesto(int dividaAtivaID, UsuarioLogado usuarioLogado);
        void GerarBoletoCobranca(GerarBoletoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado);
        void Gerar2ViaBoletoCobranca(GerarBoletoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado);
        void EnviarParaCADIN(int dividaAtivaID, UsuarioLogado usuarioLogado);
        void CancelarPagamento(int dividaAtivaID, UsuarioLogado usuarioLogado);
        void AtualizarSituacaoAutomatica(Action<DividaAtiva, int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado);
        AtualizarInformacoesCADINViewModel InformarDataCADIN(AtualizarInformacoesCADINViewModel viewModel, UsuarioLogado usuarioLogado);
        AlterarDataTermoInicialViewModel AlterarDataTermoInicial(AlterarDataTermoInicialViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}