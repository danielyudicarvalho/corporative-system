namespace Test.Logic.Builders.Art
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using System;

    internal class FinalidadeArtBuilder
    {
        private int _finalidadeArtID;
        private int _codigoCONFEA;
        private string _descricao;
        private ESituacaoFinalidadeArt _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;

        internal static FinalidadeArtBuilder CriarUmaNovaFinalidadeArt()
        {
            return new FinalidadeArtBuilder();
        }

        internal FinalidadeArtBuilder ComFinalidadeArtID(int finalidadeArtID)
        {
            _finalidadeArtID = finalidadeArtID;
            return this;
        }

        internal FinalidadeArtBuilder ComCodigoCONFEA(int codigoCONFEA)
        {
            _codigoCONFEA = codigoCONFEA;
            return this;
        }

        internal FinalidadeArtBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal FinalidadeArtBuilder ComSituacao(ESituacaoFinalidadeArt situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal FinalidadeArtBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal FinalidadeArtBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal FinalidadeArtBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal FinalidadeArtBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal FinalidadeArt Criar()
        {
            return new FinalidadeArt
            {
                CodigoCONFEA = _codigoCONFEA,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                Descricao = _descricao,
                FinalidadeArtID = _finalidadeArtID,
                SituacaoValorID = _situacaoValorID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}