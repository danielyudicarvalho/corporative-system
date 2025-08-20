namespace Domain.Logic.Services.Processo.Administrativo
{
    using System.Linq;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    public class VolumeProcessoAdministrativoService : BaseService<ProcessoAdministrativo>, IVolumeProcessoAdministrativoService
    {
        private readonly IProcessoAdministrativoRepository repository;

        public VolumeProcessoAdministrativoService(IProcessoAdministrativoRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public void CirarVolume(UsuarioLogado usuarioLogado)
        {
            var qtd = new ProcessoAdministrativo().QuantidadeDeDocumentosPorVolume;

            var processos = repository.ObterProcessosSemVolumePorQuantidadeMinimaDeDocumentosAtivos(qtd);

            if(!processos.Any()) return;

            foreach (var processo in processos)
            {
                processo.GerarVolumes(usuarioLogado.UsuarioID);

                if (!processo.EhValido) return;
            }

            repository.AtualizarTodos(processos.ToList());
        }
    }
}
