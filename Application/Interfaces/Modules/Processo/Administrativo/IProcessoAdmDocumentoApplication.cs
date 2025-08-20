namespace Application.Interfaces.Modules.Processo.Administrativo
{
    using Architecture;
    using System.Collections.Generic;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using ViewModel.Processo.Administrativo.Documento;
    using ViewModel.Processo.Administrativo.Documento.Assinatura;
    using Application.ViewModel.Processo.Administrativo.Documento.Assinatura.Lote;
    public interface IProcessoAdmDocumentoApplication : IBaseApplication<ProcessoAdministrativo>
    {
        DocumentoAnexoProcessoAdmViewModel ObterParaAnexarDocumento(int processoAdministrativoID, UsuarioLogado usuarioLogado);
        void AnexarDocumento(DocumentoAnexoProcessoAdmViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        void AnexarDocumentoExistente(DocumentoAnexoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        void ExcluirDocumento(int processoAdministrativoID, int processoAdmDocumentoID, UsuarioLogado usuarioLogado);
        void SolicitarAssinaturaDocumento(SolicitarAssinaturaProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        void CancelarSolicitacaoAssinatura(CancelarSolicitacaoAssinaturaDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        void AtribuirInformacaoParaAssinaturaDeDocumento(InformarTextoAssinaturaDocumentoProcessoAdmViewModel viewModel,UsuarioLogado usuarioLogado);
        void AssinarDocumento(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado, string nomeBanco);
        void BloquearDocumentoParaAssinatura(SolicitacaoPendenteDeAssinaturaViewModel viewModel, UsuarioLogado usuarioLogado);
        void DesbloquearDocumentoParaAssinatura(UsuarioLogado usuarioLogado);
        SolicitarAssinaturaEmLoteProcessoAdmViewModel ObterParaSolicitarAssinaturaEmLote(int processoAdministrativoID, UsuarioLogado usuarioLogado);
        SolicitarAssinaturaEmLoteProcessoAdmViewModel ObterDocumentosAtivosPorVolumeParaSolicitarAssinaturaEmLote(int processoAdministrativoID, int processoAdmVolumeID, UsuarioLogado usuarioLogado);
        SolicitarAssinaturaEmLoteProcessoAdmViewModel SolicitarAssinaturaEmLote(SolicitarAssinaturaEmLoteProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        AlterarOuIncluirDocumentoProcessoAdmViewModel NovoDocumento(AlterarOuIncluirDocumentoProcessoAdmViewModel documento, UsuarioLogado usuarioLogado);
        AlterarOuIncluirDocumentoProcessoAdmViewModel AlterarDocumento(AlterarOuIncluirDocumentoProcessoAdmViewModel documento, UsuarioLogado usuarioLogado);
        ProcessoAdmDocumentoViewModel FinalizarDocumento(ProcessoAdmDocumentoViewModel viewModel, UsuarioLogado usuarioLogado);
        AlterarOuIncluirDocumentoProcessoAdmViewModel ValidarParaIncluirOuEditarDocumento(int processoAdministrativoID, UsuarioLogado usuarioLogado, int? processoAdmDocumentoID);
        ProcessoAdmDocumentoViewModel ObterPorID(int processoAdmDocumentoID);
        ProcessoAdmDocumentoViewModel ObterPorIDeCodigoVerificador(int processoAdmDocumentoID, string codigoVerificador);
        ProcessoAdmDocumentoViewModel ObterPorIDeCodigoVerificador(int processoAdmDocumentoID, string codigoVerificador, UsuarioLogado usuarioLogado);
        ProcessoAdmDocumentoViewModel ObterParaVisualizar(int processoAdmDocumentoID, UsuarioLogado usuarioLogado);
        IEnumerable<Select2> ObterPorIDDocOuTituloSelect2Query(Select2Query param);
    }
}