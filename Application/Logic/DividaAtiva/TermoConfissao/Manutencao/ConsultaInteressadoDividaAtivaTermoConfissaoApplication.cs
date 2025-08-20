namespace Application.Logic.DividaAtiva.TermoConfissao.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.TermoConfissao.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.DividaAtiva.TermoConfissao.Manutencao;

    public class ConsultaInteressadoDividaAtivaTermoConfissaoApplication : BasePaginacaoPredicadoApplication<ConsultaInteressadoDividaAtivaTermoConfissaoViewModel, DividaAtivaTermoConfissao>, IConsultaInteressadoDividaAtivaTermoConfissaoApplication
    {
        private readonly IDividaAtivaTermoConfissaoRepository _repository;

        public ConsultaInteressadoDividaAtivaTermoConfissaoApplication(IDividaAtivaTermoConfissaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaInteressadoDividaAtivaTermoConfissaoViewModel ConsultarPaginacao(ConsultaInteressadoDividaAtivaTermoConfissaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Termos = Mapper.Map<List<ResultadoConsultaDividaAtivaTermoConfissaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DividaAtivaTermoConfissaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaInteressadoDividaAtivaTermoConfissaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            var cpfCnpj = usuarioLogado.ObterCpfCnpj();
            Predicado = Predicado.And(x => x.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.Dividas.Any(da => da.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.CpfCnpj.Equals(cpfCnpj))))));
            if (viewModel == null) return;

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.Dividas.Any(da => da.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || da.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros)))));
            }

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.Pagamentos.Any(p => p.SituacaoValorID == viewModel.SituacaoValorID));

            if (viewModel.SituacaoPagamentoValorID.HasValue)
                Predicado = Predicado.And(x => x.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.SituacaoPagamentoValorID == (ESituacaoPagamentoDividaAtivaCobranca)viewModel.SituacaoPagamentoValorID)));
        }
    }
}