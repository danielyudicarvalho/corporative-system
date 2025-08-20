namespace Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro.BancoBrasil;
    using Poco.Boleto.BB;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class BoletoBancoBrasilDetalhe : BaseEntity
    {
        public BoletoBancoBrasilDetalhe() { }

        public BoletoBancoBrasilDetalhe(RetornoBoletoDetalheBB retornoBoletoDetalhe, int? boletoBancoBrasilListaID)
        {
            BoletoBancoBrasilListaID = boletoBancoBrasilListaID;
            BoletoID = retornoBoletoDetalhe.BoletoID;
            BoletoBancoBrasilLogApiID = retornoBoletoDetalhe.BoletoBancoBrasilLogApiID;
            CodigoEstadoTituloCobranca = retornoBoletoDetalhe.codigoEstadoTituloCobranca;
            ValorOriginalTituloCobranca = retornoBoletoDetalhe.valorOriginalTituloCobranca;
            CodigoOcorrenciaCartorio = retornoBoletoDetalhe.codigoOcorrenciaCartorio;
            ValorCreditoCedente = retornoBoletoDetalhe.valorCreditoCedente;
            CodigoTipoLiquidacao = retornoBoletoDetalhe.codigoTipoLiquidacao;
            DataCreditoLiquidacao = retornoBoletoDetalhe.dataCreditoLiquidacao;
            DataRecebimentoTitulo = retornoBoletoDetalhe.dataRecebimentoTitulo;
            DataCreditoLiquidacaoConvertida = retornoBoletoDetalhe.dataCreditoLiquidacao.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            DataRecebimentoTituloConvertida = retornoBoletoDetalhe.dataRecebimentoTitulo.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            ValorPagoSacado = retornoBoletoDetalhe.valorPagoSacado;
        }

        public int BoletoBancoBrasilDetalheID { get; set; }
        public int BoletoID { get; set; }
        public int? BoletoBancoBrasilListaID { get; set; }
        public int BoletoBancoBrasilLogApiID { get; set; }
        public string CodigoLinhaDigitavel { get; set; }
        public EEstadoTituloCobrancaBancoBrasil CodigoEstadoTituloCobranca { get; set; }
        public decimal ValorOriginalTituloCobranca { get; set; }
        public EOcorrenciaCartorioBancoBrasil? CodigoOcorrenciaCartorio { get; set; }
        public ETipoLiquidacaoBancoBrasil? CodigoTipoLiquidacao { get; set; }
        public string DataCreditoLiquidacao { get; set; }
        public string DataRecebimentoTitulo { get; set; }
        public DateTime? DataCreditoLiquidacaoConvertida { get; set; }
        public DateTime? DataRecebimentoTituloConvertida { get; set; }
        public decimal? ValorPagoSacado { get; set; }
        public decimal? ValorCreditoCedente { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual Boleto Boleto { get; set; }
        public virtual BoletoBancoBrasilLista BoletoBB { get; set; }
        public virtual BoletoBancoBrasilLogApi Log { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (BoletoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o boleto!");

            if (BoletoBancoBrasilLogApiID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o log!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }

        public ESituacaoTituloMovimento ObterSituacaoTituloMovimento()
        {
            return CodigoEstadoTituloCobranca == EEstadoTituloCobrancaBancoBrasil.LIQUIDADO ? ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO
                : ObterEstadoTituloCobrancaAgendamento().Contains(CodigoEstadoTituloCobranca) ? ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE
                : 0;
        }

        public DateTime ObterDataCredito()
        {
            if (ObterEstadoTituloCobrancaAgendamento().Contains(CodigoEstadoTituloCobranca)) return ObterDataPagamento();

            return DataCreditoLiquidacaoConvertida ?? MinValue;
        }

        public DateTime ObterDataPagamento()
        {
            return DataRecebimentoTituloConvertida ?? MinValue;
        }

        public decimal ObterValorPagoPeloSacado()
        {
            if (ObterEstadoTituloCobrancaAgendamento().Contains(CodigoEstadoTituloCobranca)) return ValorOriginalTituloCobranca;

            return ValorPagoSacado ?? 0;
        }

        internal void VerificaSePoseSerUtilizadoParaBaixarBoleto()
        {
            if (!ObterEstadoTituloCobrancaAgendamento().Union(new[] { EEstadoTituloCobrancaBancoBrasil.LIQUIDADO }).Contains(CodigoEstadoTituloCobranca))
            {
                AdicionarQuebraDeRegra("Não existe pagamento para o boleto informado!");
                return;
            }

            if (!DataRecebimentoTituloConvertida.HasValue || DataRecebimentoTituloConvertida == MinValue)
            {
                AdicionarQuebraDeRegra("Data de pagamento não foi informada!");
                return;
            }

            var valorPagoPeloSacado = ObterValorPagoPeloSacado();
            if (valorPagoPeloSacado > 0) return;

            AdicionarQuebraDeRegra("Valor pago pelo sacado não foi informado!");
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        private EEstadoTituloCobrancaBancoBrasil[] ObterEstadoTituloCobrancaAgendamento()
        {
            return new[] { EEstadoTituloCobrancaBancoBrasil.TITULO_AGENDADO, EEstadoTituloCobrancaBancoBrasil.TITULO_AGENDADO_COMPE };
        }
    }
}