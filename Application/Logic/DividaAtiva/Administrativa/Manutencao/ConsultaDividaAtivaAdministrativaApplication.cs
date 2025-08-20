namespace Application.Logic.DividaAtiva.Administrativa.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.Administrativa.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.DividaAtiva.Administrativa.Manutencao;
    public class ConsultaDividaAtivaAdministrativaApplication : BasePaginacaoPredicadoApplication<ConsultaDividaAtivaAdministrativaViewModel, DividaAtiva>, IConsultaDividaAtivaAdministrativaApplication
    {
        private readonly IDividaAtivaRepository _repository;

        public ConsultaDividaAtivaAdministrativaApplication(IDividaAtivaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDividaAtivaAdministrativaViewModel ConsultarPaginacao(ConsultaDividaAtivaAdministrativaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Dividas = Mapper.Map<IEnumerable<ResultadoConsultaDividaAtivaAdministrativaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DividaAtivaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDividaAtivaAdministrativaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.SituacaoValorID != ESituacaoDividaAtiva.EXCLUÍDA);

            if (viewModel == null) return;

            //Predicado = Predicado.And(x => x.FaseValorID == EFaseDividaAtiva.Administrativa);

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros));
            }

            viewModel.CpfCnpjInteressado = viewModel.CpfCnpjInteressado.RemoveMascara();

            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjInteressado))
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.CpfCnpj.Equals(viewModel.CpfCnpjInteressado)));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeInteressado))
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.Nome.ToLower().Contains(viewModel.NomeInteressado.ToLower())));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.TipoProcessoValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoProcessoValorID == viewModel.TipoProcessoValorID);

            if (viewModel.TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade && viewModel.Exercicio.HasValue)
                Predicado = Predicado.And(x => x.Anuidades.Any(a=> a.SituacaoValorID == ESituacaoDividaAtivaAnuidade.ATIVA && a.Exercicio == viewModel.Exercicio));

            if (viewModel.SituacaoPagamentoValorID.HasValue)
                Predicado = Predicado.And(x => x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == viewModel.SituacaoPagamentoValorID);

            if (viewModel.NaturezaProcesso.HasValue)
                Predicado = viewModel.NaturezaProcesso == ENaturezaProcessoAdministrativo.Digital ? Predicado.And(x => x.ProcessoAdministrativo.ProtocoloID != null) : Predicado.And(x => x.ProcessoAdministrativo.ProtocoloID == null);

            if (viewModel.SituacaoProcessoAdministrativoValorID.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.SituacaoValorID == viewModel.SituacaoProcessoAdministrativoValorID);


            if (viewModel.ProcessoMotivoID.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.ProcessoMotivoID == viewModel.ProcessoMotivoID);


            if (viewModel.DataInicioCadastro.HasValue)
                Predicado = Predicado.And(x => x.DataCadastro >= viewModel.DataInicioCadastro);

            if (viewModel.DataFimCadastro.HasValue)
                Predicado = Predicado.And(x => x.DataCadastro <= viewModel.DataFimCadastro);

            if (viewModel.SituacaoPostagemValorID.HasValue)
                Predicado = Predicado.And(x => x.DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem.SituacaoPostagemValorID == viewModel.SituacaoPostagemValorID);

            if (viewModel.PossuiPagamento.HasValue) 
            {
                if (viewModel.PossuiPagamento == EBoleano.SIM)
                    Predicado = Predicado.And(x => x.Cobrancas.Any(c => c.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA && c.ControlePagamentoValido != null && c.ControlePagamentoValido.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO && c.ControlePagamentoValido.Pagamento != null && c.ControlePagamentoValido.Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.ATIVO));
                else
                    Predicado = Predicado.And(x => !x.Cobrancas.Any(c => c.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA && c.ControlePagamentoValido != null && c.ControlePagamentoValido.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO && c.ControlePagamentoValido.Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.ATIVO));

            }

            if (viewModel.PossuiParcelamento.HasValue) 
            {
                if (viewModel.PossuiParcelamento == EBoleano.SIM)
                    Predicado = Predicado.And(x => x.Cobrancas.Any(c => c.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA && c.ControlePagamentoValido != null && c.ControlePagamentoValido.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO && c.ControlePagamentoValido.Pagamento != null && c.ControlePagamentoValido.Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.ATIVO && c.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao != null && c.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao.SituacaoValorID != ESituacaoDividaAtivaTermoConfissao.CANCELADO));
                else
                    Predicado = Predicado.And(x => !x.Cobrancas.Any(c => c.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA && c.ControlePagamentoValido != null && c.ControlePagamentoValido.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO && c.ControlePagamentoValido.Pagamento != null && c.ControlePagamentoValido.Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.ATIVO && c.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao != null && c.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao.SituacaoValorID != ESituacaoDividaAtivaTermoConfissao.CANCELADO));
            }

            var situacoesValidasDataPrescricao = new[]
            {
                ESituacaoDividaAtiva.GERADO, ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA,
                ESituacaoDividaAtiva.CDA_GERADA, ESituacaoDividaAtiva.EM_PROTESTO, ESituacaoDividaAtiva.CADIN
            };

            if (viewModel.DataInicioPrescricao.HasValue)
                Predicado = Predicado.And(x => situacoesValidasDataPrescricao.Contains(x.SituacaoValorID) &&
                    (x.DividaAtivaAI.SituacaoValorID == ESituacaoDividaAtivaAI.ATIVA && x.DividaAtivaAI.DataPrescricao >= viewModel.DataInicioPrescricao ||
                    x.Anuidades.Any(a => a.SituacaoValorID == ESituacaoDividaAtivaAnuidade.ATIVA && a.DataPrescricao >= viewModel.DataInicioPrescricao)
                    || x.TermoConfissaoRescindido.DataPrescricao >= viewModel.DataInicioPrescricao));

            if (viewModel.DataFimPrescricao.HasValue)
                Predicado = Predicado.And(x => situacoesValidasDataPrescricao.Contains(x.SituacaoValorID) &&
                    (x.DividaAtivaAI.SituacaoValorID == ESituacaoDividaAtivaAI.ATIVA && x.DividaAtivaAI.DataPrescricao <= viewModel.DataFimPrescricao ||
                    x.Anuidades.Any(a => a.SituacaoValorID == ESituacaoDividaAtivaAnuidade.ATIVA && a.DataPrescricao <= viewModel.DataFimPrescricao)
                    || x.TermoConfissaoRescindido.DataPrescricao <= viewModel.DataFimPrescricao));

        }
    }
}