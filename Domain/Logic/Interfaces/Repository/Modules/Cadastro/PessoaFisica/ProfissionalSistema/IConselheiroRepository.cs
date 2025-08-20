namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Entities.Cadastro.PF.Profissional;
    using System.Linq;

    public interface IConselheiroRepository : IBaseRepositorio<ProfissionalSistemaConselheiro>
    {
        IQueryable<ProfissionalSistemaConselheiro> ObterConselheirosParaConvocacao(int areaID);
        IQueryable<ProfissionalSistemaConselheiro> ObterSuplentesDosLicenciados(int areaID);
        IQueryable<ProfissionalSistemaConselheiro> ObterCoordenadoresDeCamara();
        IQueryable<ProfissionalSistemaConselheiro> ObterConselheirosQuePossuemRelatosParaValidacao();
    }
}