namespace Repository.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Cadastro;
    using ICadastro;

    public class ValorRepository : RepositorioGenerico<Valor, CadastroContext>, IValorRepository
    {
    }
}
