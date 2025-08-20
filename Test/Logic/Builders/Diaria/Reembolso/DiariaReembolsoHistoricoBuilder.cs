namespace Test.Logic.Builders.Diaria.Reembolso
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria.Reembolso;
    using System;

    internal class DiariaReembolsoHistoricoBuilder
    {
        private int _diariaReembolsoHistoricoID;
        private int _diariaReembolsoID;
        private EAcaoDiariaReembolso _acaoValorID;
        private ESituacaoDiariaReembolso _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private DiariaReembolso _reembolso;

        internal static DiariaReembolsoHistoricoBuilder CriarUmaNovaDiariaReembolsoHistorico()
        {
            return new DiariaReembolsoHistoricoBuilder();
        }

        internal DiariaReembolsoHistoricoBuilder ComDiariaReembolsoHistoricoID(int diariaReembolsoHistoricoID)
        {
            _diariaReembolsoHistoricoID = diariaReembolsoHistoricoID;
            return this;
        }

        internal DiariaReembolsoHistoricoBuilder ComDiariaReembolsoID(int diariaReembolsoID)
        {
            _diariaReembolsoID = diariaReembolsoID;
            return this;
        }

        internal DiariaReembolsoHistoricoBuilder ComReembolso(DiariaReembolso reembolso)
        {
            _reembolso = reembolso;
            _diariaReembolsoID = reembolso.DiariaReembolsoID;
            return this;
        }

        internal DiariaReembolsoHistoricoBuilder ComAcao(EAcaoDiariaReembolso acaoValorID)
        {
            _acaoValorID = acaoValorID;
            return this;
        }

        internal DiariaReembolsoHistoricoBuilder ComSituacao(ESituacaoDiariaReembolso situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaReembolsoHistoricoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaReembolsoHistoricoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaReembolsoHistorico Criar()
        {
            return new DiariaReembolsoHistorico
            {
                DataCadastro = _dataCadastro,
                DiariaReembolsoHistoricoID = _diariaReembolsoHistoricoID,
                DiariaReembolsoID = _diariaReembolsoID,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                Reembolso = _reembolso,
                AcaoValorID = _acaoValorID
            };
        }
    }
}