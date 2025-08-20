namespace Business.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using Commons.Util;
    using Domain.Logic.Entities;
    using System.Linq.Expressions;
    using Domain.Logic.ConstantTypes;
    using LinqKit;

    public class CursoBusiness : BaseBusiness<Curso>
    {
        private readonly ICursoRepository repository;

        private Expression<Func<Curso, bool>> predicado;
        public IQueryable<Curso> Cursos { get; set; }

        public CursoBusiness()
        {
            repository = new CursoRepository();
        }

        public IQueryable<Curso> ObterTodos()
        {
            return repository.ObterTodos();
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA : 0;

            if (QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA > 0)
                QtdPaginas++;
            if (QtdtItens > 0)
            {
                int inicioPesquisa = PaginaAtual > 0 ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                Cursos = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Nome, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        public Curso Obter(int id)
        {
            return repository.Obter(x => x.CursoID == id);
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
            predicado = PredicateBuilder.New<Curso>();
            predicado = c => true;

            if (!string.IsNullOrWhiteSpace(Entidade?.Nome))
                predicado = predicado.And(e => e.Nome.Contains(Entidade.Nome));

            if (Entidade?.RegistroNacional != null && Entidade.RegistroNacional != 0)
                predicado = predicado.And(e => e.RegistroNacional == Entidade.RegistroNacional);
        }

        public IEnumerable<Select2> Select2QueryCurso(Select2Query param)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            param.q = param.q.RemoveMascara().RemoveAcentos();
            if (!string.IsNullOrWhiteSpace(param.q))
            {
                int instituicaoCampusID;
                if (string.IsNullOrWhiteSpace(param.campoFiltro))
                    retorno = repository.ObterSomente(x => x.Nome.ToLower().Contains(param.q.ToLower())).OrderBy(x => x.Nome).AsEnumerable().Select(x => new Select2 { id = x.CursoID.ToString(), text = x.Nome });
                else if (int.TryParse(param.campoFiltro, out instituicaoCampusID))
                    retorno = repository.ObterSomente(x => x.Instituicoes.Any(i => i.InstituicaoCampusID == instituicaoCampusID) && x.Nome.ToLower().Contains(param.q.ToLower())).OrderBy(x => x.Nome).AsEnumerable().Select(x => new Select2 { id = x.CursoID.ToString(), text = x.Nome });
            }

            return retorno;
        }

        public IEnumerable<Select2> Select2QueryCursoInstituicaoCampus(int instituicaoCampusID, string nomeCurso)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();

            if (!string.IsNullOrEmpty(nomeCurso) && instituicaoCampusID != 0)
                retorno = repository.ObterSomente(x => x.Instituicoes.Any(i => i.InstituicaoCampusID == instituicaoCampusID) && x.Nome.Contains(nomeCurso.ToLower())).OrderBy(x => x.Nome).AsEnumerable().Select(x => new Select2 { id = x.CursoID.ToString(), text = x.Nome });

            return retorno;
        }
    }
}
