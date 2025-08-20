namespace Application.Logic.RecuperacaoCredito.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::AutoMapper;
    using Interfaces.Modules.RecuperacaoCredito.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.RecuperacaoCredito.Manutencao;

    public class ConsultaInteressadoRecuperacaoCreditoApplication : BasePaginacaoPredicadoApplication<ConsultaRecuperacaoCreditoViewModel, RecuperacaoCredito>, IConsultaInteressadoRecuperacaoCreditoApplication
    {
        private readonly IRecuperacaoCreditoRepository _repository;

        public ConsultaInteressadoRecuperacaoCreditoApplication(IRecuperacaoCreditoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaRecuperacaoCreditoViewModel ConsultarPaginacao(ConsultaRecuperacaoCreditoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.RecuperacoesCreditos = Mapper.Map<List<ResultadoConsultaRecuperacaoCreditoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.RecuperacaoCreditoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaRecuperacaoCreditoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            var pessoaID = !usuarioLogado.EhFuncionarioDoCrea ? usuarioLogado.PessoaJuridicaID ?? usuarioLogado.PessoaID : usuarioLogado.PessoaID;
            Predicado = Predicado.And(x => x.PessoaID == pessoaID);
            if (viewModel == null) return;

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                var numeroProtocoloSemMascara = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.ProcessoAdministrativoID.HasValue && (x.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(numeroProtocoloSemMascara)));
            }

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.SituacaoPagamentoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoPagamentoValorID == viewModel.SituacaoPagamentoValorID);

            if (viewModel.TipoDividaRecuperacaoCreditoValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoDividaRecuperacaoCreditoValorID == viewModel.TipoDividaRecuperacaoCreditoValorID);
        }
    }
}