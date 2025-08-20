namespace Business.Logic.Atendimento.PessoaJuridica
{
    using System.Collections.Generic;
    using Repository.Logic.Modules.Atendimento;
    using Architecture;
    using Repository.Logic.Modules.IAtendimento;
    using System.Linq.Expressions;
    using Domain.Logic.Entities.Atendimento;
    using System;
    using System.Linq;
    using Domain.Logic.ConstantTypes;
    using Commons.Util;
    using LinqKit;
    using Domain.Logic.Entities.Poco.Atendimento;

    public class ConsultaSolicitacaoPessoaJuridicaBusiness : BaseBusiness<Solicitacao>
    {
        private ISolicitacaoRepository _repository;
        private ISolicitacaoRepository repository => _repository ?? (_repository = new SolicitacaoRepository());

        private Expression<Func<Solicitacao, bool>> predicado;
        public IQueryable<Solicitacao> Solicitacoes { get; set; }
        public ConsultaSolicitacao ConsultaSolicitacao { get; set; }

        public ConsultaSolicitacaoPessoaJuridicaBusiness()
        {
            Solicitacoes = new List<Solicitacao>().AsQueryable();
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
                Solicitacoes = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => r.SolicitacaoID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Solicitacao>();
            predicado = c => true;
            if (!UsuarioLogado.EhFuncionarioDoCrea)
                predicado = predicado.And(e => e.PessoaID == UsuarioLogado.PessoaJuridicaID);

            ConsultaSolicitacao.Cnpj = ConsultaSolicitacao.Cnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(ConsultaSolicitacao.Cnpj))
                predicado = predicado.And(e => e.Pessoa.CpfCnpj == ConsultaSolicitacao.Cnpj);

            if (!string.IsNullOrEmpty(ConsultaSolicitacao.NomePessoaJuridica))
                predicado = predicado.And(e => e.Pessoa.Nome.Contains(ConsultaSolicitacao.NomePessoaJuridica));

            if (!string.IsNullOrEmpty(ConsultaSolicitacao.NomeResponsavel))
                predicado = predicado.And(e => e.UsuarioCadastro.PessoaFisica.Nome.Contains(ConsultaSolicitacao.NomeResponsavel));

            if (!string.IsNullOrEmpty(ConsultaSolicitacao.NumeroProtocolo))
            {
                ConsultaSolicitacao.NumeroProtocolo = ConsultaSolicitacao.NumeroProtocolo.RemoveMascara();
                predicado = predicado.And(e => e.Protocolo.NumeroProtocolo.Contains(ConsultaSolicitacao.NumeroProtocolo));
            }

            if (ConsultaSolicitacao.ServicoID.HasValue)
                predicado = predicado.And(e => e.ServicoID == ConsultaSolicitacao.ServicoID);

            if (ConsultaSolicitacao.DataInicial.HasValue && ConsultaSolicitacao.DataInicial.Value != DateTime.MinValue)
                predicado = predicado.And(e => e.DataCadastro >= ConsultaSolicitacao.DataInicial);

            if (ConsultaSolicitacao.DataFinal.HasValue && ConsultaSolicitacao.DataFinal.Value != DateTime.MinValue)
            {
                DateTime data = ConsultaSolicitacao.DataFinal.Value.AddDays(1);
                predicado = predicado.And(e => e.DataCadastro < data);
            }

            if (ConsultaSolicitacao.SituacaoValorID.HasValue)
                predicado = predicado.And(e => e.SituacaoValorID == (ESituacaoSolicitacao)ConsultaSolicitacao.SituacaoValorID);

            if (ConsultaSolicitacao.PessoaID.HasValue)
                predicado = predicado.And(e => e.PessoaID == ConsultaSolicitacao.PessoaID);

            predicado = predicado.And(e => e.Pessoa is Domain.Logic.Entities.Cadastro.PJ.PessoaJuridica);
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
