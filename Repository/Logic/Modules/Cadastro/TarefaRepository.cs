namespace Repository.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Tarefa;
    using Architecture;
    using Context;
    using ICadastro;
    public class TarefaRepository : RepositorioGenerico<Tarefa,CadastroContext>, ITarefaRepository
    {

    }
}
