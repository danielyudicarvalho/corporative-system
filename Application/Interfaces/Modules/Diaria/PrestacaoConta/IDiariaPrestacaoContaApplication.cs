namespace Application.Interfaces.Modules.Diaria.PrestacaoConta
{
    using Application.ViewModel.Diaria.PrestacaoConta.Conferencia;
    using Domain.Architecture;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;
    using ViewModel.Diaria.PrestacaoConta;
    public interface IDiariaPrestacaoContaApplication : IBaseApplication<DiariaSolicitacao>
    {
        AnalisarPrestacaoContaDiariaViewModel ObterParaAnalisarPrestacaoConta(Guid codigo);
        AnalisarPrestacaoContaDiariaViewModel Analisar(AnalisarPrestacaoContaDiariaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        InserirDiariaPrestacaoContaViewModel ObterParaInserirPrestacaoConta(Guid codigo);
        InserirDiariaPrestacaoContaViewModel Inserir(InserirDiariaPrestacaoContaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioDeViagem(int diariaSolicitacaoID);
        ConferirPrestacaoContaDiariaViewModel Confirmar(ConferirPrestacaoContaDiariaViewModel ViewModel, UsuarioLogado usuarioLogado);
        ConfirmarRefazerPrestacaoContaDiariaViewModel ConfirmarRefazer(ConfirmarRefazerPrestacaoContaDiariaViewModel viewModel, UsuarioLogado usuarioLogado);

    }
}