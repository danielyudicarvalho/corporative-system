namespace Business.Logic.Galera
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Galera;
    using LinqKit;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;

    public class RaGaleraBusiness : BaseBusiness<RaGaleraPoco>
    {
        protected readonly IRaGaleraRepository repository;
        private Expression<Func<RaGaleraPoco, bool>> predicado;
        public IQueryable<RaGaleraPoco> Ras { get; set; }

        public RaGaleraBusiness()
        {
            repository = new RaGaleraRepository();
            Ras = new List<RaGaleraPoco>().AsQueryable();
        }

        public RaGaleraPoco Obter(long codigo)
        {
            return repository.Obter(x => x.Codigo == codigo);
        }

        public RaGaleraPoco ObterPorNumero(string numero)
        {
            return repository.Obter(x => x.Numero == numero);
        }

        public IQueryable<RaGaleraPoco> ObterTodos()
        {
            return repository.ObterTodos();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public void ObterTodosFichaVisita(bool filtro = true)
        {
            predicado = PredicateBuilder.New<RaGaleraPoco>();
            predicado = c => true;
            if (filtro)
            {
                if (!string.IsNullOrWhiteSpace(Entidade.Numero))
                    predicado = predicado.And(t => t.Numero.StartsWith(t.Numero));

                if (!string.IsNullOrEmpty(Entidade.CpfCnpjProdutor))
                {
                    Entidade.CpfCnpjProdutor = Entidade.CpfCnpjProdutor.RemoveMascara();
                    predicado = predicado.And(t => t.CpfCnpjProdutor.StartsWith(Entidade.CpfCnpjProdutor));
                }
                if (!string.IsNullOrEmpty(Entidade.Endereco))
                    predicado = predicado.And(t => t.Endereco.ToLower().Contains(Entidade.Endereco.ToLower()));
            }

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > (int)ELimite.MINIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MINIMO_POR_PAGINA) : 0);

            if ((QtdtItens % (int)ELimite.MINIMO_POR_PAGINA) > 0)
                QtdPaginas++;

            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MINIMO_POR_PAGINA : 0;
                Ras = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.NumeroRegistro, inicioPesquisa, (int)ELimite.MINIMO_POR_PAGINA);
            }
        }
    }
}
