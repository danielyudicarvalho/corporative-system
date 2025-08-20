namespace Domain.Logic.Services.Processo.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Processo;

    public class ConsultaProcessoAdmService : BaseService<ProcessoAdministrativo>, IConsultaProcessoAdmService
    {
        private new readonly IProcessoAdministrativoRepository _repository;

        public ConsultaProcessoAdmService(IProcessoAdministrativoRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public ProcessoAdministrativo ObterPorNumeroDeProtocoloParaVincularAoProcessoDeAutoDeInfracao(string numeroProtocolo, UsuarioLogado usuarioLogado)
        {
            var processo = _repository.ObterProcessoPorNumeroDeProtocolo(numeroProtocolo);
            if (processo == null)
            {
                processo = new ProcessoAdministrativo();
                processo.AdicionarQuebraDeRegra("Processo Administrativo não encontrado!");
                return processo;
            }

            processo.VerificaSePodeVincularAUmProcessoDeAutoInfracao(usuarioLogado);
            return processo;
        }
    }
}
