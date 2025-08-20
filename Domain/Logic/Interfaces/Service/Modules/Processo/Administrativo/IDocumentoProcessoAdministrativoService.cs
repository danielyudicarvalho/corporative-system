namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Architecture;
    using Entities.Processo.Administrativo.Documento;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    public interface IDocumentoProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo AnexarDocumento(ProcessoAdmDocumento processoAdmDocumento, string nomeBanco, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo AnexarDocumentoExistente(ProcessoAdmDocumento processoAdmDocumento, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo AnexarEmDocumentoPendente(ProcessoAdmDocumento processoAdmDocumento, string nomeBanco, UsuarioLogado usuarioLogado);
        ProcessoAdmDocumento NovoDocumento(ProcessoAdmDocumento documento, UsuarioLogado usuarioLogado);
        ProcessoAdmDocumento AlterarDocumento(ProcessoAdmDocumento documento, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo ExcluirDocumento(ProcessoAdmDocumento processoAdmDocumento, UsuarioLogado usuarioLogado);
        ProcessoAdmDocumento Finalizar(ProcessoAdmDocumento documento, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo ObterParaSolicitarAssinatura(int processoAdministrativoID, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo SolicitarAssinaturaDocumento(int processoAdministrativoID, IList<int> usuariosIDs, ProcessoAdmControleAssinatura processoAdmControleAssinatura, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo SolicitarAssinaturaEmLote(int processoAdministrativoID, IList<int> usuariosIDs, IList<int> documentosProcessoAdmIDs, ETipoAssinaturaDocumento tipoAssinatura, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo CancelarSolicitacaoAssinaturaDocumento(int processoAdministrativoID, ProcessoAdmControleAssinatura processoAdmControleAssinatura, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo AssinarDocumento(List<ProcessoAdmControleAssinatura> controleAssinaturas, UsuarioLogado usuarioLogado, int? cargoID, string senha, string nomeBanco);
        ProcessoAdministrativo BloquearDocumentoParaAssinatura(int processoAdministrativoID, int processoAdmDocumentoID, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo AtribuirInformacaoParaAssinaturaDeDocumento(int processoAdministrativoID,ProcessoAdmControleAssinatura processoAdmControleAssinatura, UsuarioLogado usuarioLogado);
        void DesbloquearDocumentoParaAssinatura(UsuarioLogado usuarioLogado);
        ProcessoAdmDocumento ValidarParaIncluirOuEditarDocumento(int processoAdministrativoID, UsuarioLogado usuarioLogado, int? processoAdmDocumentoID);
        ProcessoAdministrativo ValidarParaGerarPdfDoProcesso(int processoAdministrativoID, UsuarioLogado usuarioLogado);
        ProcessoAdmDocumento ObterDocumentoPorCodigoVerificador(string codigoVerificador);
        ProcessoAdmDocumento ObterParaVisualizar(int processoAdmDocumentoID, UsuarioLogado usuarioLogado);
    }
}