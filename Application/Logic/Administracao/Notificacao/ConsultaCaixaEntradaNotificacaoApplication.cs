namespace Application.Logic.Administracao.Notificacao
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao.Notificacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::AutoMapper;
    using Interfaces.Modules.Administracao.Notificacao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Administracao.Notificacao;
    using static System.DateTime;

    public class ConsultaCaixaEntradaNotificacaoApplication: BasePaginacaoPredicadoApplication<ConsultaNotificacaoViewModel, Notificacao>, IConsultaCaixaEntradaNotificacaoApplication
    {

        private readonly INotificacaoRepository _repository;

        public ConsultaCaixaEntradaNotificacaoApplication(INotificacaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaNotificacaoViewModel ConsultarPaginacao(ConsultaNotificacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            QuantidadePorPagina = 50;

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
            var perfilID = usuarioLogado.PerfilID;
            viewModel.UsuarioID = usuarioLogado.UsuarioID;

            if (viewModel.NotificacaoID > 0)
                Predicado = Predicado.And(x => x.NotificacaoID == viewModel.NotificacaoID);

            Predicado = Predicado.And(x =>
                (x.Perfis.Any(y => y.PerfilID == perfilID) ||
                 x.Usuarios.Any(k => k.UsuarioID == viewModel.UsuarioID)) && (x.DataValidade == null || x.DataValidade >= Today) && !x.NotificacoesLidas.Any(u => u.UsuarioID == viewModel.UsuarioID && u.SituacaoValorID == ESituacao.EXCLUÍDO));


            if (!string.IsNullOrEmpty(viewModel.Mensagem))
                Predicado = Predicado.And(x =>
                    x.Mensagem.Contains(viewModel.Mensagem) || x.Titulo.Contains(viewModel.Mensagem));

        }
    }
}
