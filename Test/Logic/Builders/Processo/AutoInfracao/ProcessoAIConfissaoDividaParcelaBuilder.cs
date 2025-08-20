using System.Collections.Generic;
using Domain.Logic.Entities.Financeiro.Boleto;

namespace Test.Logic.Builders.Processo.AutoInfracao
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Processo.AutoInfracao.Confissao;
    using Domain.Logic.Entities.Financeiro;

    internal class ProcessoAIConfissaoDividaParcelaBuilder
    {
        private int _processoAIConfissaoDividaParcelaID;
        private int _processoAIConfissaoDividaID;
        private int? _parcelaSubstitutaID;
        private int _numero;
        private decimal _valor;
        private DateTime _dataVencimento;
        private decimal _valorPago;
        private DateTime? _dataPagamento;
        private string _nossoNumero;
        private int? _boletoID;
        private ESituacaoProcessoAIConfissaoDivida _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private ProcessoAIConfissaoDivida _processoAIConfissaoDivida;
        private Boleto _boleto;
        private readonly List<Guia> _guias = new  List<Guia>();

        internal static ProcessoAIConfissaoDividaParcelaBuilder CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
        {
            return new ProcessoAIConfissaoDividaParcelaBuilder();
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComProcessoAIConfissaoDividaParcelaID(int processoAIConfissaoDividaParcelaID)
        {
            _processoAIConfissaoDividaParcelaID = processoAIConfissaoDividaParcelaID;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComProcessoAIConfissaoDividaID(int processoAIConfissaoDividaID)
        {
            _processoAIConfissaoDividaID = processoAIConfissaoDividaID;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComProcessoAIConfissaoDivida(ProcessoAIConfissaoDivida processoAIConfissaoDivida)
        {
            _processoAIConfissaoDivida = processoAIConfissaoDivida;
            _processoAIConfissaoDividaID = processoAIConfissaoDivida.ProcessoAIConfissaoDividaID;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComParcelaSubstitutaID(int parcelaSubstitutaID)
        {
            _parcelaSubstitutaID = parcelaSubstitutaID;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComNumero(int numero)
        {
            _numero = numero;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComDataVencimento(DateTime dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComNossoNumero(string nossoNumero)
        {
            _nossoNumero = nossoNumero;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComBoletoID(int boletoID)
        {
            _boletoID = boletoID;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComBoleto(Boleto boleto)
        {
            _boleto = boleto;
            _boletoID = boleto.BoletoID;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComValorPago(decimal valorPago)
        {
            _valorPago = valorPago;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder ComDataPagamento(DateTime dataPagamento)
        {
            _dataPagamento = dataPagamento;
            return this;
        }

        internal ProcessoAIConfissaoDividaParcelaBuilder AdicionarGuia(Guia guia)
        {
            _guias.Add(guia); 
            return this;
        }

        internal ProcessoAIConfissaoDividaParcela Criar()
        {
            return new ProcessoAIConfissaoDividaParcela
            {
                ProcessoAIConfissaoDividaParcelaID = _processoAIConfissaoDividaParcelaID,
                ProcessoAIConfissaoDividaID = _processoAIConfissaoDividaID,
                ConfissaoDivida = _processoAIConfissaoDivida,
                ParcelaSubstitutaID = _parcelaSubstitutaID,
                Numero = _numero,
                Valor = _valor,
                DataVencimento = _dataVencimento,
                ValorPago = _valorPago,
                DataPagamento = _dataPagamento,
                NossoNumero = _nossoNumero,
                BoletoID = _boletoID,
                Boleto = _boleto,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                DataAtualizacao = _dataAtualizacao,
                Guias = _guias
            };
        }
    }
}
