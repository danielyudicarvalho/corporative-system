using System.Collections.Generic;
using System.Data.Entity;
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
    public class ConsultaDestinoTarefaApplication : BasePaginacaoPredicadoApplication<ConsultaDestinoTarefaViewModel, Domain.Logic.Entities.Tarefa.Tarefa>, IConsultaDestinoTarefaApplication
    {
        private readonly ITarefaRepository _repository;

        public ConsultaDestinoTarefaApplication(ITarefaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDestinoTarefaViewModel ConsultarPaginacao(ConsultaDestinoTarefaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Tarefas = Mapper.Map<List<ResultadoConsultaTarefaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.TarefaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDestinoTarefaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            var areaID = viewModel.AreaFilhaDestinoID ?? viewModel.AreaDestinoID;
            if (usuarioLogado.PessoaAreas.Count == 1)
            {
                areaID = usuarioLogado.PessoaAreas.First().AreaID;
                Predicado = Predicado.And(x => x.AreaDestinoID == areaID);
            }
            else if (areaID.HasValue && usuarioLogado.PessoaAreas.Any(p => p.AreaID == areaID || p.Area.AreasFilhas.Any(a => a.AreaID == areaID)))
                Predicado = Predicado.And(x => x.AreaDestinoID == areaID);

            if (viewModel.TarefaID.HasValue)
            {
                var areas = usuarioLogado.PessoaAreas.Select(x => x.AreaID).ToList();
                Predicado = Predicado.And(x => x.TarefaID == viewModel.TarefaID && (areas.Any(a => a == x.AreaDestinoID) || x.Apontamentos.Any(ap => areas.Any(a => a == ap.AreaID))));
            }

            if (!string.IsNullOrEmpty(viewModel.Descricao))
                Predicado = Predicado.And(x => x.Descricao.Contains(viewModel.Descricao));

            if (viewModel.AreaOrigemID.HasValue)
                Predicado = Predicado.And(x => x.AreaOrigemID == viewModel.AreaOrigemID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == (ESituacaoTarefa)viewModel.SituacaoValorID);

            if (viewModel.DataInicial.HasValue)
                Predicado = Predicado.And(x => DbFunctions.TruncateTime(x.DataAbertura).Value >= viewModel.DataInicial);

            if (viewModel.DataFinal.HasValue)
                Predicado = Predicado.And(x => DbFunctions.TruncateTime(x.DataAbertura).Value <= viewModel.DataFinal);
        }
    }
}