namespace Test.Logic.Builders.Cadastro.RenovacaoTerco
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;

    internal class EntidadeClasseCalendarioRenovacaoTercoBuilder
    {
        private int _entidadeClasseCalendarioRenovacaoTercoID;
        private int _calendarioRenovacaoTercoID;
        private int _entidadeClassePessoaID;
        private ESituacaoEntidadeClasseCalendarioRenovacaoTerco _situacaoValorID;
        private PessoaJuridica _entidadeClasse;
        private CalendarioRenovacaoTerco _calendario;
        private readonly List<OpcaoProfissionalRenovacaoTerco> _opcoes = new List<OpcaoProfissionalRenovacaoTerco>();

        internal static EntidadeClasseCalendarioRenovacaoTercoBuilder CriarUmaNovaEntidadeClasse()
        {
            return new EntidadeClasseCalendarioRenovacaoTercoBuilder();
        }

        internal EntidadeClasseCalendarioRenovacaoTercoBuilder ComEntidadeClasseCalendarioRenovacaoTercoID(int entidadeClasseCalendarioRenovacaoTercoID)
        {
            _entidadeClasseCalendarioRenovacaoTercoID = entidadeClasseCalendarioRenovacaoTercoID;
            return this;
        }

        internal EntidadeClasseCalendarioRenovacaoTercoBuilder ComCalendarioRenovacaoTercoID(int calendarioRenovacaoTercoID)
        {
            _calendarioRenovacaoTercoID = calendarioRenovacaoTercoID;
            return this;
        }

        internal EntidadeClasseCalendarioRenovacaoTercoBuilder ComCalendario(CalendarioRenovacaoTerco calendario)
        {
            _calendario = calendario;
            _calendarioRenovacaoTercoID = calendario.CalendarioRenovacaoTercoID;
            return this;
        }

        internal EntidadeClasseCalendarioRenovacaoTercoBuilder ComEntidadeClassePessoaID(int entidadeClassePessoaID)
        {
            _entidadeClassePessoaID = entidadeClassePessoaID;
            return this;
        }

        internal EntidadeClasseCalendarioRenovacaoTercoBuilder ComEntidadeClasse(PessoaJuridica entidadeClasse)
        {
            _entidadeClasse = entidadeClasse;
            _entidadeClassePessoaID = entidadeClasse.PessoaID;
            return this;
        }

        internal EntidadeClasseCalendarioRenovacaoTercoBuilder ComSituacao(ESituacaoEntidadeClasseCalendarioRenovacaoTerco situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal EntidadeClasseCalendarioRenovacaoTercoBuilder AdicionarOpcao(OpcaoProfissionalRenovacaoTerco opcao)
        {
            _opcoes.Add(opcao);
            return this;
        }

        internal EntidadeClasseCalendarioRenovacaoTerco Criar()
        {
            return new EntidadeClasseCalendarioRenovacaoTerco
            {
                Calendario = _calendario,
                CalendarioRenovacaoTercoID = _calendarioRenovacaoTercoID,
                EntidadeClasse = _entidadeClasse,
                EntidadeClasseCalendarioRenovacaoTercoID = _entidadeClasseCalendarioRenovacaoTercoID,
                EntidadeClassePessoaID = _entidadeClassePessoaID,
                SituacaoValorID = _situacaoValorID,
                Opcoes = _opcoes
            };
        }
    }
}