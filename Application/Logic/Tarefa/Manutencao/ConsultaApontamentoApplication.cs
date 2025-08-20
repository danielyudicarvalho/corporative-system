namespace Application.Logic.Tarefa.Manutencao
{
    using System.Collections.Generic;
    using System.Linq;
    using Architecture;
    using Application.Interfaces.Modules.Tarefa.Manutencao;
    using Application.ViewModel.Tarefa.Apontamento;
    using global::AutoMapper;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Tarefa;
    using LinqKit;
    using Domain.Logic.Entities.Tarefa;
    public class ConsultaApontamentoApplication : BasePaginacaoPredicadoApplication<PesquisaApontamentoViewModel, Tarefa>, IConsultaApontamentoApplication
    {
        private readonly ITarefaRepository _repository;

        public ConsultaApontamentoApplication(ITarefaRepository repository)
        {
            _repository = repository;
        }

        public new PesquisaApontamentoViewModel ConsultarPaginacao(PesquisaApontamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Apontamentos = Mapper.Map<List<ResultadoPesquisaApontamentoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.TarefaID, viewModel.InicioPesquisa, QuantidadePorPagina).Select(t => t.UltimoApontamento));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(PesquisaApontamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            if (viewModel == null) return;

            Predicado = Predicado.And(e => e.UltimoApontamento.SituacaoValorApontamentoID == ESituacao.PENDENTE);
            Predicado = viewModel.AreaFilhaID.HasValue ? Predicado.And(a => a.UltimoApontamento.AreaID == viewModel.AreaFilhaID) : Predicado.And(a => a.UltimoApontamento.AreaID == viewModel.AreaID);

            if (viewModel.MinhasOcorrencias)
                Predicado = Predicado.And(a => a.UltimoApontamento.UsuarioID == usuarioLogado.UsuarioID);
            else
                Predicado = !viewModel.Atribuida ? Predicado.And(a => !a.UltimoApontamento.UsuarioID.HasValue) : Predicado.And(a => a.UltimoApontamento.UsuarioID.HasValue);

            if (viewModel.TarefaID.HasValue)
                Predicado = Predicado.And(a => a.TarefaID == viewModel.TarefaID);

            if (viewModel.SituacaoValorAcaoID.HasValue)
                Predicado = Predicado.And(a => a.UltimoApontamento.SituacaoValorAcaoID == (ESituacaoAcaoApontamento)viewModel.SituacaoValorAcaoID);

            if (viewModel.DataInicial.HasValue)
                Predicado = Predicado.And(x => x.UltimoApontamento.DataCadastro >= viewModel.DataInicial);

            if (!viewModel.DataFinal.HasValue) return;

            var data = viewModel.DataFinal.Value.AddDays(1);
            Predicado = Predicado.And(x => x.UltimoApontamento.DataCadastro < data);
        }
    }
}