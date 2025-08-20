namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using Entities.Cadastro;
    using Architecture;

    public interface IPessoaLogEmailRepository : IBaseRepositorio<PessoaLogEmail>
    {
        PessoaLogEmail ObterPorChave(string chave);
    }
}