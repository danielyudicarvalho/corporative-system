using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.Entities.Financeiro;

namespace Test.Logic.Builders.Financeiro
{
    internal class TituloMovimentoBuilder
    {
        private int _tituloMovimentoID;
        private int? _caixaID;
        private int _tituloID;
        private ETipoMovimentoTitulo _tipoMovimentoTituloValorID;
        private ETipoBaixaTitulo? _tipoBaixaValorID;
        private decimal _valor;
        private decimal? _tarifa;
        private DateTime dataCadastro;
        private DateTime _dataCredito;
        private DateTime? _dataPagamento;
        private string _descricao;
        private ESituacaoTituloMovimento _situacaoValorID;
        private int? _creditoPlanoContasContabilID;
        private int? _debitoPlanoContasContabilID;
        private int? _tituloMovimentoIDPai;
        private EFormaPagamento _formaPagamentoValorID;
        private int? _guiaID;
        private decimal? _valorParticionadoCrea;
        private int usuarioCadastroID;
        private Caixa _caixa;
        private Titulo _titulo;
        private PlanoContasContabil _contaContabilCredito;
        private PlanoContasContabil _contaContabilDebito;
        private Guia _guia;

        internal static TituloMovimentoBuilder CriarUmNovoTituloMovimento()
        {
            return new TituloMovimentoBuilder();
        }

        internal TituloMovimentoBuilder ComTituloMovimentoID(int tituloMovimentoID)
        {
            _tituloMovimentoID = tituloMovimentoID;
            return this;
        }

        internal TituloMovimentoBuilder ComCaixaID(int caixaID)
        {
            _caixaID = caixaID;
            return this;
        }

        internal TituloMovimentoBuilder ComCaixa(Caixa caixa)
        {
            _caixa = caixa;
            _caixaID = caixa.CaixaID;
            return this;
        }

        internal TituloMovimentoBuilder ComTituloID(int tituloID)
        {
            _tituloID = tituloID;
            return this;
        }

        internal TituloMovimentoBuilder ComTitulo(Titulo titulo)
        {
            _titulo = titulo;
            _tituloID = titulo.TituloID;
            return this;
        }

        internal TituloMovimentoBuilder ComTipoMovimentoTitulo(ETipoMovimentoTitulo tipoMovimentoTituloValorID)
        {
            _tipoMovimentoTituloValorID = tipoMovimentoTituloValorID;
            return this;
        }

        internal TituloMovimentoBuilder ComTipoBaixaTitulo(ETipoBaixaTitulo tipoBaixaValorID)
        {
            _tipoBaixaValorID = tipoBaixaValorID;
            return this;
        }

        internal TituloMovimentoBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal TituloMovimentoBuilder ComTarifa(decimal tarifa)
        {
            _tarifa = tarifa;
            return this;
        }

        internal TituloMovimentoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal TituloMovimentoBuilder ComDataCredito(DateTime dataCredito)
        {
            _dataCredito = dataCredito;
            return this;
        }

        internal TituloMovimentoBuilder ComDataPagamento(DateTime dataPagamento)
        {
            _dataPagamento = dataPagamento;
            return this;
        }

        internal TituloMovimentoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal TituloMovimentoBuilder ComSituacao(ESituacaoTituloMovimento situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal TituloMovimentoBuilder ComCreditoPlanoContasContabilID(int creditoPlanoContasContabilID)
        {
            _creditoPlanoContasContabilID = creditoPlanoContasContabilID;
            return this;
        }

        internal TituloMovimentoBuilder ComCreditoPlanoContasContabil(PlanoContasContabil creditoPlanoContasContabil)
        {
            _contaContabilCredito = creditoPlanoContasContabil;
            _creditoPlanoContasContabilID = creditoPlanoContasContabil.PlanoContasContabilID;
            return this;
        }

        internal TituloMovimentoBuilder ComDebitoPlanoContasContabilID(int debitoPlanoContasContabilID)
        {
            _debitoPlanoContasContabilID = debitoPlanoContasContabilID;
            return this;
        }

        internal TituloMovimentoBuilder ComDebitoPlanoContasContabil(PlanoContasContabil debitoPlanoContasContabil)
        {
            _contaContabilDebito = debitoPlanoContasContabil;
            _debitoPlanoContasContabilID = debitoPlanoContasContabil.PlanoContasContabilID;
            return this;
        }

        internal TituloMovimentoBuilder ComTituloMovimentoIDPai(int tituloMovimentoIDPai)
        {
            _tituloMovimentoIDPai = tituloMovimentoIDPai;
            return this;
        }

        internal TituloMovimentoBuilder ComFormaPagamento(EFormaPagamento formaPagamentoValorID)
        {
            _formaPagamentoValorID = formaPagamentoValorID;
            return this;
        }

        internal TituloMovimentoBuilder ComGuiaID(int guiaID)
        {
            _guiaID = guiaID;
            return this;
        }

        internal TituloMovimentoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal TituloMovimentoBuilder ComGuia(Guia guia)
        {
            _guia = guia;
            _guiaID = guia.GuiaID;
            return this;
        }

        internal TituloMovimentoBuilder ComValorParticionadoCrea(decimal valorParticionadoCrea)
        {
            _valorParticionadoCrea = valorParticionadoCrea;
            return this;
        }

        internal TituloMovimento Criar()
        {
            return new TituloMovimento
            {
                SituacaoValorID = _situacaoValorID,
                Valor = _valor,                
                Descricao = _descricao,
                DataPagamento = _dataPagamento,
                Caixa = _caixa,
                CaixaID = _caixaID,
                ContaContabilCredito = _contaContabilCredito,
                ContaContabilDebito = _contaContabilDebito,
                DataCredito = _dataCredito,
                CreditoPlanoContasContabilID = _creditoPlanoContasContabilID,
                DebitoPlanoContasContabilID = _debitoPlanoContasContabilID,
                Guia = _guia,
                GuiaID = _guiaID,
                FormaPagamentoValorID = _formaPagamentoValorID,
                TipoBaixaValorID = _tipoBaixaValorID,
                Tarifa = _tarifa,
                TipoMovimentoTituloValorID = _tipoMovimentoTituloValorID,
                Titulo = _titulo,
                TituloID = _tituloID,
                TituloMovimentoID = _tituloMovimentoID,
                TituloMovimentoIDPai = _tituloMovimentoIDPai,
                ValorParticionadoCrea = _valorParticionadoCrea,
                DataCadastro = dataCadastro,
                UsuarioCadastroID = usuarioCadastroID
            };
        }
    }
}