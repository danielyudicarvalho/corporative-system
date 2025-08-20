namespace Application.Logic.DividaAtiva.Executiva.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.Executiva.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.DividaAtiva.Executiva.Manutencao;

    public class ConsultaDividaAtivaExecutivaApplication : BasePaginacaoPredicadoApplication<ConsultaCobrancaDividaAtivaExecutivaViewModel, DividaAtivaCobrancaExecucaoFiscal>, IConsultaDividaAtivaExecutivaApplication
    {
        private readonly IDividaAtivaCobrancaExecucaoFiscalRepository _repository;

        public ConsultaDividaAtivaExecutivaApplication(IDividaAtivaCobrancaExecucaoFiscalRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaCobrancaDividaAtivaExecutivaViewModel ConsultarPaginacao(ConsultaCobrancaDividaAtivaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Dividas = Mapper.Map<IEnumerable<ResultadoConsultaCobrancaDividaAtivaExecutivaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DividaAtivaCobrancaExecucaoFiscalID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaCobrancaDividaAtivaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.DividaAtivaCobranca.Dividas.Any(divida => divida.SituacaoValorID != ESituacaoDividaAtiva.EXCLUÍDA));
            if (viewModel == null) return;

            Predicado = Predicado.And(x => x.DividaAtivaCobranca.FaseValorID == EFaseDividaAtiva.Executiva);

            if (!string.IsNullOrEmpty(viewModel.NumeroProcessoJudicial))
                Predicado = Predicado.And(x => x.NumeroProcessoJudicial == viewModel.NumeroProcessoJudicial);

            viewModel.CpfCnpjInteressado = viewModel.CpfCnpjInteressado.RemoveMascara();

            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjInteressado))
                Predicado = Predicado.And(x => x.ProcessoAdministrativoID.HasValue && x.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.CpfCnpj.Equals(viewModel.CpfCnpjInteressado))
                || x.DividaAtivaCobranca.Dividas.Any(d => d.ProcessoAdministrativo.Interessados.Any(y => y.SituacaoValorID == ESituacao.ATIVO && y.CpfCnpj.Equals(viewModel.CpfCnpjInteressado))));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeInteressado))
                Predicado = Predicado.And(x => x.ProcessoAdministrativoID.HasValue && x.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.Nome.ToLower().Contains(viewModel.NomeInteressado.ToLower()))
                    || x.DividaAtivaCobranca.Dividas.Any(d => d.ProcessoAdministrativo.Interessados.Any(y => y.SituacaoValorID == ESituacao.ATIVO && y.Nome.ToLower().Contains(viewModel.CpfCnpjInteressado.ToLower()))));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.TipoProcessoValorID.HasValue)
                Predicado = Predicado.And(x => x.DividaAtivaCobranca.Dividas.Any(d => d.TipoProcessoValorID == viewModel.TipoProcessoValorID));

            if (viewModel.SituacaoPagamentoValorID.HasValue)
                Predicado = Predicado.And(x => x.DividaAtivaCobranca.SituacaoPagamentoValorID == (ESituacaoPagamentoDividaAtivaCobranca)viewModel.SituacaoPagamentoValorID);

            if (viewModel.DataInicio.HasValue)
                Predicado = Predicado.And(x => x.DataDistribuicao >= viewModel.DataInicio);

            if (viewModel.DataFim.HasValue)
                Predicado = Predicado.And(x => x.DataDistribuicao <= viewModel.DataFim);
        }
    }
}