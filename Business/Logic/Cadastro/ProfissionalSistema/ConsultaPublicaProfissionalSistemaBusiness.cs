namespace Business.Logic.Cadastro.ProfissionalSistema
{
    using System.Linq.Expressions;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Linq;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using LinqKit;
    using System.Collections.Generic;

    public class ConsultaPublicaProfissionalSistemaBusiness : BaseBusiness<Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema>
    {
        private IProfissionalSistemaRepository _repository;
        private IProfissionalSistemaRepository repository { get { return _repository ?? (_repository = new ProfissionalSistemaRepository()); } }
        private Expression<Func<Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema, bool>> predicado;
        public IQueryable<Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema> Profissionais { get; set; }

        public ConsultaPublicaProfissionalSistemaBusiness()
        {
            Profissionais = new List<Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema>().AsQueryable();
        }

        public override void ConsultarPaginacao()
        {
            LimitePorPagina = (int)ELimite.MAXIMO_POR_PAGINA;
            PrepararParametrosDaConsulta();
            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > LimitePorPagina ? (QtdtItens / LimitePorPagina) : 0);

            if ((QtdtItens % LimitePorPagina) > 0)
                QtdPaginas++;

            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * LimitePorPagina : 0;
                Profissionais = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Nome, inicioPesquisa, LimitePorPagina);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema>();
            predicado = c => true;

            if (!string.IsNullOrEmpty(Entidade.Nome))
                predicado = predicado.And(e => e.Nome.ToLower().Contains(Entidade.Nome.ToLower()));

            if (!string.IsNullOrEmpty(Entidade.NumeroRegistro))
                predicado = predicado.And(e => e.NumeroRegistro == Entidade.NumeroRegistro);

            if (!string.IsNullOrEmpty(Entidade.NumeroVisto))
                predicado = predicado.And(e => e.NumeroVisto == Entidade.NumeroRegistro);

            if (!string.IsNullOrEmpty(Entidade.RegistroNacionalProfissional))
                predicado = predicado.And(e => e.RegistroNacionalProfissional == Entidade.RegistroNacionalProfissional);
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        public void ValidaConsultaPublica(string valorGerado, string valorRecebido)
        {
            ValidarCaptcha(valorGerado, valorRecebido);

            if (string.IsNullOrWhiteSpace(Entidade.NumeroRegistro) && string.IsNullOrWhiteSpace(Entidade.NumeroVisto) &&
                string.IsNullOrWhiteSpace(Entidade.Nome) &&
                string.IsNullOrWhiteSpace(Entidade.RegistroNacionalProfissional))
            {
                AdicionarMensagem("Informe ao menos um campo para pesquisar!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else
                ConsultarPaginacao();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
