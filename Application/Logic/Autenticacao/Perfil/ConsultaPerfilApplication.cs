using Application.ViewModel.Autenticacao.Perfil;
using System.Collections.Generic;

namespace Application.Logic.Autenticacao.Perfil
{
    using Application.Interfaces.Modules.Autenticacao.Perfil;
    using Application.ViewModel.Administracao.Area.Manutencao;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::AutoMapper;
    using LinqKit;

    public class ConsultaPerfilApplication : BasePaginacaoPredicadoApplication<PesquisarPerfilViewModel,Perfil>, IConsultaPerfilApplication
    {
        private readonly IPerfilRepository repository;

        public ConsultaPerfilApplication(IPerfilRepository repository)
        {
            this.repository = repository;
        }

        public new PesquisarPerfilViewModel ConsultarPaginacao(PesquisarPerfilViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Perfils = Mapper.Map<IEnumerable<ResultadoConsultaPerfilViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.Nome, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(PesquisarPerfilViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (!string.IsNullOrEmpty(viewModel.Nome))
                Predicado = Predicado.And(e => e.Nome.Contains(viewModel.Nome));

            if (viewModel.SituacaoID.HasValue)
                Predicado = Predicado.And(e => e.SituacaoID == viewModel.SituacaoID);

            if (viewModel.GrupoPerfilID.HasValue)
                Predicado = Predicado.And(e => e.GrupoPerfilID == viewModel.GrupoPerfilID);
        }
    }
}
