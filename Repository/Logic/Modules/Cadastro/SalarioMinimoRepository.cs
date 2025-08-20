namespace Repository.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Cadastro;
    using ICadastro;

    public class SalarioMinimoRepository : RepositorioGenerico<SalarioMinimo, CadastroContext>, ISalarioMinimoRepository
    {
    }
}
