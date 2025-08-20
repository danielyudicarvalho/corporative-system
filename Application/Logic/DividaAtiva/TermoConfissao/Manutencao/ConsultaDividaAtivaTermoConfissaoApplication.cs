namespace Application.Logic.DividaAtiva.TermoConfissao.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.TermoConfissao.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.DividaAtiva.TermoConfissao.Manutencao;

    public class ConsultaDividaAtivaTermoConfissaoApplication : BasePaginacaoPredicadoApplication<ConsultaDividaAtivaTermoConfissaoViewModel, DividaAtivaTermoConfissao>, IConsultaDividaAtivaTermoConfissaoApplication
    {
        private readonly IDividaAtivaTermoConfissaoRepository _repository;

        public ConsultaDividaAtivaTermoConfissaoApplication(IDividaAtivaTermoConfissaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDividaAtivaTermoConfissaoViewModel ConsultarPaginacao(ConsultaDividaAtivaTermoConfissaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Termos = Mapper.Map<List<ResultadoConsultaDividaAtivaTermoConfissaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DividaAtivaTermoConfissaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDividaAtivaTermoConfissaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            if (viewModel == null) return;

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.Dividas.Any(da => da.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || da.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros)))));
            }

            if (!string.IsNullOrEmpty(viewModel.NumeroTermo))
            {
                var soNumeros = viewModel.NumeroTermo.SoNumeros();
                var semMascara = viewModel.NumeroTermo.RemoveMascara();

                Predicado = Predicado.And(x => new[] { soNumeros, semMascara, viewModel.NumeroTermo }.Contains(x.Numero));
            }

            viewModel.CpfCnpjInteressado = viewModel.CpfCnpjInteressado.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjInteressado))
                Predicado = Predicado.And(x => x.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.Dividas.Any(da => da.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.CpfCnpj.Equals(viewModel.CpfCnpjInteressado))))));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeInteressado))
                Predicado = Predicado.And(x => x.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.Dividas.Any(da => da.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.Nome.ToLower().Contains(viewModel.NomeInteressado.ToLower()))))));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);
            else
                Predicado = Predicado.And(x => x.SituacaoValorID != ESituacaoDividaAtivaTermoConfissao.CANCELADO);

            if (viewModel.TipoProcessoValorID.HasValue)
                Predicado = Predicado.And(x => x.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.Dividas.Any(da => da.TipoProcessoValorID == viewModel.TipoProcessoValorID))));

            if (viewModel.SituacaoPagamentoValorID.HasValue)
                Predicado = Predicado.And(x => x.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.SituacaoPagamentoValorID == (ESituacaoPagamentoDividaAtivaCobranca)viewModel.SituacaoPagamentoValorID)));

            if(viewModel.TipoTermo == ETipoTermo.Recuperação_de_Crédito)
                Predicado = Predicado.And(x => x.CalendarioID != null);

            if (viewModel.TipoTermo == ETipoTermo.Termo_de_Confissão)
                Predicado = Predicado.And(x => x.CalendarioID == null);

            if(viewModel.TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade && viewModel.Exercicio.HasValue)
                Predicado = Predicado.And(x => x.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.Dividas.Any(da => da.Anuidades.Any(a=>a.SituacaoValorID == ESituacaoDividaAtivaAnuidade.ATIVA && a.Exercicio== viewModel.Exercicio)))));

            if (viewModel.FaseValorID.HasValue)
                Predicado = Predicado.And(x => x.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.Dividas.Any(da => da.FaseValorID == viewModel.FaseValorID))));
        }
    }
}