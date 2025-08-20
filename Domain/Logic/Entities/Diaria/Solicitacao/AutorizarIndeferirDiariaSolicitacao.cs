namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using ConstantTypes.Processo.Administrativo;
    using Cotacao;
    using System.Linq;
    using static System.DateTime;

    public partial class DiariaSolicitacao
    {
        public void VerificaSePodeAutorizarIndeferir()
        {
            var situacoes = new[] { ESituacaoDiariaSolicitacao.BLOQUEADA, ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO };

            if (!situacoes.Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"A Situação {SituacaoValorID.Descricao()} não permite Autorizar ou Indeferir a solicitação!");
        }

        internal void VerificaSeTodosDocumentosForamAssinados()
        {
            if (AnexosAtivos.Where(x => x.UsuarioDeveAssinarID.HasValue).All(x => x.ProcessoAdmDocumento.FoiAssinadoPorTodosUsuarios())) return;

            AdicionarQuebraDeRegra("Existe documento pendente de assinatura!");
        }

        internal void Autorizar(DiariaAutorizador autorizador, int sumarioAnexoID, string justificativa, int usuarioID)
        {
            VerificaSePodeAutorizarIndeferir();
            if (!EhValido) return;

            UsuarioAutorizadorID = usuarioID;
            DataAutorizacao = Now;
            DiariaAutorizadorID = autorizador.DiariaAutorizadorID;
            Autorizador = autorizador;
            JustificativaAutorizacao = justificativa;

            if (!VerificaSeJustificativaFoiInformadaNaAutorizacao()) return;

            AdicionarAnexo(new DiariaSolicitacaoAnexo(ETipoAnexoSolicitacaoDiaria.Solicitação, ETipoAssinaturaDocumento.LOGIN__SENHA, sumarioAnexoID, usuarioID, usuarioID));
            if (!EhValido) return;

            DiariaMotivoID = null;
            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.GERAR_PROCESSO, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
            if (!EhValido) return;

            ValidarAutorizar();
        }

        internal bool DeveAtualizarSituacaoAposAssinatura()
        {
            return new[] { ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA, ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA }.Contains(SituacaoValorID)
                && Anexos.Any(a => a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO && a.UsuarioDeveAssinarID.HasValue)
                && Anexos.Where(a => a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO && a.UsuarioDeveAssinarID.HasValue).All(t => t.ProcessoAdmDocumento != null
                    && t.ProcessoAdmDocumento.Assinaturas.Where(ass => ass.SituacaoValorID == ESituacao.ATIVO).All(ass => ass.DataAssinatura.HasValue));
        }

        internal void AtualizarSituacaoAposAssinatura(int usuarioID)
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA, ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA });
            VerificaSeTodosDocumentosForamAssinados();
            if (!EhValido) return;

            ESituacaoDiariaSolicitacao situacao;
            if (SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA)
            {
                GerarSolicitacaoCotacaoDePassagemAutomatica(usuarioID);
                if (!EhValido) return;

                situacao = RoteirosAtivos.Any(x => x.EhMeioDeTransporte(new[] { EMeioTransporte.Aéreo, EMeioTransporte.Ônibus })) ? ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO : ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO;
            }
            else
                situacao = ESituacaoDiariaSolicitacao.AUTORIZADA;

            AtualizarSituacaoGerandoHistorico(situacao, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
        }

        internal void Indeferir(DiariaSolicitacao indeferimentoSolicitacao, int usuarioID)
        {
            VerificaSePodeAutorizarIndeferir();
            if (!EhValido) return;

            JustificativaRejeicaoCorrecao = indeferimentoSolicitacao.JustificativaRejeicaoCorrecao;
            DiariaMotivoID = indeferimentoSolicitacao.DiariaMotivoID ?? 0;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.INDEFERIDO, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
            if (!EhValido) return;

            ValidarIndeferimento();
        }

        internal bool ValidarIndeferimento()
        {
            if (string.IsNullOrEmpty(JustificativaRejeicaoCorrecao))
                AdicionarQuebraDeRegra("Informe a Justificativa!");

            if (DiariaMotivoID == null || DiariaMotivoID <= 0)
                AdicionarQuebraDeRegra("Informe o Motivo da Rejeição!");

            if (SituacaoValorID != ESituacaoDiariaSolicitacao.INDEFERIDO)
                AdicionarQuebraDeRegra("Informe a Situação!");

            return EhValido;
        }

        internal bool ValidarAutorizar()
        {
            if (!DataAtualizacao.HasValue || DataAutorizacao == MinValue)
                AdicionarQuebraDeRegra("Informe a data da autorização!");

            if (DiariaAutorizadorID == null || DiariaAutorizadorID <= 0)
                AdicionarQuebraDeRegra("Informe o diária autorizador!");

            if (UsuarioAutorizadorID == null || UsuarioAutorizadorID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário autorizador!");

            if (SituacaoValorID != ESituacaoDiariaSolicitacao.GERAR_PROCESSO)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (AnexosAtivos.All(x => x.TipoAnexoValorID != ETipoAnexoSolicitacaoDiaria.Solicitação))
                AdicionarQuebraDeRegra("Informe o Anexo II da Solicitação!");

            if (DiariaMotivoID.HasValue)
                AdicionarQuebraDeRegra("Não é permitido informar motivo para autorização!");

            return EhValido;
        }

        private bool VerificaSeJustificativaFoiInformadaNaAutorizacao()
        {
            if (SituacaoValorID == ESituacaoDiariaSolicitacao.BLOQUEADA && string.IsNullOrEmpty(JustificativaAutorizacao))
                AdicionarQuebraDeRegra("Solicitação está BLOQUEADA. Para autorizar a concessão de diaria é obrigatório informar a justificativa!");

            return EhValido;
        }
        private void GerarSolicitacaoCotacaoDePassagemAutomatica(int usuarioID)
        {
            if (!RoteirosAtivos.Any(x => x.EhMeioDeTransporte(new[] { EMeioTransporte.Aéreo, EMeioTransporte.Ônibus }))) return;

            AdicionarCotacao(new DiariaCotacao(usuarioID));
        }
    }
}