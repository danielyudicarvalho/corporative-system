namespace Domain.Logic.Interfaces.Repository.Modules.Tarefa
{
    using Architecture;
    using Entities.Tarefa;
    public interface ITarefaRepository : IBaseRepositorio<Tarefa>
    {
        Tarefa ObterPorTarefaID(int tarefaID);
        int QuantidadeSolicitacaoConcluidaUsuario(int usuarioID);
        int QuantidadeOcorrenciaPendenteArea(int usuarioID);
        int QuantidadeOcorrenciaPendenteUsuario(int usuarioID);
    }
}
