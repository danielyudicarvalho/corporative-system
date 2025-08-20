using Domain.Logic.Entities.Anuidade.Poco;

namespace Test.Logic.Builders.Financeiro.Anuidade
{
    using System;

    internal class ParcelarAnuidadeBuilder
    {
        private int _quantidadeDeParcelas { get; set; }
        private decimal _valor { get; set; }
        private DateTime _dataVencimento { get; set; }

        internal static ParcelarAnuidadeBuilder CriarUmParcelamento()
        {
            return new ParcelarAnuidadeBuilder();
        }

        internal ParcelarAnuidadeBuilder ComQuantidadeDeParcelas(int quantidadeDeParcelas)
        {
            _quantidadeDeParcelas = quantidadeDeParcelas;
            return this;
        }

        internal ParcelarAnuidadeBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal ParcelarAnuidadeBuilder ComDataDeVencimento(DateTime dataDeVencimento)
        {
            _dataVencimento = dataDeVencimento;
            return this;
        }

        internal ParcelaAnuidadePoco Criar()
        {
            return new ParcelaAnuidadePoco(_quantidadeDeParcelas, _valor, _dataVencimento);
        }
    }
}