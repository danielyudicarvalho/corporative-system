namespace Application.Interfaces.Modules.Processo.Administrativo.Manutencao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Processo.Administrativo.Manutencao.Documento;

    public interface IConsultaProcessoAdmDocumentoApplication : IBasePaginacaoApplication<ConsultaConsultaDocumentoPorMetadadoViewModel>
    {
        ConsultaConsultaDocumentoPorMetadadoViewModel ConsultaDocumentoPorMetadadoPaginacao(ConsultaConsultaDocumentoPorMetadadoViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}