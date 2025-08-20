namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;

    internal class FeriadoAnoBuilder
    {
        private int _feriadoAnoID;
        private int _feriadoID;
        private int _ano;
        private int _dia;
        private EMes _mes;
        private string _justificativa;
        private ESituacaoFeriadoAno _situacaoValorID;
        private Feriado _feriado;

        internal static FeriadoAnoBuilder CriarUmNovoFeriadoAno()
        {
            return new FeriadoAnoBuilder();
        }

        internal FeriadoAnoBuilder ComFeriadoAnoID(int feriadoAnoID)
        {
            _feriadoAnoID = feriadoAnoID;
            return this;
        }

        internal FeriadoAnoBuilder ComFeriadoID(int feriadoID)
        {
            _feriadoID = feriadoID;
            return this;
        }

        internal FeriadoAnoBuilder ComFeriado(Feriado feriado)
        {
            _feriado = feriado;
            _feriadoID = feriado.FeriadoID;
            return this;
        }

        internal FeriadoAnoBuilder ComAno(int ano)
        {
            _ano = ano;
            return this;
        }

        internal FeriadoAnoBuilder ComDia(int dia)
        {
            _dia = dia;
            return this;
        }

        internal FeriadoAnoBuilder ComMes(EMes mes)
        {
            _mes = mes;
            return this;
        }

        internal FeriadoAnoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal FeriadoAnoBuilder ComSituacao(ESituacaoFeriadoAno situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal FeriadoAno Criar()
        {
            return new FeriadoAno
            {
                Ano = _ano,
                Dia = _dia,
                Feriado = _feriado,
                FeriadoAnoID = _feriadoAnoID,
                FeriadoID = _feriadoID,
                Justificativa = _justificativa,
                Mes = _mes,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}