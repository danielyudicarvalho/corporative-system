namespace Application.Logic.Administracao.Notificacao
{
    using Architecture;
    using Domain.Logic.Entities.Administracao.Notificacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::AutoMapper;
    using Interfaces.Modules.Administracao.Notificacao;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Administracao.Notificacao;

    public class ConsultaNotificacaoApplication : BasePaginacaoPredicadoApplication<ConsultaNotificacaoViewModel, Notificacao>, IConsultaNotificacaoApplication
    {

        private readonly INotificacaoRepository _repository;

        public ConsultaNotificacaoApplication(INotificacaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaNotificacaoViewModel ConsultarPaginacao(ConsultaNotificacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.ListaNotificacoes = Mapper.Map<IEnumerable<VisualizarNotificacaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.NotificacaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaNotificacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (!string.IsNullOrEmpty(viewModel.Titulo))
                Predicado = Predicado.And(e => e.Titulo.Contains(viewModel.Titulo));

            if (!string.IsNullOrEmpty(viewModel.Mensagem))
                Predicado = Predicado.And(e => e.Mensagem.Contains(viewModel.Mensagem));

        }
    }
}