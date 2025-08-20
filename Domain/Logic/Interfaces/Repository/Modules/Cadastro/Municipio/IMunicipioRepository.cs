namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Cadastro;
    using System.Linq;

    public interface IMunicipioRepository : IBaseRepositorio<Municipio>
    {
        IQueryable<Municipio> ObterPorUnidadeFederativaID(int unidadeFederativaID);
        IQueryable<Municipio> ObterPorUF(string uf);
        IQueryable<Municipio> ObterPorUF(EUF uf);
        IQueryable<Municipio> ObterPorAreaPai(int areaPaiID);
        Municipio ObterPorCodigoGalera(int id);
        Municipio ObterPorCodigoIBGE(int codigoIBGE);
        bool PertenceAoMatoGrossoDoSulCodigoIBGE(int codigoIBGE);
        bool PertenceAoMatoGrossoDoSul(int id);
        IQueryable<Municipio> ObterMunicipiosUtilizadosNaArea();
        IQueryable<Municipio> ObterMunicipiosOrigemDeslocamentoTerrestre();
        IQueryable<Municipio> ObterMunicipiosDestinoDeslocamentoTerrestre();
        object ObterMunicipiosSincronizacaoMobileComIdMaiorQue(int municipioID, int quantidadeMaximaRegistros);
        int TotalMunicipiosSincronizacaoMobile();
    }
}