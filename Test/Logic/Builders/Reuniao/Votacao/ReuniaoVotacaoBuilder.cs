namespace Test.Logic.Builders.Reuniao.Votacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System;
    using System.Collections.Generic;

    internal class ReuniaoVotacaoBuilder
    {
        private int _reuniaoVotacaoID;
        private int _reuniaoID;
        private DateTime? _dataInicio;
        private DateTime? _dataFinal;
        private int? _qtdFavoravel;
        private int? _qtdContrario;
        private int? _qtdAbstencao;
        private int? _qtdNaoParticipou;
        private int? _qtdParticipantes;
        private int? _qtdQuorum;
        private int? _reuniaoVotacaoOpcaoMaisVotadaID;
        private ETipoVotacaoReuniao _tipoVotacaoValorID;
        private ESituacaoReuniaoVotacao _situacaoValorID;
        private EResultadoVotacao? resultado;
        private EResultadoVotacao? resultadoFinal;
        private Reuniao _reuniao;
        private ReuniaoVotacaoOpcao _opcaoMaisVotada;
        private readonly List<ReuniaoVotacaoItem> _itens = new List<ReuniaoVotacaoItem>();
        private readonly List<ReuniaoVotacaoParticipante> _participantes = new List<ReuniaoVotacaoParticipante>();
        private readonly List<ReuniaoVotacaoOpcao> _opcoes = new List<ReuniaoVotacaoOpcao>();

        internal static ReuniaoVotacaoBuilder CriarUmaNovaVotacao()
        {
            return new ReuniaoVotacaoBuilder();
        }

        internal ReuniaoVotacaoBuilder ComReuniaoVotacaoID(int reuniaoVotacaoID)
        {
            _reuniaoVotacaoID = reuniaoVotacaoID;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComReuniaoID(int reuniaoID)
        {
            _reuniaoID = reuniaoID;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComReuniao(Reuniao reuniao)
        {
            _reuniao = reuniao;
            _reuniaoID = reuniao.ReuniaoID;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComDataFinal(DateTime dataFinal)
        {
            _dataFinal = dataFinal;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComQtdFavoravel(int qtdFavoravel)
        {
            _qtdFavoravel = qtdFavoravel;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComQtdContrario(int qtdContrario)
        {
            _qtdContrario = qtdContrario;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComQtdAbstencao(int qtdAbstencao)
        {
            _qtdAbstencao = qtdAbstencao;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComQtdNaoParticipou(int qtdNaoParticipou)
        {
            _qtdNaoParticipou = qtdNaoParticipou;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComQtdParticipantes(int qtdParticipantes)
        {
            _qtdParticipantes = qtdParticipantes;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComQtdQuorum(int qtdQuorum)
        {
            _qtdQuorum = qtdQuorum;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComSituacao(ESituacaoReuniaoVotacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComResultado(EResultadoVotacao resultadoVotacao)
        {
            resultado = resultadoVotacao;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComResultadoFinal(EResultadoVotacao resultadoVotacao)
        {
            resultadoFinal = resultadoVotacao;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComTipoVotacao(ETipoVotacaoReuniao tipoVotacaoValorID)
        {
            _tipoVotacaoValorID = tipoVotacaoValorID;
            return this;
        }

        internal ReuniaoVotacaoBuilder AdicionarItem(ReuniaoVotacaoItem item)
        {
            _itens.Add(item);
            return this;
        }

        internal ReuniaoVotacaoBuilder AdicionarParticipante(ReuniaoVotacaoParticipante participante)
        {
            _participantes.Add(participante);
            return this;
        }

        internal ReuniaoVotacaoBuilder ComReuniaoVotacaoOpcaoMaisVotadaID(int reuniaoVotacaoOpcaoMaisVotadaID)
        {
            _reuniaoVotacaoOpcaoMaisVotadaID = reuniaoVotacaoOpcaoMaisVotadaID;
            return this;
        }

        internal ReuniaoVotacaoBuilder ComOpcaoMaisVotada(ReuniaoVotacaoOpcao opcaoMaisVotada)
        {
            _opcaoMaisVotada = opcaoMaisVotada;
            _reuniaoVotacaoOpcaoMaisVotadaID = opcaoMaisVotada.ReuniaoVotacaoOpcaoID;
            return this;
        }

        internal ReuniaoVotacaoBuilder AdicionarOpcao(ReuniaoVotacaoOpcao opcao)
        {
            _opcoes.Add(opcao);
            return this;
        }

        internal ReuniaoVotacao Criar()
        {
            return new ReuniaoVotacao
            {
                DataFinal = _dataFinal,
                DataInicio = _dataInicio,
                ItensVotacao = _itens,
                ParticipantesVotacao = _participantes,
                QtdAbstencao = _qtdAbstencao,
                QtdContrario = _qtdContrario,
                QtdFavoravel = _qtdFavoravel,
                QtdNaoParticipou = _qtdNaoParticipou,
                Reuniao = _reuniao,
                ReuniaoID = _reuniaoID,
                ReuniaoVotacaoID = _reuniaoVotacaoID,
                SituacaoValorID = _situacaoValorID,
                TipoVotacaoValorID = _tipoVotacaoValorID,
                QtdParticipantes = _qtdParticipantes,
                ResultadoVotacaoValorID = resultado,
                ResultadoFinalVotacaoValorID = resultadoFinal,
                QtdQuorum = _qtdQuorum,
                OpcaoMaisVotada = _opcaoMaisVotada,
                ReuniaoVotacaoOpcaoMaisVotadaID = _reuniaoVotacaoOpcaoMaisVotadaID,
                Opcoes = _opcoes
            };
        }
    }
}