namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using SolicitacaoDevolucao;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        public bool PodeSolicitarDevolucaoValores()
        {
            return SituacoesQuePermitemSolicitarDevolucaoValores().Contains(SituacaoValorID) && (DevolucaoValorValida == null || DevolucaoValorValida.SituacaoValorID == ESituacaoDiariaDevolucaoValor.CANCELADA);
        }

        public void VerificaSePodeSolicitarDevolucaoValores()
        {
            VerificaSeEstaComSituacao(SituacoesQuePermitemSolicitarDevolucaoValores());
            if (!EhValido) return;

            if (DevolucaoValorValida == null || DevolucaoValorValida.SituacaoValorID == ESituacaoDiariaDevolucaoValor.CANCELADA) return;

            AdicionarQuebraDeRegra($"A solicitação de diária{(Protocolo != null ? $" {Protocolo.ProtocoloFormatado}" : string.Empty)} possui solicitação de devolução de valores {DevolucaoValorValida.SituacaoValorID.Descricao()}!");
        }

        public void SolicitarDevolucaoValor(DiariaDevolucaoValor devolucaoSolicitacao, int usuarioID)
        {
            VerificaSePodeSolicitarDevolucaoValores();
            if (!EhValido) return;

            AdicionarSolicitacaoDevolucaoValor(devolucaoSolicitacao, usuarioID);
        }

        public bool PodeCancelarDevolucaoValores()
        {
            return DevolucaoValorValida?.SituacaoValorID == ESituacaoDiariaDevolucaoValor.PENDENTE;
        }

        public void CancelarSolicitacaoDevolucaoValor(int usuarioID)
        {
            VerificaSePodeCancelarDevolucaoValores();
            if (!EhValido) return;

            DevolucaoValorValida.Cancelar(usuarioID);
            if (DevolucaoValorValida.EhValido) return;

            EhValido = false;
            AdicionarMensagens(DevolucaoValorValida.ObterMensagens());
        }

        public bool PodeRealizarDevolucaoValores()
        {
            return DevolucaoValorValida != null && SituacoesQuePermitemRealizarDevolucaoValores().Contains(DevolucaoValorValida.SituacaoValorID);
        }

        public void RealizarDevolucaoValor(DiariaDevolucaoValorItem devolucaoValorItem, int usuarioID)
        {
            VerificaSePodeRealizarDevolucaoValores();
            if (!EhValido) return;

            DevolucaoValorValida.RealizarDevolucaoValor(devolucaoValorItem, usuarioID);
            if (DevolucaoValorValida.EhValido) return;

            EhValido = false;
            AdicionarMensagens(DevolucaoValorValida.ObterMensagens());
        }

        public void VerificaSePodeRealizarDevolucaoValores()
        {
            if (PodeRealizarDevolucaoValores()) return;

            AdicionarQuebraDeRegra($"A solicitação de diária{(Protocolo != null ? $" {Protocolo.ProtocoloFormatado}" : string.Empty)} não possui solicitação valida para realizar devolução de valores!");
        }

        public bool DeveConfigurarDevolucaoComAnaliseValidaDaPrestacaoConta()
        {
            return PrestacaoContaValida != null && PrestacaoContaValida.SituacaoValorID == ESituacaoDiariaPrestacaoConta.ATIVA && PrestacaoContaValida.AnaliseValida != null;
        }

        public DiariaDevolucaoValor ConfigurarDevolucaoComAnaliseValidaDaPrestacaoConta(DiariaDevolucaoValor devolucaoSolicitacao, int usuarioID)
        {
            if (PrestacaoContaValida.AnaliseValida.Motivos.Any(m => m.DiariaMotivoID == (int)EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES))
            {
                devolucaoSolicitacao.DiariaPrestacaoContaAnaliseID = PrestacaoContaValida.DiariaPrestacaoContaAnaliseValidaID;
                devolucaoSolicitacao.PrestacaoContaAnalise = PrestacaoContaValida.AnaliseValida;
            }

            if (!PrestacaoContaValida.AnaliseValida.PossuiComprovanteDevolucaoValor) return devolucaoSolicitacao;

            var item = new DiariaDevolucaoValorItem("Gerada por anexo informado na prestação de contas.", usuarioID);
            devolucaoSolicitacao.AdicionarItemGeradoPelaAnaliseDePrestacao(item);
            if (devolucaoSolicitacao.EhValido)
            {
                devolucaoSolicitacao.SituacaoValorID = ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES;
                return devolucaoSolicitacao;
            }

            EhValido = false;
            AdicionarMensagens(devolucaoSolicitacao.ObterMensagens());
            return devolucaoSolicitacao;
        }
        private void AdicionarSolicitacaoDevolucaoValor(DiariaDevolucaoValor devolucaoSolicitacao, int usuarioID)
        {
            devolucaoSolicitacao.ConfigurarCamposInsercao(usuarioID);
            devolucaoSolicitacao.EstadoValido();
            if (devolucaoSolicitacao.EhValido)
            {
                DevolucaoValorValida = devolucaoSolicitacao;
                DevolucaoDeValores.Add(devolucaoSolicitacao);
                return;
            }

            EhValido = false;
            AdicionarMensagens(devolucaoSolicitacao.ObterMensagens());
        }
        private ESituacaoDiariaSolicitacao[] SituacoesQuePermitemSolicitarDevolucaoValores()
        {
            return new[] {
                ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS,
                ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS,
                ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA,
                ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES,
                ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES
            };
        }
        private void VerificaSePodeCancelarDevolucaoValores()
        {
            if (DevolucaoValorValida != null) return;

            AdicionarQuebraDeRegra($"A solicitação de diária{(Protocolo != null ? $" {Protocolo.ProtocoloFormatado}" : string.Empty)} não possui solicitação de devolução de valores valida!");
        }
        private ESituacaoDiariaDevolucaoValor[] SituacoesQuePermitemRealizarDevolucaoValores()
        {
            return new[] { ESituacaoDiariaDevolucaoValor.PENDENTE, ESituacaoDiariaDevolucaoValor.REJEITADA };
        }
    }
}