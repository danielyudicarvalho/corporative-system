namespace Data.Logic.Modules.Cadastro.Municipio
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio;
    using System.Linq;

    public class MunicipioRepository : BaseRepositorio<Municipio, ECreaContext>, IMunicipioRepository
    {
        public IQueryable<Municipio> ObterPorUnidadeFederativaID(int unidadeFederativaID)
        {
            return ObterSomente(x => x.UnidadeFederativaID == unidadeFederativaID).OrderBy(x => x.Nome);
        }

        public IQueryable<Municipio> ObterPorUF(string uf)
        {
            uf = uf ?? uf.ToUpper();
            return ObterSomente(x => x.UnidadeFederativa.UF == uf).OrderBy(x => x.Nome);
        }

        public IQueryable<Municipio> ObterPorUF(EUF uf)
        {
            return ObterSomente(x => x.UnidadeFederativa.UnidadeFederativaID == (int)uf).OrderBy(x => x.Nome);
        }

        public IQueryable<Municipio> ObterPorAreaPai(int areaPaiID)
        {
            return ObterSomente(x => x.Areas.Any(y => y.AreaPaiID == areaPaiID));
        }

        public Municipio ObterPorCodigoGalera(int id)
        {
            return Obter(x => x.MunicipioIDGalera == id);
        }

        public Municipio ObterPorCodigoIBGE(int codigoIBGE)
        {
            return Obter(x => x.MunicipioIBGE == codigoIBGE);
        }

        public bool PertenceAoMatoGrossoDoSulCodigoIBGE(int codigoIBGE)
        {
            return Existe(x => x.MunicipioIBGE == codigoIBGE && x.UnidadeFederativaID == (int)EUF.MS);
        }

        public bool PertenceAoMatoGrossoDoSul(int id)
        {
            return Existe(x => x.MunicipioID == id && x.UnidadeFederativaID == (int)EUF.MS);
        }

        public IQueryable<Municipio> ObterMunicipiosUtilizadosNaArea()
        {
            return ObterSomente(x => x.Areas.Any());
        }

        public IQueryable<Municipio> ObterMunicipiosOrigemDeslocamentoTerrestre()
        {
            return ObterSomente(m => m.DiariasDeslocamentoTerrestreOrigem.Any()).OrderBy(m => m.Nome);
        }

        public IQueryable<Municipio> ObterMunicipiosDestinoDeslocamentoTerrestre()
        {
            return ObterSomente(m => m.DiariasDeslocamentoTerrestreDestino.Any()).OrderBy(m => m.Nome);
        }

        public object ObterMunicipiosSincronizacaoMobileComIdMaiorQue(int municipioID, int quantidadeMaximaRegistros)
        {
            return ObterSomentePaginando(x => x.MunicipioID > municipioID, x => x.MunicipioID, 0, quantidadeMaximaRegistros);
        }

        public int TotalMunicipiosSincronizacaoMobile()
        {
            return ObterTodos().Count();
        }
    }
}