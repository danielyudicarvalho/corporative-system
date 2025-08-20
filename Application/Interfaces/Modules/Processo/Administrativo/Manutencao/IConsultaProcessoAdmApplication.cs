namespace Application.Interfaces.Modules.Processo.Administrativo.Manutencao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using ViewModel.Processo.Administrativo.Visualizar;

    public interface IConsultaProcessoAdmApplication : IBaseApplication<ProcessoAdministrativo>
    {
        VisualizarProcessoAdministrativoViewModel ObterPorNumeroDeProtocoloParaVincularAoProcessoDeAutoDeInfracao(string numeroProtocolo, UsuarioLogado usuarioLogado);
    }
}