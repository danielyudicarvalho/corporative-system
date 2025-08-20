namespace Business.Logic.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.PJ;
    using LinqKit;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Linq;
    using System.Linq.Expressions;

    public class ConsultaPessoaJuridicaBusiness : BaseBusiness<PessoaJuridica>
    {
        private readonly IPessoaJuridicaRepository _repository;
        private Expression<Func<PessoaJuridica, bool>> _predicado;
        public IQueryable<PessoaJuridica> Pessoas { get; set; }

        public ConsultaPessoaJuridicaBusiness()
        {
            _repository = new PessoaJuridicaRepository();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA) : 0);

            if ((QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA) > 0) QtdPaginas++;

            if (QtdtItens <= 0) return;

            var inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
            Pessoas = _repository.ObterUtlilizandoPredicadoPaginandoCrescente(_predicado, r => r.Nome, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            _predicado = PredicateBuilder.New<PessoaJuridica>();
            _predicado = c => true;

            Entidade.CpfCnpj = Funcoes.RemoveMascara(Entidade.CpfCnpj);
            if (!string.IsNullOrEmpty(Entidade.CpfCnpj))
                _predicado = _predicado.And(e => e.CpfCnpj == Entidade.CpfCnpj);

            if (!string.IsNullOrEmpty(Entidade.Nome))
                _predicado = _predicado.And(e => e.Nome.Contains(Entidade.Nome));

            if (!string.IsNullOrEmpty(Entidade.RazaoSocial))
                _predicado = _predicado.And(e => e.RazaoSocial.Contains(Entidade.RazaoSocial));

            if (!string.IsNullOrEmpty(Entidade.Email))
                _predicado = _predicado.And(e => e.Email.Contains(Entidade.Email));

            if (!string.IsNullOrEmpty(Entidade.InscricaoEstadual))
                _predicado = _predicado.And(e => e.InscricaoEstadual == Entidade.InscricaoEstadual);

            if (!string.IsNullOrEmpty(Entidade.InscricaoMunicipal))
                _predicado = _predicado.And(e => e.InscricaoMunicipal == Entidade.InscricaoMunicipal);

            if (Entidade.TipoEmpresaValorID != 0)
                _predicado = _predicado.And(e => e.TipoEmpresaValorID == Entidade.TipoEmpresaValorID);

            if (Entidade.SituacaoValorID != 0)
                _predicado = _predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);
        }

        protected override int ContarPaginacao()
        {
            return _repository.ContarUtilizandoPredicado(_predicado);
        }
    }
}
