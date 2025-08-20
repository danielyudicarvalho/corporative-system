namespace Core.Logic.Financeiro
{
    using System;
    using ConstantTypes;
    using Autenticacao;

    public class AnuidadeProfissionalParcela
    {
        public int AnuidadeProfissionalParcelaID { get; set; }
        public int AnuidadeProfissionalID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public DateTime DataVencimento { get; set; }
        public int NumeroParcela { get; set; }
        public int GuiaID { get; set; }
        public decimal ValorPago { get; set; }
        public DateTime? DataEnvioConfea { get; set; }
        public ESituacaoEnvioRecebimentoConfea SituacaoEnvioConfeaValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual AnuidadeProfissional AnuidadeProfissional { get; set; }
        public virtual Guia Guia { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}