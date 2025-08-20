namespace Test.Logic.Builders.Diaria.Cotacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Entities.Diaria.Cotacao;
    using System;

    internal class DiariaCotacaoHistoricoBuilder
    {
        private int _diariaCotacaoHistoricoID;
        private int _diariaCotacaoID;
        private EAcaoDiariaCotacao _acaoValorID;
        private string _justificativa;
        private ESituacaoDiariaCotacao? _situacaoValorID;
        private int? _diariaMotivoID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private DiariaCotacao _cotacao;
        private DiariaMotivo _motivo;

        internal static DiariaCotacaoHistoricoBuilder CriarUmaNovaDiariaCotacaoHistorico()
        {
            return new DiariaCotacaoHistoricoBuilder();
        }

        internal DiariaCotacaoHistoricoBuilder ComDiariaCotacaoHistoricoID(int diariaCotacaoHistoricoID)
        {
            _diariaCotacaoHistoricoID = diariaCotacaoHistoricoID;
            return this;
        }

        internal DiariaCotacaoHistoricoBuilder ComDiariaCotacaoID(int diariaCotacaoID)
        {
            _diariaCotacaoID = diariaCotacaoID;
            return this;
        }

        internal DiariaCotacaoHistoricoBuilder ComCotacao(DiariaCotacao cotacao)
        {
            _cotacao = cotacao;
            _diariaCotacaoID = cotacao.DiariaCotacaoID;
            return this;
        }

        internal DiariaCotacaoHistoricoBuilder ComAcao(EAcaoDiariaCotacao acaoValorID)
        {
            _acaoValorID = acaoValorID;
            return this;
        }

        internal DiariaCotacaoHistoricoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal DiariaCotacaoHistoricoBuilder ComSituacao(ESituacaoDiariaCotacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaCotacaoHistoricoBuilder ComDiariaMotivoID(int diariaMotivoID)
        {
            _diariaMotivoID = diariaMotivoID;
            return this;
        }

        internal DiariaCotacaoHistoricoBuilder ComMotivo(DiariaMotivo motivo)
        {
            _motivo = motivo;
            _diariaMotivoID = motivo.DiariaMotivoID;
            return this;
        }

        internal DiariaCotacaoHistoricoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaCotacaoHistoricoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaCotacaoHistorico Criar()
        {
            return new DiariaCotacaoHistorico
            {
                AcaoValorID = _acaoValorID,
                SituacaoValorID = _situacaoValorID,
                Cotacao = _cotacao,
                DataCadastro = _dataCadastro,
                DiariaCotacaoHistoricoID = _diariaCotacaoHistoricoID,
                DiariaCotacaoID = _diariaCotacaoID,
                DiariaMotivoID = _diariaMotivoID,
                Justificativa = _justificativa,
                Motivo = _motivo,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}