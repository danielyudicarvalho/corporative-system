namespace Repository.Logic.Modules.ICadastro
{
    using Domain.Logic.Interfaces.Repository.Architecture;
    using Domain.Logic.Entities.Cadastro;
    using System.Linq;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;

    public interface IProfissionalTituloRepository : IBaseRepositorio<ProfissionalTitulo>
    {
        IQueryable<TituloProfissional> ObterTitulosCurriculosValidos(int municipioID);
    }
}
