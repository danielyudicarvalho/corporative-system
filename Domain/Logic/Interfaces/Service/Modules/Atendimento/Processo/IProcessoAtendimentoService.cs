namespace Domain.Logic.Interfaces.Service.Modules.Atendimento.Processo
{
    using Entities.Atendimento;
    using Entities.Poco.Atendimento.Processo;
    using Architecture;
    using Entities.Autenticacao;

    public interface IProcessoAtendimentoService : IBaseService<Processo>
    {
        Processo ObterDocumentosParaMergeDoPDF(int processoID);
        GerarPdfProcessoAtendimentoPoco GerarPdf(GerarPdfProcessoAtendimentoPoco gerarPdfProcessoAtendimentoPoco, UsuarioLogado usuarioLogado);
        Processo GerarProcessoAdm(int processoID, UsuarioLogado usuarioLogado);
        Processo GerarProcessoAdm(int processoID,int areaAtualID, UsuarioLogado usuarioLogado);
        Processo ObterParaAutorizarRejeitarRelato(int processoID, UsuarioLogado usuarioLogado);
        Processo AutorizarRelato(int processoID, UsuarioLogado usuarioLogado);
        Processo RejeitarRelato(int processoID,string motivo, UsuarioLogado usuarioLogado);
    }
}