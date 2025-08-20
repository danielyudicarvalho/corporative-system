namespace Business.Logic.Cadastro.EmpresaSistema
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
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;

    public class ConsultaPublicaEmpresaSistemaBusiness : BaseBusiness<EmpresaSistema>
    {
        private IEmpresaSistemaRepository _repository;
        private IEmpresaSistemaRepository repository { get { return _repository ?? (_repository = new EmpresaSistemaRepository()); } }
        private Expression<Func<EmpresaSistema, bool>> predicado;
        public IQueryable<EmpresaSistema> Empresas { get; set; }

        public ConsultaPublicaEmpresaSistemaBusiness()
        {
            Empresas = new List<EmpresaSistema>().AsQueryable();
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
                Empresas = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Nome, inicioPesquisa, LimitePorPagina);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<EmpresaSistema>();
            predicado = c => true;

            if (!string.IsNullOrEmpty(Entidade.Nome))
                predicado = predicado.And(e => e.Nome.ToLower().Contains(Entidade.Nome.ToLower()));

            if (!string.IsNullOrEmpty(Entidade.CpfCnpj))
            {
                Entidade.CpfCnpj = Entidade.CpfCnpj.RemoveMascara();
                predicado = predicado.And(e => e.CpfCnpj == Entidade.CpfCnpj);
            }

            if (!string.IsNullOrEmpty(Entidade.NumeroRegistro))
                predicado = predicado.And(e => e.NumeroRegistro == Entidade.NumeroRegistro);

            if (!string.IsNullOrEmpty(Entidade.NumeroVisto))
                predicado = predicado.And(e => e.NumeroVisto == Entidade.NumeroRegistro);
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        public void ValidaConsultaPublica(string valorGerado, string valorRecebido)
        {

            ValidarCaptcha(valorGerado, valorRecebido);

            if (string.IsNullOrWhiteSpace(Entidade.NumeroRegistro) && string.IsNullOrWhiteSpace(Entidade.NumeroVisto) &&
                string.IsNullOrWhiteSpace(Entidade.Nome) && string.IsNullOrWhiteSpace(Entidade.CpfCnpj))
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
