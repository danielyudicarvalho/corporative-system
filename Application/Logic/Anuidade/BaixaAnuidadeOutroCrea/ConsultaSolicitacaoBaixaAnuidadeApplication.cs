using System.Linq;
using Application.Architecture;
using Application.Interfaces.Modules.Anuidade.BaixaAnuidadeOutroCrea;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
using Domain.Logic.Entities.Anuidade.Poco;
using Domain.Logic.Interfaces.Repository.Modules.Anuidade.BaixaAnuidadeOutroCrea;
using LinqKit;

namespace Application.Logic.Anuidade.BaixaAnuidadeOutroCrea
{
    public class ConsultaSolicitacaoBaixaAnuidadeApplication : BaseConsultaApplication<SolicitacaoBaixaAnuidade>, IConsultaSolicitacaoBaixaAnuidadeApplication
    {
        private readonly ISolicitacaoBaixaAnuidadeRepository _repository;
        public ConsultaSolicitacaoBaixaAnuidadePoco ConsultaSolicitacaoBaixaAnuidade { get; set; }

        public ConsultaSolicitacaoBaixaAnuidadeApplication(ISolicitacaoBaixaAnuidadeRepository repository)
        {
            _repository = repository;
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
                Entidades = _repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.SolicitacaoBaixaAnuidadeID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            Predicado = PredicateBuilder.New<SolicitacaoBaixaAnuidade>();
            Predicado = c => true;
            ConsultaSolicitacaoBaixaAnuidade = ConsultaSolicitacaoBaixaAnuidade ?? new ConsultaSolicitacaoBaixaAnuidadePoco();

            if (!UsuarioLogado.EhFuncionarioDoCrea)
            {
                ConsultaSolicitacaoBaixaAnuidade.Cpf = UsuarioLogado.CPF;
                Predicado = Predicado.And(s => s.SituacaoValorID != ESituacaoSolicitacaoBaixaAnuidade.EXCLUÍDA);
            }

            var cpf = ConsultaSolicitacaoBaixaAnuidade?.Cpf.RemoveMascara();
            if (!string.IsNullOrEmpty(cpf))
                Predicado = Predicado.And(s => s.ProfissionalSistema.CpfCnpj == cpf);

            if (!string.IsNullOrEmpty(ConsultaSolicitacaoBaixaAnuidade?.Nome))
                Predicado = Predicado.And(s => s.ProfissionalSistema.Nome.Contains(ConsultaSolicitacaoBaixaAnuidade.Nome));

            if (ConsultaSolicitacaoBaixaAnuidade.Ano.HasValue)
                Predicado = Predicado.And(s => s.Anos.Any(a => a.Ano == ConsultaSolicitacaoBaixaAnuidade.Ano.Value));

            var protocolo = ConsultaSolicitacaoBaixaAnuidade?.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(protocolo))
                Predicado = Predicado.And(s => s.Protocolo.NumeroProtocolo == protocolo);

            if (ConsultaSolicitacaoBaixaAnuidade.SituacaoValorID.HasValue)
                Predicado = Predicado.And(s => s.SituacaoValorID == ConsultaSolicitacaoBaixaAnuidade.SituacaoValorID);

            if (ConsultaSolicitacaoBaixaAnuidade.SituacaoAprovacaoValorID.HasValue)
                Predicado = Predicado.And(s => s.Parcelas.Any(p => p.SituacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeParcela.ATIVA && p.SituacaoAprovacaoValorID == ConsultaSolicitacaoBaixaAnuidade.SituacaoAprovacaoValorID));
        }

        protected override int ContarPaginacao()
        {
            return _repository.ContarUtilizandoPredicado(Predicado);
        }
    }
}