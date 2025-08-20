using System;
using Business.Architecture;
using Domain.Logic.Entities.Administracao;
using Repository.Logic.Modules.Administracao;
using Repository.Logic.Modules.IAdministracao;
using System.Linq;
using System.Linq.Expressions;
using LinqKit;
using Domain.Logic.ConstantTypes;

namespace Business.Logic.Administracao
{
    public class LogSistemaBusiness : BaseBusiness<LogSistema>
    {
        private readonly ILogSistemaRepository repository;

        private Expression<Func<LogSistema, bool>> predicado;

        public IQueryable<LogSistema> Logs { get; set; }

        public LogSistemaBusiness()
        {
            repository = new LogSistemaRepository();
        }

        public LogSistema Obter(long id)
        {
            return repository.Obter(x => x.LogSistemaID == id);
        }
        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA) : 0);

            if ((QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA) > 0)
                QtdPaginas++;
            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                Logs = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => (int)r.LogSistemaID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<LogSistema>();
            predicado = c => true;
            if (Entidade.DataHora != new DateTime())
            {
                DateTime dataFinal = Entidade.DataHora.AddDays(1);
                predicado = predicado.And(e => e.DataHora >= Entidade.DataHora && e.DataHora < dataFinal);
            }
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

    }
}
