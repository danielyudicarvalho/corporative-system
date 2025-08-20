namespace Application.Logic.Diaria.PrestacaoConta
{
    using Application.ViewModel.Diaria.Manutencao;
    using Application.ViewModel.Diaria.Manutencao.Solicitacao;
    using System.Linq;
    using global::AutoMapper;
    using Architecture;
    using System.Collections.Generic;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using LinqKit;
    using Application.Interfaces.Modules.Diaria.PrestacaoConta;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    public class ConsultaBeneficiarioSolicitacaoDiariaAguardandoPrestarContasApplication : BasePaginacaoPredicadoApplication<ConsultaDiariaSolicitacaoViewModel, DiariaSolicitacao>, IConsultaBeneficiarioSolicitacaoDiariaAguardandoPrestarContasApplication
    {
        private readonly IDiariaSolicitacaoRepository repository;

        public ConsultaBeneficiarioSolicitacaoDiariaAguardandoPrestarContasApplication(IDiariaSolicitacaoRepository repository)
        {
            this.repository = repository;
        }
        public new ConsultaDiariaSolicitacaoViewModel ConsultarPaginacao(ConsultaDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Solicitacoes = Mapper.Map<List<ResultadoConsultaDiariaSolicitacaoViewModel>>(
                repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DiariaSolicitacaoID,
                    viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(ds => ds.Protocolo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo));

            Predicado = Predicado.And(ds => ds.PessoaFisicaID == usuarioLogado.PessoaID);

            Predicado = Predicado.And(ds =>
                new[]
                {
                    ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS,
                    ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA,
                    ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES
                }.Contains(ds.SituacaoValorID));

            if (viewModel.TipoParticipacaoValorID.HasValue)
                Predicado = Predicado.And(ds => ds.TipoParticipacaoValorID == viewModel.TipoParticipacaoValorID);
        }
    }
}
