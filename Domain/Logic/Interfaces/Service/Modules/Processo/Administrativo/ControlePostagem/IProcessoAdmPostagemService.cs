namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.ControlePostagem
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Postagem;
    using Entities.Postagem;
    using Entities.Processo.Administrativo.Postagem;
    using System;
    using System.Collections.Generic;

    public interface IProcessoAdmPostagemService : IBaseService<ProcessoAdmPostagem>
    {
        ProcessoAdmPostagem VincularControlePostagem(int processoAdmInteressadoID, DateTime dataLimite, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem VincularControlePostagem(int processoAdmInteressadoID, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem ObterParaInformarPublicacaoDiarioOficial(int processoAdmPostagemID, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem InformarPublicacaoDiarioOficial(ProcessoAdmPostagem processoAdmPostagem, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem InformarNumeroAR(ControlePostagem controlePostagem, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem InformarNumeroAR(ControlePostagem controlePostagem, DateTime dataCadastroAR, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem ObterParaInformarNumeroAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem GerarRelatorioPostagem(List<int> vinculosIds, int areaID, DateTime dataPostagem, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem ReceberARFisico(int processoAdmPostagemID, ReceberAR receberAR,UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem ReceberAR(int processoAdmPostagemID, ReceberAR receberAr, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem ObterParaReceberAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem CancelarNumeroAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem ObterParaVisualizar(int processoAdmPostagemID);
        ProcessoAdmPostagem InformarPostagemSemRelatorio(int processoAdmPostagemID, DateTime dataPostagem, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem ObterParaInformarDevolucaoARRecebido(int processoAdmPostagemID, UsuarioLogado usuarioLogado);
        ProcessoAdmPostagem InformarDevolucaoARRecebido(int processoAdmPostagemID, ReceberAR devolucaoRecebimentoAR, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
    }
}