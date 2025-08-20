namespace Application.Logic.Diaria.DeslocamentoTerrestre
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.DeslocamentoTerrestre;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Diaria.DeslocamentoTerrestre.Manutencao;

    public class ConsultaDiariaDeslocamentoTerrestreApplication : BasePaginacaoPredicadoApplication<ConsultaDiariaDeslocamentoTerrestreViewModel, DiariaDeslocamentoTerrestre>, IConsultaDiariaDeslocamentoTerrestreApplication
    {
        private readonly IDiariaDeslocamentoTerrestreRepository _repository;

        public ConsultaDiariaDeslocamentoTerrestreApplication(IDiariaDeslocamentoTerrestreRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDiariaDeslocamentoTerrestreViewModel ConsultarPaginacao(ConsultaDiariaDeslocamentoTerrestreViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Deslocamentos = Mapper.Map<List<ResultadoConsultaDiariaDeslocamentoTerrestreViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DiariaDeslocamentoTerrestreID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDiariaDeslocamentoTerrestreViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.MunicipioOrigemID.HasValue)
                Predicado = Predicado.And(dt => dt.MunicipioOrigemID == viewModel.MunicipioOrigemID);

            if (viewModel.MunicipioDestinoID.HasValue)
                Predicado = Predicado.And(dt => dt.MunicipioDestinoID == viewModel.MunicipioDestinoID);

            if (viewModel.Quilometro.HasValue)
                Predicado = Predicado.And(dt => dt.Quilometro == viewModel.Quilometro);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(dt => dt.SituacaoValorID == viewModel.SituacaoValorID);
        }
    }
}