namespace Domain.Logic.Entities.DividaAtiva
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using Financeiro;
    using Financeiro.Boleto;
    using MemoriaCalculo;
    using System.Linq;

    public partial class DividaAtiva
    {
        public bool PodeGerarBoletoCobrancaAdm()
        {
            return DividaAtivaCobrancaValida != null
                && !DividaAtivaCobrancaValida.SituacaoPagamentoValorID.HasValue
                && new[] {ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO,ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA,  ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA, ESituacaoDividaAtiva.CDA_GERADA, ESituacaoDividaAtiva.EM_PROTESTO, ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN }.Contains(SituacaoValorID)
                && DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && new[] {ETipoCobrancaDividaAtiva.Termo_de_Inscrição,ETipoCobrancaDividaAtiva.Notificação_de_Inscrição,  ETipoCobrancaDividaAtiva.Carta_de_Cobrança, ETipoCobrancaDividaAtiva.CDA, ETipoCobrancaDividaAtiva.Protesto, ETipoCobrancaDividaAtiva.CADIN }.Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                && ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }

        public bool PodeGerar2ViaBoletoCobrancaAdm()
        {
            return DividaAtivaCobrancaValida != null
                 && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                 && new[] { ETipoCobrancaDividaAtiva.Termo_de_Inscrição, ETipoCobrancaDividaAtiva.Notificação_de_Inscrição, ETipoCobrancaDividaAtiva.Carta_de_Cobrança, ETipoCobrancaDividaAtiva.CDA, ETipoCobrancaDividaAtiva.Protesto, ETipoCobrancaDividaAtiva.CADIN }.Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                 && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                 && DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO
                 && DividaAtivaCobrancaValida.PossuiPagamentoAtivo()
                 && ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }

        internal Boleto ObterBoletoPorBoletoID(int boletoID)
        {
            return DividaAtivaCobrancaValida?.ControlePagamentoValido?.Pagamento?.Titulo?.ObterBoletoPorId(boletoID);
        }

        public string ObterMensagemBoleto()
        {
            var mensagem = $"Processo {ProcessoAdministrativo.NumeroProtocoloFormatado}" + DividaAtivaCobrancaValida?.ObterDescricaoParaGerarBoleto();

            //mensagem =+ $"{ProcessoAdministrativo.NumeroProtocoloFormatado} - {ObterTipoCriterioCobranca().Descricao()}";

            if (TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade)
                mensagem += $" REF. Exercícios - {string.Join(", ", AnuidadesAtivas.Select(a => $"<b>{a.Exercicio}</b>"))}";

            return mensagem;
        }

        internal void CancelarPagamento(int usuarioID)
        {
            VerificaSePodeCancelarPagamento();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.CancelarPagamento(usuarioID);
            if (DividaAtivaCobrancaValida.EhValido) return;

            EhValido = false;
            AdicionarMensagens(DividaAtivaCobrancaValida.ObterMensagens());
        }

        internal void AdicionarCobrancaPagamentoNaUltimaCobrancaValida(Titulo titulo, DividaAtivaPagamentoMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            VerificaSePodeGerarBoletoCobrancaAdm();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.AdicionarControlePagamento(titulo, memoriaCalculo, usuarioID);
            if (!DividaAtivaCobrancaValida.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(DividaAtivaCobrancaValida.ObterMensagens());
                return;
            }

            DividaAtivaCobrancaValida.AtribuirSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO, usuarioID);
            if (!DividaAtivaCobrancaValida.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(DividaAtivaCobrancaValida.ObterMensagens());
                return;
            }

            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void VerificaSePodeGerarBoletoCobrancaAdm()
        {
            if (DividaAtivaCobrancaValida.SituacaoPagamentoValorID.HasValue)
                AdicionarQuebraDeRegra($"Não é permitido gerar boleto para cobrança com a situação de pagamento {DividaAtivaCobrancaValida.SituacaoPagamentoValorID.Descricao()}!");

            VerificaSeEstaComSituacao(new[] { ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA, ESituacaoDividaAtiva.CDA_GERADA, ESituacaoDividaAtiva.EM_PROTESTO, ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN,ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA, ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO });

            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(new[] { ETipoCobrancaDividaAtiva.Carta_de_Cobrança, ETipoCobrancaDividaAtiva.CDA, ETipoCobrancaDividaAtiva.Protesto, ETipoCobrancaDividaAtiva.CADIN,ETipoCobrancaDividaAtiva.Termo_de_Inscrição,ETipoCobrancaDividaAtiva.Notificação_de_Inscrição });
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            EhValido = false;
            AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
        }

        internal void VerificaSePodeGerar2ViaDeBoleto()
        {
            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(new[] { ETipoCobrancaDividaAtiva.Carta_de_Cobrança, ETipoCobrancaDividaAtiva.CDA, ETipoCobrancaDividaAtiva.Protesto, ETipoCobrancaDividaAtiva.CADIN, ETipoCobrancaDividaAtiva.Termo_de_Inscrição, ETipoCobrancaDividaAtiva.Notificação_de_Inscrição });
            if (!EhValido) return;

            DividaAtivaCobrancaValida.VerificaSeEstaComSituacaoDePagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO);
            if (!DividaAtivaCobrancaValida.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(DividaAtivaCobrancaValida.ObterMensagens());
                return;
            }

            if (!EhValido) return;

            DividaAtivaCobrancaValida.VerificaSePossuiPagamentoAtivo();
            DividaAtivaCobrancaValida.VerificaSePossuiPagamentoValido();
            if (!DividaAtivaCobrancaValida.EhValido)
            {
                AdicionarMensagens(DividaAtivaCobrancaValida.ObterMensagens());
                EhValido = false;
                return;
            }

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
            EhValido = false;
        }

        internal void InformarMemoriaCalculoE2ViaBoleto(DividaAtivaMemoriaCalculo memoriaCalculo, Boleto boleto, int usuarioID)
        {
            VerificaSePodeGerar2ViaDeBoleto();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.InformarMemoriaCalculo2Via(memoriaCalculo, boleto, usuarioID);
            if (DividaAtivaCobrancaValida.ControlePagamentoValido.EhValido)
                AtribuirUsuarioEDataDeAtualizacao(usuarioID);
            else
            {
                AdicionarMensagens(DividaAtivaCobrancaValida.ControlePagamentoValido.ObterMensagens());
                EhValido = false;
            }
        }

        private void VerificaSePodeCancelarPagamento()
        {
            DividaAtivaCobrancaValida.VerificaSePodeCancelarControlePagamento();
            if (DividaAtivaCobrancaValida.EhValido) return;

            EhValido = false;
            AdicionarMensagens(DividaAtivaCobrancaValida.ObterMensagens());
        }
    }
}