namespace Test.Logic.Builders.Cadastro
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Domain.Logic.Entities.Processo.Administrativo;
    using System.Collections.Generic;

    internal class ProtocoloBuilder
    {
        private long _protocoloID;
        private string _numeroProtocolo;
        private string _tipo;
        private long? _protocoloPaiID;
        private ETipoProtocolo _tipoProtocoloValorID;
        private Protocolo _protocoloPai;
        private readonly List<Protocolo> _protocolosFilhos = new List<Protocolo>();
        private readonly List<ComunicadoFiscalizacao> _comunicados = new List<ComunicadoFiscalizacao>();
        private readonly List<AutoInfracao> _autosDeInfracao = new List<AutoInfracao>();
        private readonly List<ProcessoAdministrativo> _processosAdministrativos = new List<ProcessoAdministrativo>();

        internal static ProtocoloBuilder CriarUmNovoProtocolo()
        {
            return new ProtocoloBuilder();
        }

        internal ProtocoloBuilder ComProtocoloID(long protocoloID)
        {
            _protocoloID = protocoloID;
            return this;
        }

        internal ProtocoloBuilder ComNumeroProtocolo(string numeroProtocolo)
        {
            _numeroProtocolo = numeroProtocolo;
            return this;
        }

        internal ProtocoloBuilder ComTipo(string tipo)
        {
            _tipo = tipo;
            return this;
        }

        internal ProtocoloBuilder ComTipoProtocolo(ETipoProtocolo tipoProtocoloValorID)
        {
            _tipo = Funcoes.DescricaoEnum(tipoProtocoloValorID);
            _tipoProtocoloValorID = tipoProtocoloValorID;
            return this;
        }

        internal ProtocoloBuilder ComProtocoloPaiID(long protocoloPaiID)
        {
            _protocoloPaiID = protocoloPaiID;
            return this;
        }

        internal ProtocoloBuilder ComProtocoloID(Protocolo protocoloPai)
        {
            _protocoloPai = protocoloPai;
            _protocoloPaiID = protocoloPai.ProtocoloID;
            return this;
        }

        internal Protocolo Criar()
        {
            return new Protocolo
            {
                NumeroProtocolo = _numeroProtocolo,
                ProtocoloID = _protocoloID,
                ProtocoloPai = _protocoloPai,
                Comunicados = _comunicados,
                AutosDeInfracao = _autosDeInfracao,
                ProcessosAdministrativos = _processosAdministrativos,
                ProtocoloPaiID = _protocoloPaiID,
                ProtocolosFilhos = _protocolosFilhos,
                Tipo = _tipo,
                TipoProtocoloValorID = _tipoProtocoloValorID
            };
        }
    }
}