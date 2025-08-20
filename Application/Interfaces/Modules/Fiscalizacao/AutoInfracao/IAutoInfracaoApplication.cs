namespace Application.Interfaces.Modules.Fiscalizacao.AutoInfracao
{
    using System;
    using Domain.Architecture;
    using Application.ViewModel.Fiscalizacao.Auto.Visualizar;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using System.Collections.Generic;
    using ViewModel.Fiscalizacao.Auto;
    using ViewModel.Fiscalizacao.Postagem;
    using ViewModel.Processo.AutoInfracao.Novo;
    public interface IAutoInfracaoApplication : IBaseApplication<AutoInfracao>
    {
        VisualizarAutoInfracaoViewModel ObterPorID(int id);
        VisualizarAutoInfracaoViewModel ObterPorNumero(Guid numero);
        InstrucaoAtuoInfracaoViewModel Instruir(InstrucaoAtuoInfracaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        VisualizarAutoInfracaoViewModel CancelarInstrucao(int autoInfracaoID, int autoInfracaoInstrucaoID, UsuarioLogado usuarioLogado);
        List<ResultadoConsultaAIAguardandoAssinaturaViewModel> ObterAutosAguardandoAssinaturaPorFiscalID(int fiscalPessoaID);
        List<AutoInfracaoGerarProcessoViewModel> ObterAutosParaGerarProcesso();
        GerarProcessoAutoInfracaoViewModel ObterParaGerarProcesso(int autoInfracaoID);
        ConsultaPostagemAutoInfracaoViewModel CancelarNumeroAR(int autoInfracaoID, ConsultaPostagemAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado);
        ReceberARViewModel ObterParaInformarDevolucaoARRecebido(int autoInfracaoID);
        ReceberARViewModel InformarDevolucaoARRecebido(ReceberARViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioInstrucaoAutoInfracao(int autoInfracaoInstrucaoID);
        ComplementarDefesaInstrucaoAIViewModel ComplementarDefesa(ComplementarDefesaInstrucaoAIViewModel viewModel, UsuarioLogado usuarioLogado);
        ComplementarDefesaInstrucaoAIViewModel ComplementarInstrucao(ComplementarDefesaInstrucaoAIViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarAutoInfracaoViewModel CancelarComplementacao(int autoInfracaoID, int autoInfracaoComplementacaoID, UsuarioLogado usuarioLogado);
    }
}