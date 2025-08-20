namespace Application.Logic.Processo.AutoInfracao.Distribuicao
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.AutoInfracao.Distribuicao;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Processo.AutoInfracao.Distribuir.Lote;

    public class ConsultaDistribuicaoLoteProcessoAIApplication : BasePaginacaoPredicadoApplication<ConsultaDistribuicaoLoteProcessoAIViewModel, ProcessoAIDistribuicaoLote>, IConsultaDistribuicaoLoteProcessoAIApplication
    {
        private readonly IProcessoAIDistribuicaoLoteRepository _repository;

        public ConsultaDistribuicaoLoteProcessoAIApplication(IProcessoAIDistribuicaoLoteRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDistribuicaoLoteProcessoAIViewModel ConsultarPaginacao(ConsultaDistribuicaoLoteProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Distribuicoes = Mapper.Map<List<ResultadoConsultaDistribuicaoLoteProcessoAIViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoAIDistribuicaoLoteID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDistribuicaoLoteProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.TipoDistribuicaoValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoDistribuicaoValorID == viewModel.TipoDistribuicaoValorID);

            if (viewModel.SituacaoProcessoAIValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoProcessoAIValorID == (ESituacaoProcessoAutoInfracao)viewModel.SituacaoProcessoAIValorID);

            if (viewModel.TipoProcessoProcessoAIValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoProcessoProcessoAIValorID == viewModel.TipoProcessoProcessoAIValorID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.NivelInstanciaValorID.HasValue)
                Predicado = Predicado.And(x => x.NivelInstanciaValorID == viewModel.NivelInstanciaValorID);

            if (viewModel.ProcessoAIInstanciaJulgadoraID.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAIInstanciaJulgadoraID == viewModel.ProcessoAIInstanciaJulgadoraID);

            if (viewModel.ConselheiroPessoaID.HasValue)
                Predicado = Predicado.And(x => x.ProfissionalPessoaID == viewModel.ConselheiroPessoaID);
        }
    }
}