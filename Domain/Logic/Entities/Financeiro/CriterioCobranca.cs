namespace Domain.Logic.Entities.Financeiro
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class CriterioCobranca : BaseEntity
    {
        private string _descricaoCalculo;
        private decimal _valorCalculo;

        public int CriterioCobrancaID { get; set; }
        public int? NaturezaFinanceiraID { get; set; } // se estiver null, sua natureza estará na faixa criterio cobranca
        public int TipoCriterioCobrancaID { get; set; }
        public ECobranca? CobrancaValorID { get; set; }
        public decimal? Valor { get; set; }
        public decimal? ValorComDesconto { get; set; }
        public int QuantidadeMaximaParcelamento { get; set; }
        public decimal ValorMinimoParcela { get; set; }
        public string TabelaFaixaReferencia { get; set; }
        public string CampoRetornoFaixaReferencia { get; set; }
        public string CampoPrimaryKeyFaixaReferencia { get; set; }
        public int AnoReferencia { get; set; }
        public int QuantidadeDiasAVencer { get; set; }
        public bool ValorMutavel { get; set; }
        public bool PermiteBoletoManual { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual NaturezaFinanceira NaturezaFinanceira { get; set; }
        public virtual TipoCriterioCobranca TipoCriterioCobranca { get; set; }

        public virtual ICollection<FaixaCriterioCobranca> Faixas { get; set; } = new List<FaixaCriterioCobranca>();
        public virtual ICollection<AcrescimoDecrescimo> AcrescimosDecrescimos { get; set; } = new List<AcrescimoDecrescimo>();
        public virtual ICollection<ServicoCriterioCobranca> ServicosCriterioCobranca { get; set; } = new List<ServicoCriterioCobranca>();
        public virtual ICollection<Guia> Guias { get; set; } = new List<Guia>();

        public ETipoCriterioCobranca ETipoCriterioCobranca => (ETipoCriterioCobranca)TipoCriterioCobrancaID;

        internal void CriterioValidoParaGerarAnuidadeProfissionalSistema()
        {
            if (!Valor.HasValue)
            {
                EhValido = false;
                AdicionarMensagem("Obrigatório informar o valor do critério!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (!NaturezaFinanceiraID.HasValue)
            {
                EhValido = false;
                AdicionarMensagem("Obrigatório informar a natureza financeira!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
        }

        internal void VerificaSePossuiValor()
        {
            if (Faixas.Any() || Valor.HasValue) return;

            AdicionarQuebraDeRegra($"Não foi possível obter o valor do critério de cobrança do tipo {TipoCriterioCobranca?.Descricao} para o exercício {AnoReferencia}!");
        }

        internal void VerificaSePermiteParcelamentoEm(int quantidadeDeParcelas)
        {
            if (quantidadeDeParcelas > QuantidadeMaximaParcelamento)
                AdicionarQuebraDeRegra($"Não é permitido gerar parcelamento com nº de parcelas superior a {QuantidadeMaximaParcelamento}!");
        }

        internal void VerificaSePossuiEValidaAcrescimoDecrescimo(EAcrescimoDecrescimo tipoAcrescimoDecrescimo)
        {

            var acrescimoDecrescimo = ObterPrimeiroAcrescimoDecrescimo(tipoAcrescimoDecrescimo);

            if (acrescimoDecrescimo == null)
            {
                AdicionarQuebraDeRegra($"O critério de cobrança do tipo {TipoCriterioCobranca?.Descricao} para o exercício {AnoReferencia} não possui acrescimo/decrescimo de {tipoAcrescimoDecrescimo.Descricao()}!");
                return;
            }

            acrescimoDecrescimo.VerificaSePossuiCriterioENaturezaFinanceira();
            if (acrescimoDecrescimo.EhValido) return;

            EhValido = false;
            AdicionarMensagens(acrescimoDecrescimo.ObterMensagens());
        }

        internal bool EhDoAnoVigente()
        {
            return AnoReferencia == Today.Year;
        }

        internal bool EhUltimoDiaDoDesconcoto(DateTime data)
        {
            return AcrescimosDecrescimos.Any(x => x.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto && x.DataFim == data.Date);
        }

        internal bool ExisteDescontoNoPeriodo(DateTime data)
        {
            return ExisteAcrescimosDecrescimosPorTipo(EAcrescimoDecrescimo.Desconto, data);
        }

        internal bool ExisteMultaNoPeriodo(DateTime data)
        {
            return ExisteAcrescimosDecrescimosPorTipo(EAcrescimoDecrescimo.Multa, data);
        }

        internal bool ExisteMultaMoratoriaNoPeriodo(DateTime data)
        {
            return ExisteAcrescimosDecrescimosPorTipo(EAcrescimoDecrescimo.Multa_Moratória_2ª_Via, data);
        }

        internal bool ExisteAcrescimosDecrescimosPorTipo(EAcrescimoDecrescimo tipoAcrescimoDecrescimo)
        {
            return AcrescimosDecrescimos.Any(x => x.AcrescimoDecrescimoValorID == tipoAcrescimoDecrescimo);
        }

        internal bool ExisteAcrescimosDecrescimosPorTipo(EAcrescimoDecrescimo tipoAcrescimoDecrescimo, DateTime data)
        {
            return AcrescimosDecrescimos.Any(x => x.AcrescimoDecrescimoValorID == tipoAcrescimoDecrescimo && x.DataInicio <= data.Date && x.DataFim >= data.Date);
        }

        internal decimal CalculaValorDeDesconto(decimal valor, DateTime data)
        {
            CalcularAcrescimoDecrescimoPorTipo(EAcrescimoDecrescimo.Desconto, valor, data);
            return _valorCalculo;
        }

        internal decimal CalculaValorDeDesconto(EAcrescimoDecrescimo tipoAcrescimoDecrescimo, decimal valor, DateTime data)
        {
            CalcularAcrescimoDecrescimoPorTipo(tipoAcrescimoDecrescimo, valor, data);
            return _valorCalculo;
        }

        internal decimal CalculaValorDeDescontoIndependenteDoPeriodo(EAcrescimoDecrescimo tipoAcrescimoDecrescimo, decimal valor)
        {
            CalcularAcrescimoDecrescimoPorTipo(tipoAcrescimoDecrescimo, valor,null);
            return _valorCalculo;
        }

        internal decimal CalcularValorJuros(decimal valor, DateTime data)
        {
            CalcularAcrescimoDecrescimoPorTipo(EAcrescimoDecrescimo.Juros, valor, data);
            return _valorCalculo;
        }

        internal decimal CalcularValorJurosIndependenteDoPeriodo(decimal valor)
        {
            CalcularAcrescimoDecrescimoPorTipo(EAcrescimoDecrescimo.Juros, valor, null);
            return _valorCalculo;
        }

        internal decimal CalcularValorMulta(decimal valor, DateTime data)
        {
            CalcularAcrescimoDecrescimoPorTipo(EAcrescimoDecrescimo.Multa, valor, data);
            return _valorCalculo;
        }

        internal decimal CalcularValorMultaIndependenteDoPeriodo(decimal valor)
        {
            CalcularAcrescimoDecrescimoPorTipo(EAcrescimoDecrescimo.Multa, valor, null);
            return _valorCalculo;
        }

        internal decimal CalcularValorMultaMoratoria2Via(decimal valor)
        {
            CalcularAcrescimoDecrescimoPorTipo(EAcrescimoDecrescimo.Multa_Moratória_2ª_Via, valor, null);
            return _valorCalculo;
        }

        internal decimal CalcularValorJurosProRataDie(DateTime dataInicial, DateTime dataFinal, decimal valor)
        {
            CalcularJurosProRataDie(dataInicial, dataFinal, valor, EAcrescimoDecrescimo.Juros);
            return _valorCalculo;
        }

        internal decimal CalcularValorJurosMora2ViaProRataDie(DateTime dataInicial, DateTime dataFinal, decimal valor)
        {
            CalcularJurosProRataDie(dataInicial, dataFinal, valor, EAcrescimoDecrescimo.Juros_Mora_2ª_Via);
            return _valorCalculo;
        }

        internal DateTime ObterDataFimDoDesconto(DateTime data)
        {
            return ObterDataFimPorTipo(EAcrescimoDecrescimo.Desconto, data);
        }

        internal DateTime ObterDataFimDaMulta(DateTime data)
        {
            return ObterDataFimPorTipo(EAcrescimoDecrescimo.Multa, data);
        }

        internal DateTime ObterDataFimPorTipo(EAcrescimoDecrescimo tipoAcrescimoDecrescimo, DateTime data)
        {
            return AcrescimosDecrescimos.FirstOrDefault(x => x.AcrescimoDecrescimoValorID == tipoAcrescimoDecrescimo && x.DataInicio <= data.Date && x.DataFim >= data.Date)?.DataFim ?? MinValue;
        }

        internal string ObterProvaDoCalculo()
        {
            return _descricaoCalculo;
        }

        public decimal ObterValorPelaFaixa(decimal intervalo)
        {
            return Faixas.FirstOrDefault(x => x.Inicio <= intervalo && (x.Fim >= intervalo || !x.Fim.HasValue))?.Valor ?? 0;
        }

        public FaixaCriterioCobranca ObterFaixaPeloIntervalo(decimal intervalo)
        {
            var faixa = Faixas.FirstOrDefault(x => x.Inicio <= intervalo && (x.Fim >= intervalo || !x.Fim.HasValue));
            if (faixa != null) return faixa;

            AdicionarQuebraDeRegra("Não foi possível obter a faixa!");
            return null;
        }

        public AcrescimoDecrescimo ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo eAcrescimoDecrescimo)
        {
            return AcrescimosDecrescimos.FirstOrDefault(x => x.AcrescimoDecrescimoValorID == eAcrescimoDecrescimo);
        }

        /// <summary>
        /// Retorna nulo quando o critério não possuir faixa
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public int? ObterFaixaCriterioCobrancaIDArtPeloValor(decimal valor)
        {
            //Se o valor estiver no critério é faixa miníma
            if (Valor.HasValue) return null;

            return Faixas.First(x => x.Inicio <= valor && (x.Fim >= valor || !x.Fim.HasValue)).FaixaCriterioCobrancaID;
        }

        public int ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(decimal valor)
        {
            //Se o valor estiver no critério é faixa miníma
            if (Valor.HasValue) return 1;

            // Convenio
            if (valor < Faixas.Min(x => x.Valor)) return 1;

            return Faixas.OrderBy(f => f.Valor).ToList().FindIndex(x => x.Valor == valor) + 1;
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        private void CalcularJurosProRataDie(DateTime dataInicial, DateTime dataFinal, decimal valor, EAcrescimoDecrescimo tipoAcrescimoJuros)
        {
            InicializarVariaveisParaCalculo();

            var acrescimoDecrescimoMora = ObterPrimeiroAcrescimoDecrescimo(tipoAcrescimoJuros);
            if (acrescimoDecrescimoMora == null) return;

            var quantidadeDias = dataFinal.Subtract(dataInicial).Days;
            if (quantidadeDias < 1) return;

            if (quantidadeDias > 90)
            {
                CalcularJurosProRataDieFracionado(dataInicial, dataFinal, valor, tipoAcrescimoJuros);
                return;
            }

            var porcentagemJurosDia = acrescimoDecrescimoMora.Porcentagem / 100 / 30;
            var percentualNoPeriodo = porcentagemJurosDia * quantidadeDias;

            _valorCalculo = decimal.Round(valor * percentualNoPeriodo, 2);

            _descricaoCalculo = $"Data de início do cálculo de juros: <b>{dataInicial.ToShortDateString()}</b><br />";
            _descricaoCalculo += $"Valor dos juros: <b>{_valorCalculo:C}</b> - Total de dias <b>{quantidadeDias}</b> - Percentual correspondente <b>{decimal.Round(percentualNoPeriodo * 100, 5)} %</b>";
        }
        private void CalcularJurosProRataDieFracionado(DateTime dataInicial, DateTime dataFinal, decimal valor, EAcrescimoDecrescimo tipoAcrescimoJuros)
        {
            var acrescimoDecrescimoMora = ObterPrimeiroAcrescimoDecrescimo(tipoAcrescimoJuros);
            if (acrescimoDecrescimoMora == null) return;

            var porcentagemJuros = acrescimoDecrescimoMora.Porcentagem / 100;
            var dataInicialFracionada = dataInicial != dataInicial.FirstDayOfMonth();
            var dataFinalFracionada = dataFinal != dataFinal.LastDayOfMonth();
            var dataInicialCalculo = dataInicialFracionada ? dataInicial.LastDayOfMonth().AddDays(1) : dataInicial;
            var dataFinalCalculo = dataFinalFracionada ? dataFinal.FirstDayOfMonth().AddDays(-1) : dataFinal;
            var meses = dataFinalCalculo.Subtract(dataInicialCalculo).Days / 30;

            _valorCalculo = decimal.Round(valor * porcentagemJuros * meses, 4);
            var valorJurosMes = decimal.Round(valor * porcentagemJuros, 4);
            var porcentagemTotal = meses * porcentagemJuros;

            if (dataInicialFracionada)
            {
                var totalDiasMesInicial = dataInicial.LastDayOfMonth().Day;
                var diasDataInicial = totalDiasMesInicial + 1 - dataInicial.Day;
                var valorMesInicial = decimal.Round(valorJurosMes / totalDiasMesInicial * diasDataInicial, 4);

                porcentagemTotal += decimal.Round(porcentagemJuros / totalDiasMesInicial * diasDataInicial, 4);
                _valorCalculo += valorMesInicial;

                _descricaoCalculo = $"{diasDataInicial}/{totalDiasMesInicial} (pro. {dataInicial:y}) +";
            }

            _descricaoCalculo += $" {meses} (de {dataInicialCalculo:y} a {dataFinalCalculo:y})";

            if (dataFinalFracionada)
            {
                var totalDiasMesFinal = dataFinal.LastDayOfMonth().Day;
                var diasDataFinal = dataFinal.Day;
                var valorMesFinal = decimal.Round(valorJurosMes / totalDiasMesFinal * diasDataFinal, 4);
                _valorCalculo += valorMesFinal;

                porcentagemTotal += decimal.Round(porcentagemJuros / totalDiasMesFinal * diasDataFinal, 4);
                _descricaoCalculo += $" + {diasDataFinal}/{totalDiasMesFinal} (pro. {dataFinal:y})";
            }

            _descricaoCalculo += $" = <b>{porcentagemTotal * 100} %</b><br />";
            _valorCalculo = decimal.Round(_valorCalculo, 2);
            _descricaoCalculo += $"Data de início do cálculo de juros: <b>{dataInicial.ToShortDateString()}</b><br />";
            _descricaoCalculo += $"Valor dos juros: <b>{_valorCalculo:C}</b><br />";
        }
        private void InicializarVariaveisParaCalculo()
        {
            _valorCalculo = 0;
            _descricaoCalculo = null;
        }
        private void CalcularAcrescimoDecrescimoPorTipo(EAcrescimoDecrescimo tipoAcrescimoDecrescimo, decimal valor, DateTime? data)
        {
            InicializarVariaveisParaCalculo();

            foreach (var item in AcrescimosDecrescimos.Where(x => x.AcrescimoDecrescimoValorID == tipoAcrescimoDecrescimo && (!data.HasValue || x.DataInicio <= data.Value.Date && x.DataFim >= data.Value.Date)))
            {
                _valorCalculo += valor * item.Porcentagem / 100;
                _descricaoCalculo += $"{item.AcrescimoDecrescimoValorID.Descricao()} <b>({item.Porcentagem}%)</b> <b>{_valorCalculo:C}</b>";
            }

            _valorCalculo = decimal.Round(_valorCalculo, 2);
        }
    }
}