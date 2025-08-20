using System.Collections.Generic;
using System.Linq;
using Application.Architecture;
using Application.Interfaces.Modules.Tarefa.Manutencao;
using Application.ViewModel.Tarefa.Anotacao.Manutencao;
using AutoMapper;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Interfaces.Repository.Modules.Tarefa;
using LinqKit;

namespace Application.Logic.Tarefa.Manutencao
{
    public class ConsultaAnotacaoTarefaApplication : BasePaginacaoPredicadoApplication<ConsultaAnotacaoTarefaViewModel, Domain.Logic.Entities.Tarefa.Tarefa>, IConsultaAnotacaoTarefaApplication
    {
        private readonly ITarefaRepository _repository;

        public ConsultaAnotacaoTarefaApplication(ITarefaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaAnotacaoTarefaViewModel ConsultarPaginacao(ConsultaAnotacaoTarefaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Tarefas = Mapper.Map<List<ResultadoConsultaAnotacaoTarefaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.TarefaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaAnotacaoTarefaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            if (viewModel == null) return;

            if (viewModel.TarefaID.HasValue)
                Predicado = Predicado.And(a => a.TarefaID == viewModel.TarefaID);
            else if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.UltimaAnotacao.SituacaoValorID == viewModel.SituacaoValorID);
            else
                Predicado = viewModel.AreaFilhaID.HasValue ? Predicado.And(a => a.UltimoApontamento.AreaID == viewModel.AreaFilhaID) : Predicado.And(a => a.UltimoApontamento.AreaID == viewModel.AreaID);

            if (viewModel.SemAnotacao.HasValue)
                Predicado = viewModel.SemAnotacao == EBoleano.NÃO ? Predicado.And(x => x.Anotacoes.Any()) : Predicado.And(x => !x.Anotacoes.Any());

            if (viewModel.TarefaID.HasValue)
                Predicado = Predicado.And(a => a.TarefaID == viewModel.TarefaID);

            if (viewModel.AmbienteTesteValorID.HasValue)
                Predicado = Predicado.And(a => a.UltimaAnotacao.AmbienteTesteValorID == viewModel.AmbienteTesteValorID);

            if (viewModel.UsuarioResponsavelID.HasValue)
                Predicado = Predicado.And(x => x.UltimaAnotacao.UsuarioResponsavelID == viewModel.UsuarioResponsavelID);

            if (viewModel.TipoVersaoValorID.HasValue)
                Predicado = Predicado.And(x => x.UltimaAnotacao.VersaoID.HasValue && x.UltimaAnotacao.Versao.TipoVersaoValorID == (ETipoVersao)viewModel.TipoVersaoValorID);

            if (viewModel.VersaoID.HasValue)
                Predicado = Predicado.And(x => x.UltimaAnotacao.VersaoID == viewModel.VersaoID);

        }
    }
}