namespace Repository.Logic.Modules.ICadastro
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Interfaces.Repository.Architecture;
    public interface IProfissionalSistemaRepository : IBaseRepositorio<ProfissionalSistema>
    {
        ProfissionalSistema ObterCoordenadorOuCoordenadorAdjuntoEmExercicio(int areaID);
        long ObterNovoNumeroRegistro();
        long ObterNovoNumeroVisto();
        bool InserirProfissional(ProfissionalSistema profissional);
    }
}