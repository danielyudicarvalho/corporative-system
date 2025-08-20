namespace Business.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Linq;

    public class MunicipioAgrupadorBusiness : BaseBusiness<MunicipioAgrupador>
    {
        protected IMunicipioAgrupadorRepository _repository;
        protected IMunicipioAgrupadorRepository repository => _repository ?? (_repository = new MunicipioAgrupadorRepository());

        protected IProfissionalSistemaRepository _profissionalSistemaRepository;
        protected IProfissionalSistemaRepository profissionalSistemaRepository => _profissionalSistemaRepository ?? (_profissionalSistemaRepository = new ProfissionalSistemaRepository());

        public MunicipioAgrupadorBusiness()
        {
        }

        public IQueryable<MunicipioAgrupador> ObterPorUnidadeFederativaID(int unidadeFederativaID)
        {
            return repository.ObterSomente(x => x.Municipio.UnidadeFederativaID == unidadeFederativaID);
        }

        public IQueryable<MunicipioAgrupador> ObterPorUF(string uf)
        {
            uf = uf ?? uf.ToUpper();
            return repository.ObterSomente(x => x.Municipio.UnidadeFederativa.UF == uf).OrderBy(x => x.Municipio.Nome);
        }

        public IQueryable<MunicipioAgrupador> ObterPorAreaPai(int areaPaiID)
        {
            return repository.ObterSomente(x => x.Municipio.Areas.Any(y => y.AreaPaiID == areaPaiID));
        }

        public IQueryable<MunicipioAgrupador> ObterTodos()
        {
            return repository.ObterTodos().OrderBy(x => x.Municipio.Nome);
        }

        public MunicipioAgrupador Obter(int id)
        {
            return repository.Obter(x => x.MunicipioAgrupadorID == id);
        }

        public MunicipioAgrupador ObterPorCodigoGalera(int id)
        {
            return repository.Obter(x => x.Municipio.MunicipioIDGalera == id);
        }

        public bool PertenceAoMatoGrossoDoSul(int id)
        {
            return repository.Existe(x => x.MunicipioAgrupadorID == id && x.Municipio.UnidadeFederativaID == (int)EUF.MS);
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

        public IQueryable<Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema> ObterTodosLocalVotacao()
        {
            return profissionalSistemaRepository.ObterSomente(ps =>
            //new[] { "03674375117", "02994862140" }.Contains(ps.CpfCnpj)
            ps.SituacaoValorID == ESituacaoPessoa.ATIVO
            && ps.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO
            && ps.Enderecos.Any(e =>
                e.SituacaoValorID == ESituacaoEndereco.ATIVO
                && e.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA
                && e.Municipio.LocaisVotacao.Any())
            ).OrderBy(ps => ps.Nome);
        }
    }
}
