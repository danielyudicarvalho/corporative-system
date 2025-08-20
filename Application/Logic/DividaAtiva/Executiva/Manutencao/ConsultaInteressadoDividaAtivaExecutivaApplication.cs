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

    public class ConsultaInteressadoDividaAtivaExecutivaApplication : BasePaginacaoPredicadoApplication<ConsultaInteressadoDividaAtivaExecutivaViewModel, DividaAtivaCobrancaExecucaoFiscal>, IConsultaInteressadoDividaAtivaExecutivaApplication
    {
        private readonly IDividaAtivaCobrancaExecucaoFiscalRepository _repository;

        public ConsultaInteressadoDividaAtivaExecutivaApplication(IDividaAtivaCobrancaExecucaoFiscalRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaInteressadoDividaAtivaExecutivaViewModel ConsultarPaginacao(ConsultaInteressadoDividaAtivaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Dividas = Mapper.Map<IEnumerable<ResultadoConsultaCobrancaDividaAtivaExecutivaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DividaAtivaCobrancaExecucaoFiscalID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaInteressadoDividaAtivaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.DividaAtivaCobranca.FaseValorID == EFaseDividaAtiva.Executiva && x.DividaAtivaCobranca.Dividas.Any(divida => divida.SituacaoValorID != ESituacaoDividaAtiva.EXCLUÍDA));

            var cpfCnpj = usuarioLogado.ObterCpfCnpj();
            Predicado = Predicado.And(x => x.ProcessoAdministrativoID.HasValue && x.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.CpfCnpj.Equals(cpfCnpj))
                || x.DividaAtivaCobranca.Dividas.Any(d => d.ProcessoAdministrativo.Interessados.Any(y => y.SituacaoValorID == ESituacao.ATIVO && y.CpfCnpj.Equals(cpfCnpj))));

            if (viewModel == null) return;

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros));
            }

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.DividaAtivaCobranca.Dividas.Any(d => d.SituacaoValorID == (ESituacaoDividaAtiva)viewModel.SituacaoValorID));

            if (viewModel.SituacaoPagamentoValorID.HasValue)
                Predicado = Predicado.And(x => x.DividaAtivaCobranca.Dividas.Any(d => d.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == viewModel.SituacaoPagamentoValorID));
        }
    }
}