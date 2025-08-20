namespace Test.Logic.Builders.Processo.Administrativo
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;

    internal class TipoPublicacaoProcessoAdmBuilder
    {
        private int _tipoPublicacaoProcessoAdmID;
        private string _descricao;
        private ESituacao _situacaoValorID;
        private int _usuarioCadastroID;
        private int? _usuarioAtualizacaoID;
        private DateTime _dataCadastro;
        private DateTime? _dataAtualizacao;

        internal static TipoPublicacaoProcessoAdmBuilder CriarUmNovoTipoPublicacaoProcessoAdm()
        {
            return new TipoPublicacaoProcessoAdmBuilder();
        }

        internal TipoPublicacaoProcessoAdmBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal TipoPublicacaoProcessoAdmBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal TipoPublicacaoProcessoAdmBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal TipoPublicacaoProcessoAdmBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal TipoPublicacaoProcessoAdmBuilder ComTipoPublicacaoProcessoAdmID(int tipoPublicacaoProcessoAdmID)
        {
            _tipoPublicacaoProcessoAdmID = tipoPublicacaoProcessoAdmID;
            return this;
        }

        internal TipoPublicacaoProcessoAdmBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal TipoPublicacaoProcessoAdmBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal TipoPublicacaoProcessoAdm Criar()
        {
            return new TipoPublicacaoProcessoAdm
            {
                Descricao = _descricao,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                SituacaoValorID = _situacaoValorID,
                TipoPublicacaoProcessoAdmID = _tipoPublicacaoProcessoAdmID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}