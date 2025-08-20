namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva;
    using System;

    internal class DividaAtivaCADINHistoricoBuilder
    {
        private int _dividaAtivaCADINHistoricoID;
        private int _dividaAtivaCADINID;
        private EAcaoDividaAtivaCADIN _acaoValorID;
        private ETipoDataCADIN? _tipoDataValorID;
        private DateTime? _data;
        private string _justificativa;
        private DateTime _dataCadastro;
        private int _usuarioID;
        private DividaAtivaCADIN _cadin;

        internal static DividaAtivaCADINHistoricoBuilder CriarUmNovoHistorico()
        {
            return new DividaAtivaCADINHistoricoBuilder();
        }

        internal DividaAtivaCADINHistoricoBuilder ComDividaAtivaCADINHistoricoID(int dividaAtivaCADINHistoricoID)
        {
            _dividaAtivaCADINHistoricoID = dividaAtivaCADINHistoricoID;
            return this;
        }

        internal DividaAtivaCADINHistoricoBuilder ComDividaAtivaCADINID(int dividaAtivaCADINID)
        {
            _dividaAtivaCADINID = dividaAtivaCADINID;
            return this;
        }

        internal DividaAtivaCADINHistoricoBuilder ComCADIN(DividaAtivaCADIN cadin)
        {
            _cadin = cadin;
            _dividaAtivaCADINID = cadin.DividaAtivaCADINID;
            return this;
        }

        internal DividaAtivaCADINHistoricoBuilder ComAcao(EAcaoDividaAtivaCADIN acaoValorID)
        {
            _acaoValorID = acaoValorID;
            return this;
        }

        internal DividaAtivaCADINHistoricoBuilder ComTipoData(ETipoDataCADIN tipoDataValorID)
        {
            _tipoDataValorID = tipoDataValorID;
            return this;
        }

        internal DividaAtivaCADINHistoricoBuilder ComData(DateTime data)
        {
            _data = data;
            return this;
        }

        internal DividaAtivaCADINHistoricoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal DividaAtivaCADINHistoricoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DividaAtivaCADINHistoricoBuilder ComUsuarioID(int usuarioID)
        {
            _usuarioID = usuarioID;
            return this;
        }

        internal DividaAtivaCADINHistorico Criar()
        {
            return new DividaAtivaCADINHistorico
            {
                TipoDataValorID = _tipoDataValorID,
                Data = _data,
                CADIN = _cadin,
                AcaoValorID = _acaoValorID,
                DataCadastro = _dataCadastro,
                DividaAtivaCADINHistoricoID = _dividaAtivaCADINHistoricoID,
                DividaAtivaCADINID = _dividaAtivaCADINID,
                Justificativa = _justificativa,
                UsuarioID = _usuarioID
            };
        }
    }
}