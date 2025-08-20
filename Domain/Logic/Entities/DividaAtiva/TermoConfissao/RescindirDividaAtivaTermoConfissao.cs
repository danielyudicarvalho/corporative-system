namespace Domain.Logic.Entities.DividaAtiva.TermoConfissao
{
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.Linq;
    public partial class DividaAtivaTermoConfissao
    {
        public bool PodeRescindir()
        {
            return SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO
                   && PossuiPagamento()
                   && PagamentosAtivos.Any()
                   && PagamentosAtivos.All(pagamento => pagamento.ControlesDePagamentosAtivos.Any())
                   && PagamentosAtivos.All(pagamento => pagamento.ControlesDePagamentosAtivos.All(controle => controle.Cobranca.Dividas.Any()))
                   && PagamentosAtivos.All(pagamento => pagamento.ControlesDePagamentosAtivos.All(controle => controle.Cobranca.Dividas.All(divida => divida?.ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO)))
                   && PossuiParcelaEmAtraso();
        }

        private bool TermoEhDaFaseExecutiva()
        {
            return PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.Any(c => c.Cobranca.Dividas.Any(x => x.FaseValorID == EFaseDividaAtiva.Executiva)));
        }

        internal void VerificaSePodeRescindir()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO);
            if (!EhValido) return;

            VerificaSeProcessoAdministrativoEstaAtivo();

            if (!EhValido) return;

            if (!PossuiParcelaEmAtraso())
                AdicionarQuebraDeRegra("Para Rescindir o termo é necessário possuir parcelas em atraso!");
            else if (ParcelasAtivas.Where(x => x.ParcelaEstaAtrasada).Any(p => p.PodeImprimirBoleto()))
                AdicionarQuebraDeRegra("Existe 2ª via de boleto que não está vencido!");

            if (!PossuiPagamento())
                AdicionarQuebraDeRegra("Nenhuma parcela do termo foi paga, portanto o mesmo deve ser cancelado e não rescindido.");
        }

        internal void Rescindir(int usuarioID)
        {
            VerificaSePodeRescindir();
            if (!EhValido) return;

            AtribuirSituacaoAdicionandoHistorico(ESituacaoDividaAtivaTermoConfissao.RESCINDIDO, EAcaoDividaAtivaTermoConfissao.Rescindido, usuarioID);

            if (MemoriasPagamentoExecucaoFiscal.Any())
                MemoriasPagamentoExecucaoFiscal.First().ExecucaoFiscal.LimparCamposDaCobrancaAposRescindirTermo(usuarioID);
            else if (Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.ExecucaoFiscal != null)))
                Pagamentos.Last().ControlesDePagamentos.Last().Cobranca.ExecucaoFiscal.LimparCamposDaCobrancaAposRescindirTermo(usuarioID);
        }

        internal decimal ObterSaldoDevedor()
        {
            return ParcelasAtivas.Where(x => !x.ParcelaEstaPaga).Sum(x => x.Valor);
        }

        internal DateTime ObterMenorDataVencimentoSemPagamento()
        {
            return ParcelasAtivas.Where(x => !x.ParcelaEstaPaga).Min(x => x.DataVencimento);
        }

        internal void AtribuirSituacaoEmDividaAtivaECancelarFianceiroNaoPago(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissao.RESCINDIDO);
            if (!EhValido) return;

            CancelarGuiasEBoletoSemPagamento(usuarioID);
            if (!EhValido) return;

            AtribuirSituacaoAdicionandoHistorico(ESituacaoDividaAtivaTermoConfissao.EM_DÍVIDA_ATIVA, EAcaoDividaAtivaTermoConfissao.Situação_Atualizada, usuarioID);
        }

        public void VerificaSePodeGerarProcessoDaDividaAtiva(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissao.RESCINDIDO);
            if (!EhValido) return;

            if (TermoEhDaFaseExecutiva())
            {
                AdicionarQuebraDeRegra("Não é permitido gerar uma nova Dívida de Termo de confissão da Fase Executiva!");
                return;
            }

            if (PessoaInteressado.PossuiRestricaoAtiva(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa))
            {
                AdicionarQuebraDeRegra($"{NomeInteressado} possui restrição do tipo {ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa.Descricao()}!");
                return;
            }

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            ProcessoAdministrativo.VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        private void CancelarGuiasEBoletoSemPagamento(int usuarioID)
        {
            var titulo = PagamentosAtivos.FirstOrDefault()?.Titulo;
            if (titulo == null) return;

            titulo.CancelarGuiasSemPagamento(usuarioID);
            if (titulo.EhValido) return;

            AdicionarQuebrasDeRegra(titulo.ObterMensagens());
        }
    }
}