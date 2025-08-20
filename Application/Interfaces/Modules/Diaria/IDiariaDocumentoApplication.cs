namespace Application.Interfaces.Modules.Diaria
{
    using Architecture;
    using Application.ViewModel.Diaria.Documento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    public interface IDiariaDocumentoApplication : IBaseApplication<DiariaSolicitacao>
    {
        EmpenhoDiariaViewModel ObterParaInformarEmpenho(int diariaSolicitacaoID);
        EmpenhoDiariaViewModel InformarEmpenho(EmpenhoDiariaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        AutorizacaoParaPagamentoDiariaViewModel ObterParaInformarAutorizacaoParaPagamentoDiaria(int diariaSolicitacaoID);
        AutorizacaoParaPagamentoDiariaViewModel InformarAutorizacaoParaPagamento(AutorizacaoParaPagamentoDiariaViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}
