namespace Application.Logic.Reuniao.Votacao
{

    using Application.Architecture;
    using Application.Interfaces.Modules.Reuniao.Votacao;
    using Application.ViewModel.Reuniao.Votacao.ConsultaItemVotacao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Votacao;
    using global::AutoMapper;
    using LinqKit;
    using System.Collections.Generic;

    public class ConsultaReuniaoVotacaoItemApplication : BasePaginacaoPredicadoApplication<ConsultaItemVotacaoViewModel, ReuniaoVotacaoItem>, IConsultaReuniaoVotacaoItemApplication
    {

        private readonly IReuniaoVotacaoItemRepository repository;

        public ConsultaReuniaoVotacaoItemApplication(IReuniaoVotacaoItemRepository repository)
        {
            this.repository = repository;
        }


        public new ConsultaItemVotacaoViewModel ConsultarPaginacao(ConsultaItemVotacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Itens = Mapper.Map<List<ResultadoConsultaItemVotacaoViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ReuniaoVotacaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }


        protected override void PrepararParametrosDaConsulta(ConsultaItemVotacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            Predicado = Predicado.And(ap =>  ap.Item.Reuniao.Codigo == viewModel.Codigo && ap.ReuniaoVotacaoID == viewModel.ReuniaoVotacaoID && ap.SituacaoValorID == ESituacaoReuniaoVotacaoItem.ATIVO);
        }
    }
}
