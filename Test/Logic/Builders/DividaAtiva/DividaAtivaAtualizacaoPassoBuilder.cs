namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using System;

    internal class DividaAtivaAtualizacaoPassoBuilder
    {
        private int _dividaAtivaAtualizacaoPassoID;
        private int _dividaAtivaID;
        private EPassoDividaAtiva _passoValorID;
        private int _usuarioID;
        private DateTime _data;
        private DividaAtiva _dividaAtiva;
        private Usuario _usuario;

        internal static DividaAtivaAtualizacaoPassoBuilder CriarUmaNovaDividaAtivaAtualizacaoPasso()
        {
            return new DividaAtivaAtualizacaoPassoBuilder();
        }

        internal DividaAtivaAtualizacaoPassoBuilder ComDividaAtivaAtualizacaoPassoID(int dividaAtivaAtualizacaoPassoID)
        {
            _dividaAtivaAtualizacaoPassoID = dividaAtivaAtualizacaoPassoID;
            return this;
        }

        internal DividaAtivaAtualizacaoPassoBuilder ComDividaAtivaID(int dividaAtivaID)
        {
            _dividaAtivaID = dividaAtivaID;
            return this;
        }

        internal DividaAtivaAtualizacaoPassoBuilder ComDividaAtiva(DividaAtiva dividaAtiva)
        {
            _dividaAtiva = dividaAtiva;
            _dividaAtivaID = dividaAtiva.DividaAtivaID;
            return this;
        }

        internal DividaAtivaAtualizacaoPassoBuilder ComPasso(EPassoDividaAtiva passoValorID)
        {
            _passoValorID = passoValorID;
            return this;
        }

        internal DividaAtivaAtualizacaoPassoBuilder ComData(DateTime data)
        {
            _data = data;
            return this;
        }

        internal DividaAtivaAtualizacaoPassoBuilder ComUsuarioID(int usuarioID)
        {
            _usuarioID = usuarioID;
            return this;
        }

        internal DividaAtivaAtualizacaoPassoBuilder ComUsuario(Usuario usuario)
        {
            _usuario = usuario;
            _usuarioID = usuario.UsuarioID;
            return this;
        }

        internal DividaAtivaAtualizacaoPasso Criar()
        {
            return new DividaAtivaAtualizacaoPasso
            {
                DividaAtiva = _dividaAtiva,
                Data = _data,
                DividaAtivaAtualizacaoPassoID = _dividaAtivaAtualizacaoPassoID,
                DividaAtivaID = _dividaAtivaID,
                PassoValorID = _passoValorID,
                Usuario = _usuario,
                UsuarioID = _usuarioID
            };
        }
    }
}