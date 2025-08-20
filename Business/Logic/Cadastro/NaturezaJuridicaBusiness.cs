namespace Business.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class NaturezaJuridicaBusiness : BaseBusiness<NaturezaJuridica>
    {
        private readonly INaturezaJuridicaRepository repository;

        public NaturezaJuridicaBusiness()
        {
            repository = new NaturezaJuridicaRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public NaturezaJuridica Obter(int id)
        {
            return repository.Obter(x => x.NaturezaJuridicaID == id);
        }

        public IQueryable<NaturezaJuridica> ObterPorgrupoNaturezaJuridicaID(int grupoNaturezaJuridicaID)
        {
            return repository.ObterSomente(x => x.GrupoNaturezaValorID == grupoNaturezaJuridicaID);
        }

        public IEnumerable<QualificacaoPJ> ObterQualificacaoPorNaturezaJuridica(int naturezaJuridicaID)
        {
            var obj = Obter(naturezaJuridicaID);
            return obj.Qualificacoes.Where(x => x.Nome != null).Select(x => x);
        }
    }
}