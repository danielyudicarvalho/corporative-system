using Application.ViewModel.Diaria.Manutencao;
using Application.ViewModel.Diaria.Manutencao.Solicitacao;

namespace Application.Logic.Diaria.DevolucaoValor
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.DevolucaoValor;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;

    public class ConsultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApplication : BasePaginacaoPredicadoApplication<ConsultaDiariaSolicitacaoViewModel, DiariaSolicitacao>, IConsultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApplication
    {
        private readonly IDiariaSolicitacaoRepository _repository;

        public ConsultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApplication(IDiariaSolicitacaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDiariaSolicitacaoViewModel ConsultarPaginacao(ConsultaDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Solicitacoes = Mapper.Map<List<ResultadoConsultaDiariaSolicitacaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DiariaSolicitacaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(ds => ds.PessoaFisicaID == usuarioLogado.PessoaID && new[] { ESituacaoDiariaDevolucaoValor.PENDENTE, ESituacaoDiariaDevolucaoValor.REJEITADA }.Contains(ds.DevolucaoValorValida.SituacaoValorID));

            if (viewModel == null) return;

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(ds => ds.Protocolo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo));

            if (viewModel.TipoParticipacaoValorID.HasValue)
                Predicado = Predicado.And(ds => ds.TipoParticipacaoValorID == viewModel.TipoParticipacaoValorID);
        }
    }
}