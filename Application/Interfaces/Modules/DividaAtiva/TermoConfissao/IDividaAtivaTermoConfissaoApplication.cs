namespace Application.Interfaces.Modules.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;
    using ViewModel.DividaAtiva.Administrativa.Manutencao;
    using ViewModel.DividaAtiva.TermoConfissao;
    using ViewModel.DividaAtiva.TermoConfissao.Novo;
    using ViewModel.DividaAtiva.Visualizar;

    public interface IDividaAtivaTermoConfissaoApplication : IBaseApplication<DividaAtivaTermoConfissao>
    {
        VisualizarDividaAtivaTermoConfissaoViewModel ObterParaVisualizar(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado);
        List<ResultadoConsultaDividaAtivaAdministrativaViewModel> ObterProcessosPorCpfCnpjOuNomeOuNumeroProcessoOuTipoProcesso(DividaAtivaTermoConfissaoNovoViewModel viewModel);
        List<ResultadoConsultaDividaAtivaAdministrativaViewModel> ObterProcessosPorID(List<int> idsProcesso);
        List<ResultadoConsultaDividaAtivaAdministrativaViewModel> ObterProcessosPorDividaAtivaCobrancaExecucaoFiscalID(int dividaAtivaCobrancaExecucaoFiscalID);
        DividaAtivaTermoConfissaoNovoViewModel ValidarProcessosParaGerarTermoConfissao(DividaAtivaTermoConfissaoNovoViewModel viewModel);
        DividaAtivaTermoConfissaoNovoViewModel ValidarProcessosParaGerarTermoConfissaoRecuperacaoCredito(DividaAtivaTermoConfissaoNovoViewModel viewModel);
        DividaAtivaTermoConfissaoNovoViewModel Gerar(DividaAtivaTermoConfissaoNovoViewModel viewModel, UsuarioLogado usuarioLogado);
        DividaAtivaTermoConfissaoNovoViewModel GerarRecuperacaoCredito(DividaAtivaTermoConfissaoNovoViewModel viewModel, UsuarioLogado usuarioLogado);
        DividaAtivaTermoConfissaoNovoViewModel CalcularParcelamentoConfissaoDivida(List<int> dividasIDs, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela, UsuarioLogado usuarioLogado);
        DividaAtivaTermoConfissaoNovoViewModel CalcularParcelamentoConfissaoDividaRecuperacaoCredito(List<int> dividasIDs, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela, UsuarioLogado usuarioLogado);
        DividaAtivaTermoConfissaoNovoViewModel ObterResumoValorRecuperacaoCredito(List<int> dividasIDs, UsuarioLogado usuarioLogado);
        int ObterQuantidadeMaximaDeParcelas(List<int> dividasIDs);
        SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel ObterParaSolicitarAssinatura(int dividaAtivaTermoConfissaoID);
        SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel InformarAssinadores(SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel viewModel, UsuarioLogado usuarioLogado);
        SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel AnexarTermo(SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorio(int dividaAtivaTermoConfissaoID);
        void Cancelar(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado);
        List<ProcessoAdmDocumento> ObterProcessoAdmDocumentoDosTermosAguardandoAssinatura();
        void AtualizarSituacao(Action<DividaAtivaTermoConfissao, int, int> atualizacao, Action<string> fimAtualizacao, List<KeyValuePair<int, byte[]>> relatorios, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        void Rescindir(int id, UsuarioLogado usuarioLogado);
        VisualizarDividaAtivaTermoConfissaoViewModel GerarBoleto(int id, int parcela, UsuarioLogado usuarioLogado);
        VisualizarDividaAtivaTermoConfissaoViewModel GerarBoletoIndependenteDaParcelaAnterior(int id, int parcela, UsuarioLogado usuarioLogado);
        Gerar2ViaBoletoTermoConfissaoViewModel Gerar2ViaBoleto(Gerar2ViaBoletoTermoConfissaoViewModel viewModel, UsuarioLogado usuarioLogado);
        GerarBoletoUnificadoTermoConfissaoViewModel ObterParaGerarBoletoUnificado(int id, UsuarioLogado usuarioLogado);
        GerarBoletoUnificadoTermoConfissaoViewModel GerarBoletoUnificado(GerarBoletoUnificadoTermoConfissaoViewModel viewModel, UsuarioLogado usuarioLogado);

    }
}