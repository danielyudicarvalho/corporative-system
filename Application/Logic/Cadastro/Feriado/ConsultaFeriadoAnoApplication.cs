namespace Application.Logic.Cadastro.Feriado
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Feriado;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Feriado.Manutencao;

    public class ConsultaFeriadoAnoApplication : BasePaginacaoPredicadoApplication<ConsultaFeriadoAnoViewModel, FeriadoAno>, IConsultaFeriadoAnoApplication
    {
        private readonly IFeriadoAnoRepository _repository;

        public ConsultaFeriadoAnoApplication(IFeriadoAnoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaFeriadoAnoViewModel ConsultarPaginacao(ConsultaFeriadoAnoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.FeriadosPontosFacultativos = Mapper.Map<List<ResultadoConsultaFeriadoAnoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.Ano, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaFeriadoAnoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel.FeriadoID.HasValue)
                Predicado = Predicado.And(x => x.FeriadoID == viewModel.FeriadoID);

            if (viewModel.Ano.HasValue)
                Predicado = Predicado.And(x => x.Ano == viewModel.Ano);

            if (viewModel.Mes.HasValue)
                Predicado = Predicado.And(x => x.Mes == (EMes)viewModel.Mes);

            if (viewModel.Dia.HasValue)
                Predicado = Predicado.And(x => x.Dia == viewModel.Dia);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);
        }
    }
}