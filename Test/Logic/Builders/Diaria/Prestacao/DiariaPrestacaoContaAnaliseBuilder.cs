namespace Test.Logic.Builders.Diaria.Prestacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Entities.Diaria.PrestacaoConta;
    using System.Collections.Generic;

    public class DiariaPrestacaoContaAnaliseBuilder
    {
        private int _diariaPrestacaoContaAnaliseID;
        private int _diariaPrestacaoContaID;
        private bool _possuiComprovanteDevolucaoValor;
        private string _justificativa;
        private string _observacao;
        private ESituacaoDiariaPrestacaoContaAnalise _situacaoValorID;
        private DiariaPrestacaoConta _prestacaoConta;
        private readonly List<DiariaMotivo> _motivos = new List<DiariaMotivo>();

        public static DiariaPrestacaoContaAnaliseBuilder CriarUmaNovaDiariaPrestacaoContaAnalise()
        {
            return new DiariaPrestacaoContaAnaliseBuilder();
        }

        public DiariaPrestacaoContaAnaliseBuilder ComDiariaPrestacaoContaAnaliseID(int diariaPrestacaoContaAnaliseID)
        {
            _diariaPrestacaoContaAnaliseID = diariaPrestacaoContaAnaliseID;
            return this;
        }

        public DiariaPrestacaoContaAnaliseBuilder ComDiariaPrestacaoContaID(int diariaPrestacaoContaID)
        {
            _diariaPrestacaoContaID = diariaPrestacaoContaID;
            return this;
        }

        public DiariaPrestacaoContaAnaliseBuilder ComPrestacaoConta(DiariaPrestacaoConta prestacaoConta)
        {
            _prestacaoConta = prestacaoConta;
            _diariaPrestacaoContaID = prestacaoConta.DiariaPrestacaoContaID;
            return this;
        }

        public DiariaPrestacaoContaAnaliseBuilder PossuindoComprovanteDeDevolucaoDeValor()
        {
            _possuiComprovanteDevolucaoValor = true;
            return this;
        }

        public DiariaPrestacaoContaAnaliseBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        public DiariaPrestacaoContaAnaliseBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        public DiariaPrestacaoContaAnaliseBuilder ComSituacao(ESituacaoDiariaPrestacaoContaAnalise situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaPrestacaoContaAnaliseBuilder AdicionarMotivo(DiariaMotivo motivo)
        {
            _motivos.Add(motivo);
            return this;
        }

        public DiariaPrestacaoContaAnalise Criar()
        {
            return new DiariaPrestacaoContaAnalise
            {
                DiariaPrestacaoContaAnaliseID = _diariaPrestacaoContaAnaliseID,
                DiariaPrestacaoContaID = _diariaPrestacaoContaID,
                Justificativa = _justificativa,
                Observacao = _observacao,
                PossuiComprovanteDevolucaoValor = _possuiComprovanteDevolucaoValor,
                PrestacaoConta = _prestacaoConta,
                SituacaoValorID = _situacaoValorID,
                Motivos = _motivos
            };
        }
    }
}