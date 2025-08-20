namespace Application.Interfaces.Modules.GestaoDocumento
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using System;
    using System.Collections.Generic;
    using ViewModel.GestaoDocumento;
    using ViewModel.GestaoDocumento.Manutencao;
    using ViewModel.GestaoDocumento.Passo;
    using ViewModel.GestaoDocumento.Passo.NivelAcesso;
    using ViewModel.GestaoDocumento.Passo.PalavraChave;
    using ViewModel.GestaoDocumento.Visualizar;

    public interface IGeDocApplication : IBaseApplication<GeDoc>
    {
        GeDocMenuViewModel ObterPassosParaMenu(Guid codigo);
        VisualizarGeDocViewModel ObterParaVisualizar(Guid id);
        Passo1DadosGeDocViewModel ObterParaAlterarDadosDocumento(Guid codigo);
        Passo1DadosGeDocViewModel InformarDadosDocumento(Passo1DadosGeDocViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        Passo2NivelAcessoGeDocViewModel ObterParaInformarNivelAcesso(Guid codigo);
        Passo2NivelAcessoGeDocViewModel InformarNivelAcesso(Passo2NivelAcessoGeDocViewModel viewModel, UsuarioLogado usuarioLogado);
        Passo2NivelAcessoGeDocViewModel AdicionarNivelAcesso(AdicionarNivelAcessoGeDocViewModel viewModel, UsuarioLogado usuarioLogado);
        Passo2NivelAcessoGeDocViewModel MarcarNivelAcessoParaSerCancelado(AdicionarNivelAcessoGeDocViewModel viewModel, UsuarioLogado usuarioLogado);
        Passo3PalavraChaveGeDocViewModel ObterParaInformarPalavraChave(Guid codigo);
        Passo3PalavraChaveGeDocViewModel InformarPalavraChave(Guid codigo, UsuarioLogado usuarioLogado);
        Passo3PalavraChaveGeDocViewModel AdicionarPalavraChave(AdicionarPalavraChaveGeDocViewModel viewModel, UsuarioLogado usuarioLogado);
        Passo3PalavraChaveGeDocViewModel MarcarPalavraChaveParaSerCancelada(AdicionarPalavraChaveGeDocViewModel viewModel, UsuarioLogado usuarioLogado);
        AtualizarOuRevisarGeDocViewModel ObterParaRevisar(Guid codigo);
        AtualizarOuRevisarGeDocViewModel Revisar(AtualizarOuRevisarGeDocViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        AtualizarOuRevisarGeDocViewModel ObterParaAtualizar(Guid codigo);
        AtualizarOuRevisarGeDocViewModel Atualizar(AtualizarOuRevisarGeDocViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        Passo2NivelAcessoGeDocViewModel ObterParaAlterarNivelAcesso(Guid codigo);
        Passo2NivelAcessoGeDocViewModel AlterarNivelAcesso(Passo2NivelAcessoGeDocViewModel viewModel, UsuarioLogado usuarioLogado);
        Passo3PalavraChaveGeDocViewModel ObterParaAlterarPalavraChave(Guid codigo);
        Passo3PalavraChaveGeDocViewModel AlterarPalavraChave(Guid codigo, UsuarioLogado usuarioLogado);
        ConsultaGeDocViewModel AdicionarAcessoRapido(Guid codigo, ConsultaGeDocViewModel viewModel, UsuarioLogado usuarioLogado);
        ConsultaGeDocViewModel CancelarAcessoRapido(Guid codigo, ConsultaGeDocViewModel viewModel, UsuarioLogado usuarioLogado);
        List<ProcedimentoOuManualAcessoRapidoViewModel> ObterDocumentosAcessoRapido(UsuarioLogado usuarioLogado);
    }
}