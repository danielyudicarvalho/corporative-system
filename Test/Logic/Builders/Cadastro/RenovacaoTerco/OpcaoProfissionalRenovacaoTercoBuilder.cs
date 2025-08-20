namespace Test.Logic.Builders.Cadastro.RenovacaoTerco
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;

    internal class OpcaoProfissionalRenovacaoTercoBuilder
    {
        private int _opcaoProfissionalRenovacaoTercoID;
        private int _calendarioRenovacaoTercoID;
        private int? _profissionalTituloRenovacaoTercoID;
        private int _profissionalSistemaID;
        private int? _entidadeClasseCalendarioRenovacaoTercoID;
        private ETipoNaoOptouRenovacaoTerco? _naoOptouValorID;
        private ESituacaoOpcaoRenovacaoTerco _situacaoValorID;
        private long _protocoloID;
        private CalendarioRenovacaoTerco _calendario;
        private ProfissionalSistema _profissionalSistema;
        private ProfissionalTituloRenovacaoTerco _titulo;
        private EntidadeClasseCalendarioRenovacaoTerco _entidadeClasse;
        private Protocolo _protocolo;

        internal static OpcaoProfissionalRenovacaoTercoBuilder CriarUmaNovaOpcao()
        {
            return new OpcaoProfissionalRenovacaoTercoBuilder();
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComOpcaoProfissionalRenovacaoTercoID(int opcaoProfissionalRenovacaoTercoID)
        {
            _opcaoProfissionalRenovacaoTercoID = opcaoProfissionalRenovacaoTercoID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComCalendarioRenovacaoTercoID(int calendarioRenovacaoTercoID)
        {
            _calendarioRenovacaoTercoID = calendarioRenovacaoTercoID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComCalendario(CalendarioRenovacaoTerco calendario)
        {
            _calendario = calendario;
            _calendarioRenovacaoTercoID = calendario.CalendarioRenovacaoTercoID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComProfissionalTituloRenovacaoTercoID(int profissionalTituloRenovacaoTercoID)
        {
            _profissionalTituloRenovacaoTercoID = profissionalTituloRenovacaoTercoID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComTitulo(ProfissionalTituloRenovacaoTerco titulo)
        {
            _titulo = titulo;
            _profissionalTituloRenovacaoTercoID = titulo.ProfissionalTituloRenovacaoTercoID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            _profissionalSistemaID = profissionalSistemaID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComEntidadeClasseCalendarioRenovacaoTercoID(int entidadeClasseCalendarioRenovacaoTercoID)
        {
            _entidadeClasseCalendarioRenovacaoTercoID = entidadeClasseCalendarioRenovacaoTercoID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComEntidadeClasse(EntidadeClasseCalendarioRenovacaoTerco entidadeClasse)
        {
            _entidadeClasse = entidadeClasse;
            _entidadeClasseCalendarioRenovacaoTercoID = entidadeClasse.EntidadeClasseCalendarioRenovacaoTercoID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComProtocoloID(long protocoloID)
        {
            _protocoloID = protocoloID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComProtocolo(Protocolo protocolo)
        {
            _protocolo = protocolo;
            _protocoloID = protocolo.ProtocoloID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComTipoNaoOptou(ETipoNaoOptouRenovacaoTerco naoOptouValorID)
        {
            _naoOptouValorID = naoOptouValorID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTercoBuilder ComSituacao(ESituacaoOpcaoRenovacaoTerco situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal OpcaoProfissionalRenovacaoTerco Criar()
        {
            return new OpcaoProfissionalRenovacaoTerco
            {
                Calendario = _calendario,
                CalendarioRenovacaoTercoID = _calendarioRenovacaoTercoID,
                EntidadeClasse = _entidadeClasse,
                EntidadeClasseCalendarioRenovacaoTercoID = _entidadeClasseCalendarioRenovacaoTercoID,
                NaoOptouValorID = _naoOptouValorID,
                OpcaoProfissionalRenovacaoTercoID = _opcaoProfissionalRenovacaoTercoID,
                ProfissionalSistema = _profissionalSistema,
                ProfissionalSistemaID = _profissionalSistemaID,
                ProfissionalTituloRenovacaoTercoID = _profissionalTituloRenovacaoTercoID,
                Protocolo = _protocolo,
                ProtocoloID = _protocoloID,
                SituacaoValorID = _situacaoValorID,
                Titulo = _titulo
            };
        }
    }
}