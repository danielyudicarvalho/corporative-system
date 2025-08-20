namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Architecture;
    public interface IVolumeProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        void CirarVolume(UsuarioLogado usuarioLogado);
    }
}
