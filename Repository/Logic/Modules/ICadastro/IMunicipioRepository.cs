namespace Repository.Logic.Modules.ICadastro
{
    using System.Linq;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Architecture;
    public interface IMunicipioRepository : IBaseRepositorio<Municipio>
    {
        Municipio ObterPorUFNomeMunicipioCorreio(string uf, string nomeMunicipio);
        IQueryable<Municipio> ObterMunicipiosComCurriculos();
    }
}
