namespace Business.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Linq;

    public class MunicipioBusiness : BaseBusiness<Municipio>
    {
        protected readonly IMunicipioRepository repository;

        public MunicipioBusiness()
        {
            repository = new MunicipioRepository();
        }

        public IQueryable<Municipio> ObterPorUnidadeFederativaID(int unidadeFederativaID)
        {
            return repository.ObterSomente(x => x.UnidadeFederativaID == unidadeFederativaID).OrderBy(x => x.Nome);
        }

        public IQueryable<Municipio> ObterPorUF(string uf)
        {
            uf = uf ?? uf.ToUpper();
            return repository.ObterSomente(x => x.UnidadeFederativa.UF == uf).OrderBy(x => x.Nome);
        }

        public Municipio ObterPorUFNomeMunicipioCorreio(string uf, string nomeMunicipio)
        {
            return repository.ObterPorUFNomeMunicipioCorreio(uf, nomeMunicipio);
        }

        public IQueryable<Municipio> ObterPorAreaPai(int areaPaiID)
        {
            return repository.ObterSomente(x => x.Areas.Any(y => y.AreaPaiID == areaPaiID && y.SituacaoValorID == Domain.Logic.ConstantTypes.ESituacaoArea.ATIVA));
        }

        public Municipio Obter(int id)
        {
            return repository.Obter(x => x.MunicipioID == id);
        }

        public Municipio ObterPorCodigoGalera(int id)
        {
            return repository.Obter(x => x.MunicipioIDGalera == id);
        }

        public bool PertenceAoMatoGrossoDoSul(int id)
        {
            return repository.Existe(x => x.MunicipioID == id && x.UnidadeFederativaID == (int)EUF.MS);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public IQueryable<Municipio> ObterMunicipiosCurriculosValidos()
        {
            return repository.ObterMunicipiosComCurriculos();
        }
    }
}