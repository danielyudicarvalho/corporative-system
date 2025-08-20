namespace Application.Logic.Financeiro.Boleto
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::AutoMapper;
    using Interfaces.Modules.Financeiro.Boleto;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Financeiro.Boleto;

    public class ConsultaBoletoInteressadoApplication : BasePaginacaoPredicadoApplication<ConsultaBoletoViewModel, Boleto>, IConsultaBoletoInteressadoApplication
    {
        private readonly IBoletoRepository _repository;

        public ConsultaBoletoInteressadoApplication(IBoletoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaBoletoViewModel ConsultarPaginacao(ConsultaBoletoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Boletos = Mapper.Map<List<VisualizarBoletoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.BoletoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaBoletoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            var pessoaID = !usuarioLogado.EhFuncionarioDoCrea ? usuarioLogado.PessoaJuridicaID ?? usuarioLogado.PessoaID : usuarioLogado.PessoaID;
            Predicado = Predicado.And(b => b.PagadorPessoaID == pessoaID || b.PessoaCorresponsavelID == pessoaID);

            if (viewModel == null) return;

            if (!string.IsNullOrEmpty(viewModel.NossoNumero))
                Predicado = Predicado.And(b => b.NossoNumero == viewModel.NossoNumero);

            if (viewModel.SituacaoValorIDBoleto.HasValue)
                Predicado = Predicado.And(b => b.SituacaoValorID == viewModel.SituacaoValorIDBoleto);

            if (!string.IsNullOrEmpty(viewModel.NumeroArt))
                Predicado = Predicado.And(b => b.Guias.Any(g => g.Titulo.Arts.Any(t => t.Numero == viewModel.NumeroArt)));

            if (viewModel.ArtID.HasValue)
                Predicado = Predicado.And(b => b.Guias.Any(g => g.Titulo.Arts.Any(t => t.ArtID == viewModel.ArtID)));

            if (viewModel.ServicoID.HasValue)
                Predicado = Predicado.And(b => b.Guias.Any(g => g.Titulo.ServicoID == viewModel.ServicoID));

            if (string.IsNullOrWhiteSpace(viewModel.NossoNumero) && !viewModel.SituacaoValorIDBoleto.HasValue && !viewModel.ArtID.HasValue && string.IsNullOrEmpty(viewModel.NumeroArt) && string.IsNullOrEmpty(viewModel.Protocolo))
                Predicado = Predicado.And(b => b.SituacaoValorID == ESituacaoBoleto.PENDENTE);

            if (string.IsNullOrEmpty(viewModel.Protocolo)) return;

            viewModel.Protocolo = viewModel.Protocolo.RemoveMascara();
            switch (viewModel.TipoProtocolo)
            {
                case ETipoProtocoloConsultaBoleto.Solicitação_PF__PJ:
                    Predicado = Predicado.And(b => b.Guias.Any(g => g.Titulo.Solicitacoes.Any(s => s.Protocolo.NumeroProtocolo == viewModel.Protocolo)));
                    break;
                case ETipoProtocoloConsultaBoleto.Auto_de_Infração:
                    Predicado = Predicado.And(b => b.Guias.Any(x => x.Titulo.AutosInfracao.Any(a => a.Protocolo.NumeroProtocolo == viewModel.Protocolo)));
                    break;
                case ETipoProtocoloConsultaBoleto.Processo_Auto_Infração:
                    Predicado = Predicado.And(p => p.Guias.Any(g => g.Titulo.JulgamentosProcessoAI.Any(x => x.ProcessoAutoInfracao.ProcessoAdministrativo.NumeroProtocolo == viewModel.Protocolo))
                                                   || p.ParcelasProcessoAiConfissao.Any(u => u.ConfissaoDivida.ProcessoAutoInfracao.ProcessoAdministrativo.NumeroProtocolo == viewModel.Protocolo));
                    break;
            }
        }
    }
}