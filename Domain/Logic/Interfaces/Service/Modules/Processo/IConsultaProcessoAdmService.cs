namespace Domain.Logic.Interfaces.Service.Modules.Processo
{
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Architecture;
    public interface IConsultaProcessoAdmService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo ObterPorNumeroDeProtocoloParaVincularAoProcessoDeAutoDeInfracao(string numeroProtocolo,UsuarioLogado usuarioLogado);
    }
}
