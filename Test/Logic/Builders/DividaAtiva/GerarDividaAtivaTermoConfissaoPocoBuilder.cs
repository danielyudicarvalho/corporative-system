namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.Entities.Poco.DividaAtiva;
    using System;
    using System.Collections.Generic;

    internal class GerarDividaAtivaTermoConfissaoPocoBuilder
    {
        private readonly List<int> _idsProcesso = new List<int>();
        private int? _quantidadeParcelas;
        private string _nossoNumero;
        private string _numeroProtocolo;
        private int? _boletoHonorarioSucumbenciaID;
        private bool _parcelamentoJaRealizado;
        private bool _parcelamentoRealizadoNoSistemaLegado;
        private decimal? _valorTermoConfissao;
        private DateTime? _dataCelebracaoTermoConfissao;
        private readonly List<GerarDividaAtivaTermoConfissaoParcelaPoco> _parcelasSistemaLegado = new List<GerarDividaAtivaTermoConfissaoParcelaPoco>();

        internal static GerarDividaAtivaTermoConfissaoPocoBuilder CriarUmaNovaDividaAtivaTermoConfissaoPoco()
        {
            return new GerarDividaAtivaTermoConfissaoPocoBuilder();
        }

        internal GerarDividaAtivaTermoConfissaoPocoBuilder ComQuantidadeDeParcelas(int quantidadeParcelas)
        {
            _quantidadeParcelas = quantidadeParcelas;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoPocoBuilder ComNossoNumero(string nossoNumero)
        {
            _nossoNumero = nossoNumero;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoPocoBuilder ComNumeroProtocolo(string numeroProtocolo)
        {
            _numeroProtocolo = numeroProtocolo;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoPocoBuilder AdicionarDividaAtivaID(int dividaAtivaID)
        {
            _idsProcesso.Add(dividaAtivaID);
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoPocoBuilder ComBoletoHonorarioSucumbenciaID(int boletoHonorarioSucumbenciaID)
        {
            _boletoHonorarioSucumbenciaID = boletoHonorarioSucumbenciaID;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoPocoBuilder ComValorTermoConfissao(decimal valorTermoConfissao)
        {
            _valorTermoConfissao = valorTermoConfissao;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoPocoBuilder ComDataCelebracaoTermoConfissao(DateTime dataCelebracaoTermoConfissao)
        {
            _dataCelebracaoTermoConfissao = dataCelebracaoTermoConfissao;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoPocoBuilder ComParcelamentoJaRealizado()
        {
            _parcelamentoJaRealizado = true;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoPocoBuilder ComParcelamentoRealizadoNoSistemaLegado()
        {
            _parcelamentoRealizadoNoSistemaLegado = true;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoPocoBuilder AdicionarParcelasSistemaLegado(GerarDividaAtivaTermoConfissaoParcelaPoco parcela)
        {
            _parcelasSistemaLegado.Add(parcela);
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoPoco Criar()
        {
            return new GerarDividaAtivaTermoConfissaoPoco
            {
                NossoNumero = _nossoNumero,
                IdsProcessos = _idsProcesso,
                QuantidadeParcelas = _quantidadeParcelas,
                NumeroProtocolo = _numeroProtocolo,
                ParcelasSistemaLegado = _parcelasSistemaLegado,
                ParcelamentoRealizadoNoSistemaLegado = _parcelamentoRealizadoNoSistemaLegado,
                ParcelamentoJaRealizado = _parcelamentoJaRealizado,
                BoletoHonorarioSucumbenciaID = _boletoHonorarioSucumbenciaID,
                DataCelebracaoTermoConfissao = _dataCelebracaoTermoConfissao,
                ValorTermoConfissao = _valorTermoConfissao
            };
        }
    }
}