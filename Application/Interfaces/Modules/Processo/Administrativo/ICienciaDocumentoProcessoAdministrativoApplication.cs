namespace Application.Interfaces.Modules.Processo.Administrativo
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using ViewModel.Processo.Administrativo.Documento;
    using ViewModel.Processo.Administrativo.Documento.Ciencia;

    public interface ICienciaDocumentoProcessoAdministrativoApplication : IBaseApplication<ProcessoAdmDocumentoCiencia>
    {
        ProcessoAdmDocumentoViewModel ValidarParaSolicitarCiencia(int processoAdmDocumentoID, UsuarioLogado usuarioLogado);
        SolicitarCienciaDocumentoProcessoAdmViewModel SolicitarCiencia(SolicitarCienciaDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        CienciaDocumentoProcessoAdmViewModel DarCiencia(CienciaDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        ProcessoAdmDocumentoCienciaViewModel ExcluirCiencia(int processoAdmDocumentoCienciaID, UsuarioLogado usuarioLogado);
    }
}