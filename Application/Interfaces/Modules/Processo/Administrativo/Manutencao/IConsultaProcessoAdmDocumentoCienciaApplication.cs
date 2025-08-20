namespace Application.Interfaces.Modules.Processo.Administrativo.Manutencao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using ViewModel.Processo.Administrativo.Documento;
    using ViewModel.Processo.Administrativo.Manutencao.Documento;

    public interface IConsultaProcessoAdmDocumentoCienciaApplication : IBasePaginacaoApplication<ConsultaDocumentoCienciaViewModel>
    {
        List<ProcessoAdmDocumentoCienciaViewModel> ObterDocumentosPendentesDeVisto(UsuarioLogado usuarioLogado);
        ConsultaDocumentoCienciaViewModel ConsultaDocumentoCienciaRealizadaPaginacao(ConsultaDocumentoCienciaViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}