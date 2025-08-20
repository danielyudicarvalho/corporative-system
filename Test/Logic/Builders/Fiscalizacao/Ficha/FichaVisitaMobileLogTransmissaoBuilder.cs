namespace Test.Logic.Builders.Fiscalizacao.Ficha
{
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System;

    internal class FichaVisitaMobileLogTransmissaoBuilder
    {
        private int _fichaVisitaMobileLogTransmissaoID;
        private string _identificacaoFichaVisita;
        private string _dados;
        private string _versao;
        private DateTime _data;
        private int _usuarioTransmissaoID;

        internal static FichaVisitaMobileLogTransmissaoBuilder CriarUmNovoLog()
        {
            return new FichaVisitaMobileLogTransmissaoBuilder();
        }

        internal FichaVisitaMobileLogTransmissaoBuilder ComFichaVisitaMobileLogTransmissaoID(int fichaVisitaMobileLogTransmissaoID)
        {
            _fichaVisitaMobileLogTransmissaoID = fichaVisitaMobileLogTransmissaoID;
            return this;
        }

        internal FichaVisitaMobileLogTransmissaoBuilder ComIdentificacaoFichaVisita(string identificacaoFichaVisita)
        {
            _identificacaoFichaVisita = identificacaoFichaVisita;
            return this;
        }

        internal FichaVisitaMobileLogTransmissaoBuilder ComDados(string dados)
        {
            _dados = dados;
            return this;
        }

        internal FichaVisitaMobileLogTransmissaoBuilder ComVersao(string versao)
        {
            _versao = versao;
            return this;
        }

        internal FichaVisitaMobileLogTransmissaoBuilder ComData(DateTime data)
        {
            _data = data;
            return this;
        }

        internal FichaVisitaMobileLogTransmissaoBuilder ComUsuarioTransmissaoID(int usuarioTransmissaoID)
        {
            _usuarioTransmissaoID = usuarioTransmissaoID;
            return this;
        }

        internal FichaVisitaMobileLogTransmissao Criar()
        {
            return new FichaVisitaMobileLogTransmissao
            {
                FichaVisitaMobileLogTransmissaoID = _fichaVisitaMobileLogTransmissaoID,
                IdentificacaoFichaVisita = _identificacaoFichaVisita,
                Data = _data,
                Dados = _dados,
                UsuarioTransmissaoID = _usuarioTransmissaoID,
                Versao = _versao
            };
        }
    }
}