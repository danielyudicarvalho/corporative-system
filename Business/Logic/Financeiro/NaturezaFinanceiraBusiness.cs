using Commons.Util;

namespace Business.Logic.Financeiro
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Financeiro;
    using Repository.Logic.Modules.Financeiro;
    using Repository.Logic.Modules.IFinanceiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class NaturezaFinanceiraBusiness : BaseBusiness<NaturezaFinanceira>
    {
        private readonly INaturezaFinanceiraRepository repository;

        public NaturezaFinanceiraBusiness()
        {
            repository = new NaturezaFinanceiraRepository();
        }

        public NaturezaFinanceira Obter(int id)
        {
            Entidade = repository.Obter(x => x.NaturezaFinanceiraID == id);
            return Entidade;
        }

        public override void ConsultarPaginacao()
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

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Select2> Select2QueryNaturezaFinanceira(Select2Query query)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            query.q = query.q.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(query?.q))
                retorno = repository.ObterSomente(nf => nf.Descricao.ToLower().Contains(query.q.ToLower())).AsEnumerable().Select(nf => new Select2 { id = nf.NaturezaFinanceiraID, text = nf.Descricao });

            return retorno;
        }
    }
}
