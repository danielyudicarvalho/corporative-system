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

    public class ConsultaBoletoApplication : BasePaginacaoPredicadoApplication<ConsultaBoletoViewModel, Boleto>, IConsultaBoletoApplication
    {
        private readonly IBoletoRepository _repository;

        public ConsultaBoletoApplication(IBoletoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaBoletoViewModel ConsultarPaginacao(ConsultaBoletoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            var boletos = _repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.BoletoID, viewModel.InicioPesquisa, QuantidadePorPagina).ToList();

            viewModel.Boletos = Mapper.Map<List<VisualizarBoletoViewModel>>(boletos);
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaBoletoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            if (!usuarioLogado.EhFuncionarioDoCrea) return;

            Predicado = c => true;

            if (viewModel == null)
            {
                Predicado = Predicado.And(b => b.SituacaoValorID == ESituacaoBoleto.PENDENTE);
                return;
            }

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfCnpj))
                Predicado = Predicado.And(b => b.PagadorPessoa.CpfCnpj.StartsWith(viewModel.CpfCnpj) || b.PessoaCorresponsavelID.HasValue && b.Corresponsavel.CpfCnpj.StartsWith(viewModel.CpfCnpj));

            if (!string.IsNullOrEmpty(viewModel.Nome))
                Predicado = Predicado.And(b => b.PagadorPessoa.Nome.Contains(viewModel.Nome) || b.PessoaCorresponsavelID.HasValue && b.Corresponsavel.Nome.Contains(viewModel.Nome));

            if (viewModel.SituacaoValorIDBoleto.HasValue)
                Predicado = Predicado.And(b => b.SituacaoValorID == viewModel.SituacaoValorIDBoleto);

            if (!viewModel.BoletoID.HasValue && !viewModel.TituloID.HasValue && string.IsNullOrWhiteSpace(viewModel.NossoNumero) && !viewModel.SituacaoValorIDBoleto.HasValue && !viewModel.ArtID.HasValue && string.IsNullOrEmpty(viewModel.NumeroArt) && string.IsNullOrEmpty(viewModel.Protocolo))
                Predicado = Predicado.And(b => b.SituacaoValorID == ESituacaoBoleto.PENDENTE);

            if (viewModel.ServicoID.HasValue)
            {
                // está na variavel pq estava ocorrendo timeout sem ela
                var servicoID = viewModel.ServicoID.Value;
                Predicado = Predicado.And(b => b.Guias.Any(g => g.Titulo.ServicoID ==servicoID));
            }

            if (viewModel.TipoCriterioCobrancaID.HasValue)
                Predicado = Predicado.And(b => b.Guias.Any(g => g.CriterioCobranca.TipoCriterioCobrancaID == (int)viewModel.TipoCriterioCobrancaID));

            if (viewModel.TituloID.HasValue)
                Predicado = Predicado.And(b => b.Guias.Any(t => t.TituloID == viewModel.TituloID));

            if (viewModel.BoletoID.HasValue)
                Predicado = Predicado.And(b => b.BoletoID == viewModel.BoletoID);

            if (!string.IsNullOrEmpty(viewModel.NossoNumero))
                Predicado = Predicado.And(b => b.NossoNumero == viewModel.NossoNumero);

            if (!string.IsNullOrEmpty(viewModel.NumeroArt))
                Predicado = Predicado.And(b => b.Guias.Any(g => g.Titulo.Arts.Any(t => t.Numero == viewModel.NumeroArt)));

            if (viewModel.ArtID.HasValue)
                Predicado = Predicado.And(b => b.Guias.Any(g => g.Titulo.Arts.Any(t => t.ArtID == viewModel.ArtID)));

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