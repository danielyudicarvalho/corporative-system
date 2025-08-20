namespace Application.Logic.DividaAtiva.Administrativa.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.Administrativa.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.DividaAtiva.Administrativa.Manutencao;

    public class ConsultaInteressadoDividaAtivaAdministrativaApplication : BasePaginacaoPredicadoApplication<ConsultaInteressadoDividaAtivaAdministrativaViewModel, DividaAtiva>, IConsultaInteressadoDividaAtivaAdministrativaApplication
    {

        private readonly IDividaAtivaRepository _repository;

        public ConsultaInteressadoDividaAtivaAdministrativaApplication(IDividaAtivaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaInteressadoDividaAtivaAdministrativaViewModel ConsultarPaginacao(ConsultaInteressadoDividaAtivaAdministrativaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Dividas = Mapper.Map<IEnumerable<ResultadoConsultaDividaAtivaAdministrativaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DividaAtivaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaInteressadoDividaAtivaAdministrativaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.SituacaoValorID != ESituacaoDividaAtiva.EXCLUÍDA);

            var cpfCnpj = usuarioLogado.ObterCpfCnpj();
            Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.CpfCnpj.Equals(cpfCnpj)));

            if (viewModel == null) return;

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros));
            }

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.SituacaoPagamentoValorID.HasValue)
                Predicado = Predicado.And(x => x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == viewModel.SituacaoPagamentoValorID);
        }
    }
}