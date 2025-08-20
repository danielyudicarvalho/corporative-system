using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Business.Architecture;
using Domain.Logic.Entities.Administracao;
using LinqKit;
using Repository.Logic.Modules.Administracao;
using Domain.Logic.ConstantTypes;
using Repository.Logic.Modules.IAdministracao;

namespace Business.Logic.Administracao
{
    public class AuditoriaBusiness : BaseBusiness<Auditoria>
    {
        private readonly IAuditoriaRepository repository;

        private Expression<Func<Auditoria, bool>> predicado;
       
        public IQueryable<Auditoria> Auditorias { get; set; }


        public AuditoriaBusiness()
        {
            repository = new AuditoriaRepository();
        }

        public List<string> ObterTabelas()
        {
            var lista = repository.ObterTodos().GroupBy(u=>u.Tabela).Select(x => x.Key).ToList();
            lista.Sort();

            return lista;
        }

        public Auditoria Obter(long id)
        {
            return repository.Obter(x => x.AuditoriaID == id);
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
                Auditorias = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => 1, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Auditoria>();
            predicado = c => true;
            DateTime data;

            if (Entidade.DataFinal != null && DateTime.TryParse(Entidade.DataFinal.ToString(), out data) && DateTime.TryParse(Entidade.Data.ToString(), out data))
            {
                DateTime dataFinal = Entidade.DataFinal.Value.AddDays(1);
                predicado = predicado.And(e => e.Data >= Entidade.Data && e.Data < dataFinal);
            }

            if (!string.IsNullOrEmpty(Entidade.Tabela))
                predicado = predicado.And(e => e.Tabela.Equals(Entidade.Tabela));

            if (Entidade.UsuarioID != 0)
                predicado = predicado.And(e => e.UsuarioID == Entidade.UsuarioID);

            if (!string.IsNullOrEmpty(Entidade.NovoValor))
                predicado = predicado.And(e => e.NovoValor.Contains(Entidade.NovoValor));

            if (!string.IsNullOrEmpty(Entidade.Ip))
                predicado = predicado.And(e => e.Ip.Equals(Entidade.Ip.Trim()));
            
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
