namespace Application.Interfaces.Modules.Processo.Administrativo.Manutencao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Processo.Administrativo.Documento.Assinatura;

    public interface IConsultaProcessoAdmControleAssinaturaApplication : IBasePaginacaoApplication<ConsultaAssinarDocumentoProcessoAdmViewModel>
    {
        SolicitacaoPendenteDeAssinaturaViewModel ObterSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(int usuarioID);
        bool ExisteSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(int usuarioID);
        //ConsultaAssinarDocumentoProcessoAdmViewModel ConsultaDocumentoAssinaturaJaRealizadaPaginacao(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}