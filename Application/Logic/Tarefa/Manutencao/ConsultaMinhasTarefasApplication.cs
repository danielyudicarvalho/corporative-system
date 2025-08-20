namespace Application.Logic.Tarefa.Manutencao
{
    using Architecture;
    using Application.Interfaces.Modules.Tarefa.Manutencao;
    using Application.ViewModel.Tarefa;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Tarefa;
    using System.Collections.Generic;
    using Application.ViewModel.Tarefa.Manutencao;
    using global::AutoMapper;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Interfaces.Repository.Modules.Tarefa;
    using LinqKit;

    public class ConsultaMinhasTarefasApplication : BasePaginacaoPredicadoApplication<PesquisaTarefaViewModel, Tarefa>, IConsultaMinhasTarefasApplication
    {
        private readonly ITarefaRepository repository;

        public ConsultaMinhasTarefasApplication(ITarefaRepository repository)
        {
            this.repository = repository;
        }

        public new PesquisaTarefaViewModel ConsultarPaginacao(PesquisaTarefaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Tarefas = Mapper.Map<List<ResultadoConsultaTarefaViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.TarefaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }


        protected override void PrepararParametrosDaConsulta(PesquisaTarefaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.DataInicial.HasValue)
                Predicado = Predicado.And(e => e.DataAbertura >= viewModel.DataInicial);

            if (viewModel.DataFinal.HasValue)
            {
                var data = viewModel.DataFinal.Value.AddDays(1);
                Predicado = Predicado.And(e => e.DataAbertura < data);
            }

            if (viewModel.TarefaID.HasValue)
                Predicado = Predicado.And(e => e.TarefaID == viewModel.TarefaID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(e => e.SituacaoValorID == (ESituacaoTarefa)viewModel.SituacaoValorID);

            if (!string.IsNullOrEmpty(viewModel.Descricao))
                Predicado = Predicado.And(e => e.Descricao.Contains(viewModel.Descricao));

            Predicado = Predicado.And(e => e.UsuarioCadastroID == usuarioLogado.UsuarioID);
        }
    }
}
