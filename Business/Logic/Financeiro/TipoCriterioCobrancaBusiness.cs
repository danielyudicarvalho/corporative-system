using Business.Architecture;
using Domain.Logic.Entities.Financeiro;
using Repository.Logic.Modules.Financeiro;
using Repository.Logic.Modules.IFinanceiro;
using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Logic.Entities;

namespace Business.Logic.Financeiro
{
    public class TipoCriterioCobrancaBusiness : BaseBusiness<TipoCriterioCobranca>
    {
        private readonly ITipoCriterioCobrancaRepository repository;

        public TipoCriterioCobrancaBusiness()
        {
            repository = new TipoCriterioCobrancaRepository();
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

        public TipoCriterioCobranca Obter(int id)
        {
            return repository.Obter(x => x.TipoCriterioCobrancaID == id);
        }

        public IEnumerable<Select2> Select2QueryTaxas(Select2Query query)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            if (!string.IsNullOrWhiteSpace(query?.q))
                retorno = repository.ObterSomente(s => s.Descricao.ToLower().Contains(query.q.ToLower())).AsEnumerable().Select(s => new Select2 { id = s.TipoCriterioCobrancaID, text = s.Descricao }).Distinct();

            return retorno;
        }
    }
}
