namespace Application.Interfaces.Modules.Processo.Administrativo.ControlePostagem
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using System.Collections.Generic;
    using ViewModel.Processo.Administrativo.Postagem;
    using ViewModel.Processo.Administrativo.Postagem.AR;
    using ViewModel.Processo.Administrativo.Postagem.Relatorio;
    using ViewModel.Processo.Administrativo.Postagem.Vincular;

    public interface IProcessoAdmPostagemApplication : IBaseApplication<ProcessoAdministrativo>
    {
        VincularControlePostagemPesquisaViewModel VincularControlePostagem(VincularControlePostagemPesquisaViewModel viewModel, int processoAdmInteressadoID, UsuarioLogado usuarioLogado);
        InformarPublicacaoDiarioOficialViewModel ObterParaInformarPublicacaoDiarioOficial(int processoAdmPostagemID, UsuarioLogado usuarioLogado);
        InformarPublicacaoDiarioOficialViewModel InformarPublicacaoDiarioOficial(InformarPublicacaoDiarioOficialViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        InformarNumeroARProcessoAdmViewModel InformarNumeroAR(InformarNumeroARProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        InformarNumeroARProcessoAdmViewModel ObterParaInformarNumeroAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado);
        List<ResulatadoConsultaGerarRelatorioPostagemProcessoAdmViewModel> ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoAdm(int areaID, int? usuarioCadastroID);
        GerarRelatorioPostagemProcessoAdmViewModel GerarRelatorioPostagem(GerarRelatorioPostagemProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        ReceberARProcessoAdmViewModel ObterParaReceberAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado);
        ReceberARProcessoAdmViewModel ReceberAR(ReceberARProcessoAdmViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        VisualizarProcessoAdmPostagemViewModel ObterParaVisualizar(int processoAdmPostagemID);
        InformarNumeroARProcessoAdmViewModel CancelarNumeroAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado);
        ReceberARProcessoAdmViewModel InformarDevolucaoARRecebido(ReceberARProcessoAdmViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        ReceberARProcessoAdmViewModel ObterParaInformarDevolucaoARRecebido(int processoAdmPostagemID, UsuarioLogado usuarioLogado);
    }
}