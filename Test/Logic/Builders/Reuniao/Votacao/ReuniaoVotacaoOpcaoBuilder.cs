namespace Test.Logic.Builders.Reuniao.Votacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System.Collections.Generic;

    internal class ReuniaoVotacaoOpcaoBuilder
    {
        private int _reuniaoVotacaoOpcaoID;
        private int _reuniaoVotacaoID;
        private string _descricao;
        private int? _qtdVoto;
        private EResultadoVotacao? _resultadoVotacaoValorID;
        private ESituacaoReuniaoVotacaoOpcao _situacaoValorID;
        private ReuniaoVotacao _votacao;
        private readonly List<ReuniaoVotacaoParticipante> _participantes = new List<ReuniaoVotacaoParticipante>();

        internal static ReuniaoVotacaoOpcaoBuilder CriarUmaNovaOpcao()
        {
            return new ReuniaoVotacaoOpcaoBuilder();
        }

        internal ReuniaoVotacaoOpcaoBuilder ComReuniaoVotacaoOpcaoID(int reuniaoVotacaoOpcaoID)
        {
            _reuniaoVotacaoOpcaoID = reuniaoVotacaoOpcaoID;
            return this;
        }

        internal ReuniaoVotacaoOpcaoBuilder ComReuniaoVotacaoID(int reuniaoVotacaoID)
        {
            _reuniaoVotacaoID = reuniaoVotacaoID;
            return this;
        }

        internal ReuniaoVotacaoOpcaoBuilder ComVotacao(ReuniaoVotacao votacao)
        {
            _votacao = votacao;
            _reuniaoVotacaoID = votacao.ReuniaoVotacaoID;
            return this;
        }

        internal ReuniaoVotacaoOpcaoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ReuniaoVotacaoOpcaoBuilder ComQuantidadeVoto(int qtdVoto)
        {
            _qtdVoto = qtdVoto;
            return this;
        }

        internal ReuniaoVotacaoOpcaoBuilder ComResultadoVotacao(EResultadoVotacao resultadoVotacaoValorID)
        {
            _resultadoVotacaoValorID = resultadoVotacaoValorID;
            return this;
        }

        internal ReuniaoVotacaoOpcaoBuilder ComSituacao(ESituacaoReuniaoVotacaoOpcao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReuniaoVotacaoOpcaoBuilder AdicionarParticipante(ReuniaoVotacaoParticipante participante)
        {
            _participantes.Add(participante);
            return this;
        }

        internal ReuniaoVotacaoOpcao Criar()
        {
            return new ReuniaoVotacaoOpcao
            {
                ReuniaoVotacaoID = _reuniaoVotacaoID,
                ReuniaoVotacaoOpcaoID = _reuniaoVotacaoOpcaoID,
                SituacaoValorID = _situacaoValorID,
                Votacao = _votacao,
                Descricao = _descricao,
                QtdVoto = _qtdVoto,
                Participantes = _participantes,
                ResultadoVotacaoValorID = _resultadoVotacaoValorID
            };
        }
    }
}