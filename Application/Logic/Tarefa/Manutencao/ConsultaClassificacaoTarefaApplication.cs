using System.Collections.Generic;
using System.Linq;
using Application.Architecture;
using Application.Interfaces.Modules.Tarefa.Manutencao;
using Application.ViewModel.Tarefa.Classificacao.Mnt;
using AutoMapper;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Interfaces.Repository.Modules.Tarefa;
using LinqKit;

namespace Application.Logic.Tarefa.Manutencao
{
    public class ConsultaClassificacaoTarefaApplication : BasePaginacaoPredicadoApplication<ConsultaClassificacaoTarefaViewModel,Domain.Logic.Entities.Tarefa.Tarefa>, IConsultaClassificacaoTarefaApplication
    {
        private readonly ITarefaRepository repository;
        public ConsultaClassificacaoTarefaApplication(ITarefaRepository repository)
        {
            this.repository = repository;
        }
        public new ConsultaClassificacaoTarefaViewModel ConsultarPaginacao(ConsultaClassificacaoTarefaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Tarefas = Mapper.Map<List<ResultadoConsultaClassificacaoTarefaViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.TarefaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaClassificacaoTarefaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.TarefaID.HasValue)
                Predicado = Predicado.And(a => a.TarefaID == viewModel.TarefaID);
            else
                Predicado = viewModel.AreaFilhaID.HasValue ? Predicado.And(a => a.UltimoApontamento.AreaID == viewModel.AreaFilhaID) : Predicado.And(a => a.UltimoApontamento.AreaID == viewModel.AreaID);

            if (viewModel.SemClassificacao.HasValue)
                Predicado = viewModel.SemClassificacao == EBoleano.NÃO ? Predicado.And(x => x.Classificacoes.Any()) : Predicado.And(x => !x.Classificacoes.Any());

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.UltimaClassificacao.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.TarefaTipoValorID.HasValue)
                Predicado = Predicado.And(x => x.UltimaClassificacao.TarefaTipoValorID == viewModel.TarefaTipoValorID);

            if (viewModel.Sprint.HasValue)
                Predicado = Predicado.And(a => a.UltimaClassificacao.Sprint == viewModel.Sprint);

            if (viewModel.UsuarioClassificacaoID.HasValue)
                Predicado = Predicado.And(x => x.UltimaClassificacao.UsuarioCadastroID == viewModel.UsuarioClassificacaoID);

        }
    }
}
