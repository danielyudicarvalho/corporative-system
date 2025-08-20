namespace Application.Interfaces.Modules.Diaria.Reembolso
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;
    using ViewModel.Cadastro.Arquivo.Anexo;
    using ViewModel.Diaria.Reembolso;
    using ViewModel.Diaria.Solicitacao.AguardandoPagamento.Manutencao;
    using ViewModel.Diaria.Solicitacao.Autorizacao;

    public interface IDiariaReembolsoApplication : IBaseApplication<DiariaSolicitacao>
    {
        SolicitarReembolsoDiariaViewModel ObterParaSolicitarReembolso(Guid codigo);
        SolicitarReembolsoDiariaViewModel SolicitarReembolso(SolicitarReembolsoDiariaViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        AnalisarReembolsoDiariaViewModel ObterParaAnalisarReembolso(Guid codigo, int diariaReembolsoID);
        AnalisarReembolsoDiariaViewModel Analisar(AnalisarReembolsoDiariaViewModel viewModel, UsuarioLogado usuarioLogado);
        AutorizacaoDiariaSolicitacaoViewModel Autorizar(AutorizacaoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        IndeferirDiariaReembolsoViewModel Indeferir(IndeferirDiariaReembolsoViewModel viewModel, UsuarioLogado usuarioLogado);
        ConsultaDiariaAguardandoPagamentoViewModel InformarPagamento(int diariaReembolsoID, NovoAnexoViewModel anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
    }
}