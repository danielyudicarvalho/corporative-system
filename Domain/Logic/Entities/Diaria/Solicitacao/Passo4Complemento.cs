namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Autenticacao;
    using Cadastro.Arquivo;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Diaria;
    using System;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        public DateTime? ObterPrimeiraDataDeInicioDaPermanencia()
        {
            return RoteirosAtivos.OrderBy(r => r.DataHoraInicio).FirstOrDefault()?.DataHoraInicio;
        }

        public bool DeveInformarJustificativaComplemento()
        {
            var dataInicioPermanencia = ObterPrimeiraDataDeInicioDaPermanencia();
            if (!dataInicioPermanencia.HasValue) return false;

            if (!new[] { EDiaSemana.SEXTA__FEIRA, EDiaSemana.SÁBADO, EDiaSemana.DOMINGO }.Contains((EDiaSemana)dataInicioPermanencia.Value.DayOfWeek)) return false;

            return true;
        }

        internal void EstadoValidoComplemento()
        {
            if (string.IsNullOrWhiteSpace(Objetivo))
                AdicionarQuebraDeRegra("Obrigatório informar o objetivo!");

            if (DeveInformarJustificativaComplemento() && string.IsNullOrWhiteSpace(Justificativa))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");
        }

        public void InformarComplemento(DiariaSolicitacao solicitacaoTela, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!EhValido) return;

            AdicionarHistorico(EAcaoDiariaSolicitacao.Passo_4________Complemento, solicitacaoTela, usuarioLogado.UsuarioID);
            if (!EhValido) return;

            Objetivo = solicitacaoTela.Objetivo;
            Justificativa = solicitacaoTela.Justificativa;

            CancelarAnexosComplementoMarcadosParaSerCancelados(usuarioLogado);
            if (!EhValido) return;

            AtivarAnexosComplementoPendentesNaoCancelados(usuarioLogado.UsuarioID);
            if (!EhValido) return;

            EstadoValidoComplemento();
            if (!EhValido) return;

            InformarUltimaAcaoEUsuarioDataAtualizacao(EAcaoDiariaSolicitacao.Passo_4________Complemento, usuarioLogado.UsuarioID);
        }

        public void MarcarAnexoParaSerCancelado(Guid arquivoID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!EhValido) return;

            var anexo = Anexos.FirstOrDefault(a => a.SumarioAnexo.ArquivoID == arquivoID);
            if (anexo == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o anexo!");
                return;
            }

            anexo.MarcarParaSerCancelado(usuarioID);
            if (anexo.EhValido) return;

            EhValido = false;
            AdicionarMensagens(anexo.ObterMensagens());
        }

        public void AdicionarAnexoComplemento(Anexo anexo, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!EhValido) return;

            var anexoSolicitacao = new DiariaSolicitacaoAnexo(ETipoAnexoSolicitacaoDiaria.Anexo, anexo.SumarioAnexo, ESituacaoDiariaSolicitacaoSumarioAnexo.PENDENTE, usuarioID);
            AdicionarAnexo(anexoSolicitacao);
        }

        private void CancelarAnexosComplementoMarcadosParaSerCancelados(UsuarioLogado usuarioLogado)
        {
            foreach (var anexo in Anexos.Where(a => a.Cancelado
                && a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo
                && new[] { ESituacaoDiariaSolicitacaoSumarioAnexo.PENDENTE, ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO }.Contains(a.SituacaoValorID)))
            {
                anexo.Cancelar(usuarioLogado);
                if (anexo.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(anexo.ObterMensagens());
            }
        }
        private void AtivarAnexosComplementoPendentesNaoCancelados(int usuarioID)
        {
            foreach (var anexo in Anexos.Where(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo && a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.PENDENTE && !a.Cancelado))
            {
                anexo.Ativar(usuarioID);
                if (anexo.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(anexo.ObterMensagens());
            }
        }
    }
}