namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Entities.Processo.Administrativo;
    using Entities.Autenticacao;
    using Architecture;

    public interface IImpedimentoProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo InterromperRemoverImpedimento(ProcessoAdministrativo processoAdministrativoTela, UsuarioLogado usuarioLogado);
    }
}