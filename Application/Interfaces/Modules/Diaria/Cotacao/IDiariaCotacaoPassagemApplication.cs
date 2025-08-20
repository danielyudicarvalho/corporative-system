namespace Application.Interfaces.Modules.Diaria.Cotacao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;
    using ViewModel.Diaria.Cotacao;
    using ViewModel.Diaria.Cotacao.Analisar;
    using Application.ViewModel.Diaria.Cotacao.Situacao;
    using ViewModel.Diaria.Manutencao.Cotacao.AguardandoAutorizacao;

    public interface IDiariaCotacaoPassagemApplication : IBaseApplication<DiariaSolicitacao>
    {
        VisualizarDiariaCotacaoViewModel ObterParaVisualizarCotacao(Guid codigo, int? diariaCotacaoID);
        NovaCotacaoDiariaViewModel ObterParaCotarPassagens(Guid id);
        NovaCotacaoDiariaViewModel InserirCotacao(NovaCotacaoDiariaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        EscolherPassagemViewModel ObterParaEscolherPassagem(Guid id);
        EscolherPassagemViewModel EscolherPassagem(EscolherPassagemViewModel viewModel, UsuarioLogado usuarioLogado);
        AnalisarPassagemViewModel ObterParaAnalisarPassagem(Guid id);
        AnalisarPassagemViewModel AnalisarPassagem(AnalisarPassagemViewModel viewModel, UsuarioLogado usuarioLogado);
        ConsultaCotacaoAguardandoAutorizacaoViewModel AutorizarEmissaoPassagem(ConsultaCotacaoAguardandoAutorizacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        RejeitarEmissaoPassagemDiariaViewModel RejeitarEmissaoPassagem(RejeitarEmissaoPassagemDiariaViewModel viewModel, UsuarioLogado usuarioLogado);

        AlterarSituacaoCotacaoDiariaViewModel ObterParaAlterarSituacao(Guid id);
        AlterarSituacaoCotacaoDiariaViewModel AlterarSituacao(AlterarSituacaoCotacaoDiariaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
    }
}