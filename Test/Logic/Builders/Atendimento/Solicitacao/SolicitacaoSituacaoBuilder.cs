namespace Test.Logic.Builders.Atendimento.Solicitacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using System;

    public class SolicitacaoSituacaoBuilder
    {
        private int _solicitacaoSituacaoID;
        private int _solicitacaoID;
        private ESituacaoSolicitacao _situacaoValorID;
        private int _usuarioID;
        private DateTime _dataCadastro;
        private ETipoEntregaDocumento? _tipoEntregaDocumentoValorID;
        private int? _municipioID;

        public static SolicitacaoSituacaoBuilder CriarUmaNovaSolicitacaoSituacaoBuilder()
        {
            return new SolicitacaoSituacaoBuilder();
        }

        public SolicitacaoSituacaoBuilder ComSolicitacaoSituacaoID(int solicitacaoSituacaoID)
        {
            this._solicitacaoSituacaoID = solicitacaoSituacaoID;
            return this;
        }

        public SolicitacaoSituacaoBuilder ComSolicitacaoID(int solicitacaoID)
        {
            this._solicitacaoID = solicitacaoID;
            return this;
        }

        public SolicitacaoSituacaoBuilder ComSituacaoValorID(ESituacaoSolicitacao situacaoValorID)
        {
            this._situacaoValorID = situacaoValorID;
            return this;
        }

        public SolicitacaoSituacaoBuilder ComUsuarioID(int usuarioID)
        {
            this._usuarioID = usuarioID;
            return this;
        }

        public SolicitacaoSituacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this._dataCadastro = dataCadastro;
            return this;
        }

        public SolicitacaoSituacaoBuilder ComTipoEntregaDocumentoValorID(ETipoEntregaDocumento tipoEntregaDocumentoValorID)
        {
            this._tipoEntregaDocumentoValorID = tipoEntregaDocumentoValorID;
            return this;
        }

        public SolicitacaoSituacaoBuilder ComMunicipioID(int municipioID)
        {
            this._municipioID = municipioID;
            return this;
        }

        public SolicitacaoSituacao Criar()
        {
            return new SolicitacaoSituacao
            {
                SolicitacaoSituacaoID = _solicitacaoSituacaoID,
                SolicitacaoID = _solicitacaoID,
                SituacaoValorID = _situacaoValorID,
                UsuarioID = _usuarioID,
                DataCadastro = _dataCadastro,
                TipoEntregaDocumentoValorID = _tipoEntregaDocumentoValorID,
                MunicipioID = _municipioID

            };
        }
    }
}
