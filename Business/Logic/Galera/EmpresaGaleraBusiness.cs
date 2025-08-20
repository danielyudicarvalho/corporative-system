namespace Business.Logic.Galera
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using LinqKit;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;

    public class EmpresaGaleraBusiness : BaseBusiness<EmpresaSistemaLegado>, IDisposable
    {
        protected readonly IEmpresaGaleraRepository repository;
        private Expression<Func<EmpresaSistemaLegado, bool>> predicado;
        public int QtdPesquisaSelect2Query { get; set; }

        public EmpresaGaleraBusiness()
        {
            repository = new EmpresaGaleraRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        public EmpresaSistemaLegado Obter(int id)
        {
            return repository.Obter(x => x.EmpresaPocoID == id && x.SituacaoPocoID == 1);
        }

        public bool Existe(string cnpj)
        {
            return repository.Existe(es => es.CNPJ == cnpj && es.SituacaoPocoID == 1);
        }

        public List<EmpresaSistemaLegado> ObterTodos(string filtro = null)
        {
            List<EmpresaSistemaLegado> lista = new List<EmpresaSistemaLegado>();
            if (!string.IsNullOrWhiteSpace(filtro) && filtro.Length >= QtdPesquisaSelect2Query)
            {
                predicado = PredicateBuilder.New<EmpresaSistemaLegado>();
                predicado = c => true;
                predicado = predicado.And(p => !string.IsNullOrEmpty(p.CNPJ)
                && (p.CNPJ.Contains(filtro) || p.RazaoSocial.ToLower().Contains(filtro.ToLower()) || p.NumeroRegistro.Contains(filtro) || p.NumeroVisto.Contains(filtro)));
                lista = repository.ObterSomenteComPredicado(predicado).ToList();
                if (lista == null)
                    lista = new List<EmpresaSistemaLegado>();
            }
            return lista;
        }

        public EmpresaSistemaLegado ObterPorCnpj(string cnpj)
        {
            return repository.ObterSomente(ps => ps.CNPJ == cnpj && ps.SituacaoPocoID == 1).FirstOrDefault();
        }

        public EmpresaSistemaLegado ObterPorCnpjIndependenteDeSituacao(string cnpj)
        {
            return repository.ObterSomente(ps => ps.CNPJ == cnpj).FirstOrDefault();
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

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
