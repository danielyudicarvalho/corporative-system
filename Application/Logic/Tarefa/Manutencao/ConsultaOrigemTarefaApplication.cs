using System.Collections.Generic;
using System.Linq;
using Application.Architecture;
using Application.Interfaces.Modules.Tarefa.Manutencao;
using Application.ViewModel.Tarefa.Manutencao;
using AutoMapper;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Interfaces.Repository.Modules.Tarefa;
using LinqKit;

namespace Application.Logic.Tarefa.Manutencao
{
    public class ConsultaOrigemTarefaApplication : BasePaginacaoPredicadoApplication<ConsultaTarefaViewModel,Domain.Logic.Entities.Tarefa.Tarefa>, IConsultaOrigemTarefaApplication
    {
        private readonly ITarefaRepository repository;

        public ConsultaOrigemTarefaApplication(ITarefaRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaTarefaViewModel ConsultarPaginacao(ConsultaTarefaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Resultado = Mapper.Map<List<ResultadoConsultaTarefaViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.TarefaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaTarefaViewModel viewModel, UsuarioLogado usuarioLogado)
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

            if (viewModel.AreaOrigemID.HasValue)
                Predicado = Predicado.And(e => e.AreaOrigemID== viewModel.AreaOrigemID);

            if(viewModel.AreaDestinoID.HasValue)
                Predicado = Predicado.And(e => e.AreaDestinoID == viewModel.AreaDestinoID);

            if (!viewModel.TarefaID.HasValue && !viewModel.AreaOrigemID.HasValue)
            {
                var areas = usuarioLogado.PessoaAreas.Select(x => x.AreaID);
                Predicado = Predicado.And(e => areas.Contains(e.AreaOrigemID));
            }
        }
    }
}
