namespace Business.Logic.Financeiro
{
    using Architecture;
    using Domain.Logic.Entities.Financeiro;
    using Repository.Logic.Modules.Financeiro;
    using Repository.Logic.Modules.IFinanceiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.Entities;
    using Commons.Util;

    public class PlanoContasContabilBusiness : BaseBusiness<PlanoContasContabil>
    {
        private readonly IPlanoContasContabilRepository repository;

        public PlanoContasContabilBusiness()
        {
            repository = new PlanoContasContabilRepository();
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

        public IQueryable<PlanoContasContabil> ObterTodos()
        {
            return repository.ObterTodos();
        }

        public IEnumerable<Select2> Select2QueryPlanoContasContabil(Select2Query query)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            query.q = query.q.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(query?.q))
                retorno = repository.ObterSomente(pc => pc.NomeConta.ToLower().Contains(query.q.ToLower()) || pc.Codigo.Contains(query.q)).AsEnumerable().Select(p => new Select2 { id = p.PlanoContasContabilID, text = $"{p.Codigo} - {p.NomeConta}" });

            return retorno;
        }

        public void Obter(int planoContasContabilID)
        {
            Entidade = repository.Obter(x => x.PlanoContasContabilID == planoContasContabilID);
        }
    }
}
