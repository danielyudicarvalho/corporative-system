namespace Test.Logic.Builders.Reuniao.Votacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System;

    internal class ReuniaoVotacaoParticipanteBuilder
    {
        private int _reuniaoVotacaoParticipanteID;
        private int _reuniaoVotacaoID;
        private int _reuniaoParticipanteID;
        private EAcaoParticipanteReuniao _acaoValorID;
        private DateTime? _dataVoto;
        private ETipoOpcaoVotoReuniao? _votoValorID;
        private int? _reuniaoVotacaoOpcaoID;
        private ESituacaoReuniaoVotacaoParticipante _situacaoValorID;
        private ReuniaoVotacao _votacao;
        private ReuniaoParticipante _participante;
        private ReuniaoVotacaoOpcao _opcaoVoto;
        private DateTime dataCadastro;

        internal static ReuniaoVotacaoParticipanteBuilder CriarUmNovoParticipanteVotacao()
        {
            return new ReuniaoVotacaoParticipanteBuilder();
        }

        internal ReuniaoVotacaoParticipanteBuilder ComReuniaoVotacaoParticipanteID(int reuniaoVotacaoParticipanteID)
        {
            _reuniaoVotacaoParticipanteID = reuniaoVotacaoParticipanteID;
            return this;
        }

        internal ReuniaoVotacaoParticipanteBuilder ComReuniaoVotacaoID(int reuniaoVotacaoID)
        {
            _reuniaoVotacaoID = reuniaoVotacaoID;
            return this;
        }

        internal ReuniaoVotacaoParticipanteBuilder ComVotacao(ReuniaoVotacao votacao)
        {
            _votacao = votacao;
            _reuniaoVotacaoID = votacao.ReuniaoVotacaoID;
            return this;
        }

        internal ReuniaoVotacaoParticipanteBuilder ComReuniaoParticipanteID(int reuniaoParticipanteID)
        {
            _reuniaoParticipanteID = reuniaoParticipanteID;
            return this;
        }

        internal ReuniaoVotacaoParticipanteBuilder ComParticipante(ReuniaoParticipante participante)
        {
            _participante = participante;
            _reuniaoParticipanteID = participante.ReuniaoParticipanteID;
            return this;
        }

        internal ReuniaoVotacaoParticipanteBuilder ComDataVoto(DateTime dataVoto)
        {
            _dataVoto = dataVoto;
            return this;
        }

        internal ReuniaoVotacaoParticipanteBuilder ComTipoOpcaoVoto(ETipoOpcaoVotoReuniao votoValorID)
        {
            _votoValorID = votoValorID;
            return this;
        }

        internal ReuniaoVotacaoParticipanteBuilder ComSituacao(ESituacaoReuniaoVotacaoParticipante situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReuniaoVotacaoParticipanteBuilder ComAcao(EAcaoParticipanteReuniao acaoValorID)
        {
            _acaoValorID = acaoValorID;
            return this;
        }

        internal ReuniaoVotacaoParticipanteBuilder ComReuniaoVotacaoOpcaoID(int reuniaoVotacaoOpcaoID)
        {
            _reuniaoVotacaoOpcaoID = reuniaoVotacaoOpcaoID;
            return this;
        }

        internal ReuniaoVotacaoParticipanteBuilder ComOpcaoVoto(ReuniaoVotacaoOpcao opcaoVoto)
        {
            _opcaoVoto = opcaoVoto;
            _reuniaoVotacaoOpcaoID = opcaoVoto.ReuniaoVotacaoOpcaoID;
            return this;
        }

        internal ReuniaoVotacaoParticipanteBuilder ComDataCadastro()
        {
            dataCadastro = DateTime.Now;
            return this;
        }


        internal ReuniaoVotacaoParticipante Criar()
        {
            return new ReuniaoVotacaoParticipante
            {
                DataVoto = _dataVoto,
                Participante = _participante,
                ReuniaoParticipanteID = _reuniaoParticipanteID,
                ReuniaoVotacaoID = _reuniaoVotacaoID,
                ReuniaoVotacaoParticipanteID = _reuniaoVotacaoParticipanteID,
                SituacaoValorID = _situacaoValorID,
                Votacao = _votacao,
                VotoValorID = _votoValorID,
                AcaoValorID = _acaoValorID,
                ReuniaoVotacaoOpcaoID = _reuniaoVotacaoOpcaoID,
                OpcaoVoto = _opcaoVoto,
                DataCadastro = dataCadastro
            };
        }
    }
}