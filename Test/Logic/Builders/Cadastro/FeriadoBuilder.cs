namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using System.Collections.Generic;

    internal class FeriadoBuilder
    {
        private int _feriadoID;
        private EFeriado _tipoFeriadoValorID;
        private ESituacao _situacaoValorID;
        private int? _dia;
        private EMes? _mes;
        private string _nome;
        private string _observacao;
        private readonly List<FeriadoAno> _feriadosAno = new List<FeriadoAno>();

        internal static FeriadoBuilder CriarUmNovoFeriado()
        {
            return new FeriadoBuilder();
        }

        internal FeriadoBuilder ComFeriadoID(int feriadoID)
        {
            _feriadoID = feriadoID;
            return this;
        }

        internal FeriadoBuilder ComTipo(EFeriado tipoFeriadoValorID)
        {
            _tipoFeriadoValorID = tipoFeriadoValorID;
            return this;
        }

        internal FeriadoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal FeriadoBuilder ComDia(int dia)
        {
            _dia = dia;
            return this;
        }

        internal FeriadoBuilder ComMes(EMes mes)
        {
            _mes = mes;
            return this;
        }

        internal FeriadoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal FeriadoBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal FeriadoBuilder AdicionrFeriadoAno(FeriadoAno feriadoAno)
        {
            _feriadosAno.Add(feriadoAno);
            return this;
        }

        internal Feriado Criar()
        {
            return new Feriado
            {
                Dia = _dia,
                FeriadoID = _feriadoID,
                FeriadosAno = _feriadosAno,
                Mes = _mes,
                Nome = _nome,
                Observacao = _observacao,
                SituacaoValorID = _situacaoValorID,
                TipoFeriadoValorID = _tipoFeriadoValorID
            };
        }
    }
}