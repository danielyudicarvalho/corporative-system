namespace Domain.Logic.Entities.DividaAtiva
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System;
    using System.Linq;
    using static System.DateTime;
    public partial class DividaAtiva
    {
        private const int _prazoEmDiasCADINOuCartaCobranca = 90;

        internal ESituacaoDividaAtiva[] SituacoesPermitidasParaAtualizarSituacao()
        {
            return new[] { ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA, ESituacaoDividaAtiva.ARQUIVADO, ESituacaoDividaAtiva.PRESCRITO, ESituacaoDividaAtiva.EXCLUÍDA };
        }

        public bool PodeAtualizarSituacao()
        {
            return FaseValorID == EFaseDividaAtiva.Administrativa && ProcessoAdministrativo != null && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }

        internal void VerificaSePodeAtualizarSituacao()
        {
            if (SituacaoValorID == ESituacaoDividaAtiva.EXCLUÍDA)
            {
                AdicionarQuebraDeRegra($"Não é possível atualizar a situação de uma Dívida Ativa {ESituacaoDividaAtiva.EXCLUÍDA.Descricao().ToLower()}!");
                return;
            }

            if (FaseValorID != EFaseDividaAtiva.Administrativa)
                AdicionarQuebraDeRegra($"Não é possível atualizar a situação de uma Dívida Ativa em fase {FaseValorID.Descricao()}!");

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        internal void AtualizarSituacaoManual(DividaAtiva dividaAtivaAtualizarSituacao, int usuarioID)
        {
            ProcessoMotivoID = dividaAtivaAtualizarSituacao.ProcessoMotivo?.ProcessoMotivoID;
            ProcessoMotivo = dividaAtivaAtualizarSituacao.ProcessoMotivo;
            Descricao = dividaAtivaAtualizarSituacao.Descricao;

            AtualizarSituacao(dividaAtivaAtualizarSituacao.SituacaoValorID, usuarioID);
            AdicionarHistorico(EAcaoDividaAtiva.Atualizar_Situação, usuarioID);
        }

        internal void EstadoValidoAtualizarSituacao(DividaAtiva dividaAtivaAtualizarSituacao)
        {
            if (dividaAtivaAtualizarSituacao.SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação");
            else
            {
                if (!SituacoesPermitidasParaAtualizarSituacao().Contains(dividaAtivaAtualizarSituacao.SituacaoValorID))
                    AdicionarQuebraDeRegra($"Somente as situação ({SituacoesPermitidasParaAtualizarSituacao().Select(x => x.Descricao())}) são permitidas!");

                if (!dividaAtivaAtualizarSituacao.ProcessoMotivoID.HasValue)
                    AdicionarQuebraDeRegra("Obrigatório informar o Motivo");

                if (string.IsNullOrWhiteSpace(dividaAtivaAtualizarSituacao.Descricao))
                    AdicionarQuebraDeRegra("Obrigatório informar a Justificativa");

                if (TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade && dividaAtivaAtualizarSituacao.SituacaoValorID == ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                    AdicionarQuebraDeRegra($"Somente processos do tipo {ETipoProcessoDividaAtiva.Auto_de_infração.Descricao()} podem ser atualizados para {ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA.Descricao()}!");
            }
        }

        internal void AtualizarSituacaoGerandoHistorico(ESituacaoDividaAtiva situacaoValorID, EAcaoDividaAtiva acaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AdicionarHistorico(acaoValorID, usuarioID);
            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void AtualizarSituacaoAutomatica(int usuarioID)
        {
            if (EstaComSituacaoAguardandoAssinaturaCDAComCDAAssinada())
            {
                AtualizarSituacaoGerandoHistorico(ESituacaoDividaAtiva.CDA_GERADA, EAcaoDividaAtiva.Atualizar_Situação, usuarioID);
                return;
            }

            if (EstaComSituacaoAguardandoAssinaturaTermoInscricaoJaAssinado())
            {
                AtualizarSituacaoGerandoHistorico(ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO, EAcaoDividaAtiva.Atualizar_Situação, usuarioID);
                return;
            }

            if (EstaComSituacaoComARRecebidoOuPublicacaoEmDiarioOficialTranscorrendo90Dias(ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN, DividaAtivaCobrancaValida?.CADIN?.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial()))
            {
                AtualizarSituacaoGerandoHistorico(ESituacaoDividaAtiva.CADIN, EAcaoDividaAtiva.Atualizar_Situação, usuarioID);
                return;
            }

            if (SituacaoValorID != ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA || DividaAtivaCobrancaValida?.SituacaoValorID != ESituacaoDividaAtivaCobranca.ATIVA || DividaAtivaCobrancaValida?.CartaCobranca?.DataVencimento != null || DividaAtivaCobrancaValida?.CartaCobranca?.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial() == null) return;

            DividaAtivaCobrancaValida.CartaCobranca.DataVencimento = DividaAtivaCobrancaValida.CartaCobranca.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().Value.AddDays(20);
            AdicionarHistorico(EAcaoDividaAtiva.Atualizar_Data_Vencimento_Carta_Cobrança, usuarioID);
        }

        internal void AtualizarSituacaoPagamentoQuitadoPorBaixaAutomatica(int usuarioID)
        {
            if (!EstaComSituacaoEmPagamentoComTituloQuitadoPorBaixaAutomatica()) return;

            AtribuirSituacaoPagamentoGerandoHistorico(ESituacaoPagamentoDividaAtivaCobranca.PAGO, usuarioID);
        }

        private void AtualizarSituacao(ESituacaoDividaAtiva situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
        }
        private bool EstaComSituacaoAguardandoAssinaturaCDAComCDAAssinada()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DA_CDA
                && DividaAtivaCobrancaValida?.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && (DividaAtivaCobrancaValida?.CertidaoDividaAtiva?.ProcessoAdmDocumento?.FoiAssinadoPorTodosUsuarios() ?? false);
        }


        private bool EstaComSituacaoAguardandoAssinaturaTermoInscricaoJaAssinado()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO
                   && DividaAtivaCobrancaValida?.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                   && (DividaAtivaCobrancaValida?.TermoInscricao?.ProcessoAdmDocumento?.FoiAssinadoPorTodosUsuarios() ?? false);
        }


        private bool EstaComSituacaoComARRecebidoOuPublicacaoEmDiarioOficialTranscorrendo90Dias(ESituacaoDividaAtiva situacao, DateTime? dataRecebimentoAROuDataPublicacaoDiarioOficial)
        {
            return SituacaoValorID == situacao
                   && DividaAtivaCobrancaValida?.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                   && dataRecebimentoAROuDataPublicacaoDiarioOficial != null
                   && dataRecebimentoAROuDataPublicacaoDiarioOficial.Value.AddDays(_prazoEmDiasCADINOuCartaCobranca) < Today;
        }
        private bool EstaComSituacaoEmPagamentoComTituloQuitadoPorBaixaAutomatica()
        {
            //return DividaAtivaCobrancaValida?.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO
            //    && ObterUltimoPagamentoAtivo() != null
            //    && ObterUltimoPagamentoAtivo().Pagamento.TituloEstaQuitadoPorBaixaAutomatica();

            return (DividaAtivaCobrancaValida?.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO || DividaAtivaCobrancaValida?.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE)
                && ObterUltimoPagamentoAtivo() != null
                && ObterUltimoPagamentoAtivo().Pagamento.TituloEstaQuitadoPorBaixaAutomatica();
        }
    }
}