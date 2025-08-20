namespace Test.Logic.Builders.Diaria.Solicitacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Entities.Reuniao.Agenda;
    using System;

    internal class DiariaSolicitacaoHistoricoBuilder
    {
        private int _diariaSolicitacaoHistoricoID;
        private int _diariaSolicitacaoID;
        private string _nome;
        private ETipoBeneficiario _tipoBeneficiarioValorID;
        private ETipoParticipacao _tipoParticipacaoValorID;
        private DateTime? _dataInicioEvento;
        private DateTime? _dataFimEvento;
        private bool? _valorEventoPagoCrea;
        private decimal? _valorEvento;
        private int? _agendaReuniaoID;
        private string _objetivo;
        private string _justificativa;
        private ETipoDiariaMotivo _motivoRejeicaoValorID;
        private string _justificativaRejeicaoCorrecao;
        private EAcaoDiariaSolicitacao _acaoValorID;
        private ESituacaoDiariaSolicitacao _situacaoValorID;
        private DiariaSolicitacao _solicitacao;
        private AgendaReuniao _agendaReuniao;

        internal static DiariaSolicitacaoHistoricoBuilder CriarUmaNovaDiariaSolicitacao()
        {
            return new DiariaSolicitacaoHistoricoBuilder();
        }

        internal DiariaSolicitacaoHistoricoBuilder ComDiariaSolicitacaoHistoricoID(int diariaSolicitacaoHistoricoID)
        {
            _diariaSolicitacaoHistoricoID = diariaSolicitacaoHistoricoID;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComDiariaSolicitacaoID(int diariaSolicitacaoID)
        {
            _diariaSolicitacaoID = diariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComSolicitacao(DiariaSolicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            _diariaSolicitacaoID = solicitacao.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComTipoBeneficiario(ETipoBeneficiario tipoBeneficiarioValorID)
        {
            _tipoBeneficiarioValorID = tipoBeneficiarioValorID;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComTipoParticipacao(ETipoParticipacao tipoParticipacaoValorID)
        {
            _tipoParticipacaoValorID = tipoParticipacaoValorID;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComDataInicioEvento(DateTime dataInicioEvento)
        {
            _dataInicioEvento = dataInicioEvento;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComDataFimEvento(DateTime dataFimEvento)
        {
            _dataFimEvento = dataFimEvento;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComValorEventoPagoCrea()
        {
            _valorEventoPagoCrea = true;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComValorEvento(decimal valorEvento)
        {
            _valorEvento = valorEvento;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComAgendaReuniaoID(int agendaReuniaoID)
        {
            _agendaReuniaoID = agendaReuniaoID;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComAgendaReuniao(AgendaReuniao agendaReuniao)
        {
            _agendaReuniao = agendaReuniao;
            _agendaReuniaoID = agendaReuniao.AgendaReuniaoID;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComObjetivo(string objetivo)
        {
            _objetivo = objetivo;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComMotivoRejeicao(ETipoDiariaMotivo motivoRejeicaoValorID)
        {
            _motivoRejeicaoValorID = motivoRejeicaoValorID;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComJustificativaRejeicaoCorrecao(string justificativaRejeicaoCorrecao)
        {
            _justificativaRejeicaoCorrecao = justificativaRejeicaoCorrecao;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComAcao(EAcaoDiariaSolicitacao passoValorID)
        {
            _acaoValorID = passoValorID;
            return this;
        }

        internal DiariaSolicitacaoHistoricoBuilder ComSituacao(ESituacaoDiariaSolicitacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaSolicitacaoHistorico Criar()
        {
            return new DiariaSolicitacaoHistorico
            {
                AcaoValorID = _acaoValorID,
                AgendaReuniao = _agendaReuniao,
                AgendaReuniaoID = _agendaReuniaoID,
                DataFimEvento = _dataFimEvento,
                DataInicioEvento = _dataInicioEvento,
                DiariaSolicitacaoID = _diariaSolicitacaoID,
                DiariaSolicitacaoHistoricoID = _diariaSolicitacaoHistoricoID,
                Justificativa = _justificativa,
                JustificativaRejeicaoCorrecao = _justificativaRejeicaoCorrecao,
                MotivoRejeicaoValorID = _motivoRejeicaoValorID,
                Objetivo = _objetivo,
                SituacaoValorID = _situacaoValorID,
                Solicitacao = _solicitacao,
                TipoBeneficiarioValorID = _tipoBeneficiarioValorID,
                TipoParticipacaoValorID = _tipoParticipacaoValorID,
                ValorEvento = _valorEvento,
                ValorEventoPagoCrea = _valorEventoPagoCrea,
                Nome = _nome
            };
        }
    }
}