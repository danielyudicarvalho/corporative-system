namespace Test.Logic.Builders.GestaoDocumento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using System;

    internal class GeDocNivelAcessoBuilder
    {
        private int _geDocNivelAcessoID;
        private int _geDocID;
        private EGrupoPerfil _grupoPerfilValorID;
        private int? _perfilID;
        private bool _cancelado;
        private ESituacaoGeDocNivelAcesso _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private DateTime? _dataAtualizacao;
        private int? _usuarioAtualizacaoID;
        private GeDoc _documento;
        private Perfil _perfil;

        internal static GeDocNivelAcessoBuilder CriarUmNovoGeDocNivelAcesso()
        {
            return new GeDocNivelAcessoBuilder();
        }

        internal GeDocNivelAcessoBuilder ComGeDocNivelAcessoID(int geDocNivelAcessoID)
        {
            _geDocNivelAcessoID = geDocNivelAcessoID;
            return this;
        }

        internal GeDocNivelAcessoBuilder ComGeDocID(int geDocID)
        {
            _geDocID = geDocID;
            return this;
        }

        internal GeDocNivelAcessoBuilder ComDocumento(GeDoc documento)
        {
            _documento = documento;
            _geDocID = documento.GeDocID;
            return this;
        }

        internal GeDocNivelAcessoBuilder ComGrupoPerfil(EGrupoPerfil grupoPerfilValorID)
        {
            _grupoPerfilValorID = grupoPerfilValorID;
            return this;
        }

        internal GeDocNivelAcessoBuilder ComPerfilID(int perfilID)
        {
            _perfilID = perfilID;
            return this;
        }

        internal GeDocNivelAcessoBuilder ComPerfil(Perfil perfil)
        {
            _perfil = perfil;
            _perfilID = perfil.PerfilID;
            return this;
        }

        internal GeDocNivelAcessoBuilder EstandoCancelado()
        {
            _cancelado = true;
            return this;
        }

        internal GeDocNivelAcessoBuilder ComSituacao(ESituacaoGeDocNivelAcesso situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal GeDocNivelAcessoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal GeDocNivelAcessoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal GeDocNivelAcessoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal GeDocNivelAcessoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal GeDocNivelAcesso Criar()
        {
            return new GeDocNivelAcesso
            {
                Documento = _documento,
                Cancelado = _cancelado,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                GeDocID = _geDocID,
                GeDocNivelAcessoID = _geDocNivelAcessoID,
                GrupoPerfilValorID = _grupoPerfilValorID,
                Perfil = _perfil,
                PerfilID = _perfilID,
                SituacaoValorID = _situacaoValorID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}