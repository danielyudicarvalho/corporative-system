namespace Test.Logic.Builders.Reuniao.Pauta
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Agenda;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System.Collections.Generic;

    internal class ReuniaoPautaBuilder
    {
        private int _reuniaoPautaID;
        private int _agendaReuniaoID;
        private int? _reuniaoConvocacaoValidaID;
        private int? _reuniaoValidaID;
        private ESituacaoReuniaoPauta _situacaoValorID;
        private AgendaReuniao _agenda;
        private ReuniaoConvocacao _convocacaoValida;
        private Reuniao _reuniaoValida;
        private readonly List<ReuniaoPautaItem> _itens = new List<ReuniaoPautaItem>();
        private List<ReuniaoConvocacao> _convocacoes = new List<ReuniaoConvocacao>();
        private List<Reuniao> _reunioes = new List<Reuniao>();

        internal static ReuniaoPautaBuilder CriarUmaNovaPauta()
        {
            return new ReuniaoPautaBuilder();
        }

        internal ReuniaoPautaBuilder ComReuniaoPautaID(int reuniaoPautaID)
        {
            _reuniaoPautaID = reuniaoPautaID;
            return this;
        }

        internal ReuniaoPautaBuilder ComAgendaReuniaoID(int agendaReuniaoID)
        {
            _agendaReuniaoID = agendaReuniaoID;
            return this;
        }

        internal ReuniaoPautaBuilder ComAgendaReuniao(AgendaReuniao agenda)
        {
            _agenda = agenda;
            _agendaReuniaoID = agenda.AgendaReuniaoID;
            return this;
        }

        internal ReuniaoPautaBuilder ComReuniaoConvocacaoValidaID(int reuniaoConvocacaoValidaID)
        {
            _reuniaoConvocacaoValidaID = reuniaoConvocacaoValidaID;
            return this;
        }

        internal ReuniaoPautaBuilder ComConvocacaoValida(ReuniaoConvocacao convocacaoValida)
        {
            _convocacaoValida = convocacaoValida;
            _reuniaoConvocacaoValidaID = convocacaoValida.ReuniaoConvocacaoID;
            return this;
        }

        internal ReuniaoPautaBuilder ComReuniaoValidaID(int reuniaoValidaID)
        {
            _reuniaoValidaID = reuniaoValidaID;
            return this;
        }

        internal ReuniaoPautaBuilder ComReuniaoValida(Reuniao reuniaoValida)
        {
            _reuniaoValida = reuniaoValida;
            _reuniaoValidaID = reuniaoValida.ReuniaoID;
            return this;
        }

        internal ReuniaoPautaBuilder ComSituacao(ESituacaoReuniaoPauta situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReuniaoPautaBuilder AdicionarItem(ReuniaoPautaItem item)
        {
            _itens.Add(item);
            return this;
        }

        internal ReuniaoPautaBuilder AdicionarConvocacao(ReuniaoConvocacao convocacao)
        {
            _convocacoes.Add(convocacao);
            return this;
        }

        internal ReuniaoPautaBuilder AdicionarReuniao(Reuniao reuniao)
        {
            _reunioes.Add(reuniao);
            return this;
        }

        internal ReuniaoPauta Criar()
        {
            return new ReuniaoPauta
            {
                Agenda = _agenda,
                AgendaReuniaoID = _agendaReuniaoID,
                Itens = _itens,
                ReuniaoPautaID = _reuniaoPautaID,
                SituacaoValorID = _situacaoValorID,
                ConvocacaoValida = _convocacaoValida,
                ReuniaoConvocacaoValidaID = _reuniaoConvocacaoValidaID,
                ReuniaoValida = _reuniaoValida,
                ReuniaoValidaID = _reuniaoValidaID,
                Reunioes = _reunioes
            };
        }
    }
}