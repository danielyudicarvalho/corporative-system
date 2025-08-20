using Business.Architecture;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.ConstantTypes;
using LinqKit;
using Repository.Logic.Modules.Cadastro;
using Repository.Logic.Modules.ICadastro;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace Business.Logic.Cadastro
{
    public class InstituicaoCursoBusiness : BaseBusiness<InstituicaoCurso>
    {
        private readonly IInstituicaoCamposRepository repository;

        private Expression<Func<InstituicaoCurso, bool>> predicado;

        public IQueryable<InstituicaoCurso> InstituicoesCursos { get; set; }

        public InstituicaoCursoBusiness()
        {
            repository = new InstituicaoCursoRepository();
        }

        public override void ConsultarPaginacao()
        {
            //PrepararParametrosDaConsulta();

            //QtdtItens = ContarPaginacao();
            //QtdPaginas = (QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA) : 0);

            //if ((QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA) > 0)
            //    QtdPaginas++;
            //if (QtdtItens > 0)
            //{
            //    int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
            //    Solicitacoes = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => r.SolicitacaoID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            //}

            throw new NotImplementedException();
        }

        public InstituicaoCurso Obter(int id)
        {
            return repository.Obter(x => x.InstituicaoCursoID == id);
        }

        public InstituicaoCurso ObterPorInstituicaoCampusIDECursoID(int instituicaoCampusID, int cursoID)
        {
            return repository.Obter(x => x.InstituicaoCampusID == instituicaoCampusID && x.CursoID == cursoID);
        }

        public IQueryable<InstituicaoCurso> ObterPorInstituicaoCampus(int instituicaoCampusID)
        {
            return repository.ObterSomente(x => x.InstituicaoCampusID == instituicaoCampusID);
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
            predicado = PredicateBuilder.New<InstituicaoCurso>();
            predicado = c => true;

            if (Entidade == null)
                return;

            if (Entidade.InstituicaoCampusID != 0)
                predicado = predicado.And(e => e.InstituicaoCampusID == Entidade.InstituicaoCampusID);

            if (Entidade.CursoID != 0)
                predicado = predicado.And(e => e.CursoID == Entidade.CursoID);            
        }

        public void ConsultarModal()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > (int)ELimite.MINIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MINIMO_POR_PAGINA) : 0);

            if ((QtdtItens % (int)ELimite.MINIMO_POR_PAGINA) > 0)
                QtdPaginas++;
            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MINIMO_POR_PAGINA : 0;
                InstituicoesCursos = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => r.InstituicaoCampusID, inicioPesquisa, (int)ELimite.MINIMO_POR_PAGINA);
            }
        }
    }
}
