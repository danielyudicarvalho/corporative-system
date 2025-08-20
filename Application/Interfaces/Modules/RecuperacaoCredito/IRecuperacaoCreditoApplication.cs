namespace Application.Interfaces.Modules.RecuperacaoCredito
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System;
    using ViewModel.RecuperacaoCredito.Passo1;
    using ViewModel.RecuperacaoCredito.Passo2;
    using ViewModel.RecuperacaoCredito.Passo3;
    using ViewModel.RecuperacaoCredito.Passo4;
    using ViewModel.RecuperacaoCredito.Passo5;
    using ViewModel.RecuperacaoCredito.Visualizar;
    using System.Collections.Generic;
    using Application.ViewModel.RecuperacaoCredito.Manutencao;
    using Application.ViewModel.DividaAtiva.Administrativa.RecuperacaoCredito;

    public interface IRecuperacaoCreditoApplication : IBaseApplication<RecuperacaoCredito>
    {
        void VerificaSePossuiCalendarioVigente();
        int ObterQuantidadeMaximaParcelamento();
        RecuperacaoCreditoPasso1ViewModel ObterEValidarDevedorESuasDividas(int pessoaID);
        RecuperacaoCreditoPasso1ViewModel SalvarDadosPasso1(RecuperacaoCreditoPasso1ViewModel viewModel, UsuarioLogado usuarioLogado);
        RecuperacaoCreditoPasso2ViewModel ObterParaInformarDadosDivida(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        RecuperacaoCreditoPasso2ViewModel AdicionarDividaAtiva(RecuperacaoCreditoDividaAtivaPasso2ViewModel viewModel, UsuarioLogado usuarioLogado);
        RecuperacaoCreditoPasso2ViewModel ExcluirDividaAtiva(int recuperacaoCreditoID, int recuperacaoCreditoDividaAtivaID, UsuarioLogado usuarioLogado);
        RecuperacaoCreditoPasso2ViewModel SalvarDadosPasso2(RecuperacaoCreditoPasso2ViewModel viewModel, UsuarioLogado usuarioLogado);
        RecuperacaoCreditoPasso3ViewModel ObterParaInformarDadosParcelamento(int recuperacaoCreditoID);
        RecuperacaoCreditoPasso3ViewModel CarregarParcelamento(RecuperacaoCreditoPasso3ViewModel viewModel, UsuarioLogado usuarioLogado);
        RecuperacaoCreditoPasso3ViewModel SalvarDadosPasso3(RecuperacaoCreditoPasso3ViewModel viewModel, UsuarioLogado usuarioLogado);
        RecuperacaoCreditoPasso4ViewModel ObterParaInformarAssinadores(int recuperacaoCreditoID);
        RecuperacaoCreditoPasso4ViewModel SalvarDadosPasso4(RecuperacaoCreditoPasso4ViewModel viewModel, UsuarioLogado usuarioLogado);
        RecuperacaoCreditoPasso5ViewModel ObterParaFinalizar(int recuperacaoCreditoID);
        RecuperacaoCreditoPasso5ViewModel SalvarDadosPasso5(RecuperacaoCreditoPasso5ViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioTermoConfissao(RecuperacaoCreditoPasso5ViewModel viewModel);
        void AtualizarSituacao(Action<int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado);
        void AtualizarPagamentoPorRetornoBancario(Action<int, int> atualizacao,Action<string> fimAtualizacao, UsuarioLogado usuarioLogado);
        void InserirAnuidadeProfissionalEmpresaAposQuitacao(Action<int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado);
        VisualizarRecuperacaoCreditoViewModel ObterParaVisualizarVerificandoSePodeAcessarInformacao(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        VisualizarRecuperacaoCreditoViewModel Cancelar(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        VisualizarRecuperacaoCreditoViewModel GerarBoletoPorParcela(int recuperacaoCreditoID, int numeroParcela, UsuarioLogado usuarioLogado);
        VisualizarRecuperacaoCreditoViewModel GerarBoletoResidual(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        Gerar2BoletoResidualViewModel Gerar2ViaBoletoResidual(Gerar2BoletoResidualViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarRecuperacaoCreditoViewModel BaixarParcelaManual(int recuperacaoCreditoID, int numeroParcela, UsuarioLogado usuarioLogado);
        VisualizarRecuperacaoCreditoViewModel EncaminharParaDividaAtiva(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        RecuperacaoCreditoParcelaTermoPasso2ViewModel ObterValoresParcelaTermoConfissao(RecuperacaoCreditoParcelaTermoPasso2ViewModel viewModel);
        VisualizarRecuperacaoCreditoViewModel AtivarAposEncaminharParaDividaAtiva(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        IList<ResultadoConsultaRecuperacaoCreditoViewModel> ObterTodasComSituacaoEncaminharParaDividaAtiva();
        GearProcessoDividaAtivaRCViewModel ObterPorIDParaGerarDividaAtiva(int id, UsuarioLogado usuarioLogado);
    }
}