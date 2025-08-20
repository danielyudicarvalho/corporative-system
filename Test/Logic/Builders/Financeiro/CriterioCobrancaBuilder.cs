namespace Test.Logic.Builders.Financeiro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;

    internal class CriterioCobrancaBuilder
    {
        private int _criterioCobrancaID;
        private int? _naturezaFinanceiraID;
        private int _tipoCriterioCobrancaID;
        private ECobranca? _cobrancaValorID;
        private decimal? _valor;
        private decimal? _valorComDesconto;
        private int _quantidadeMaximaParcelamento;
        private decimal valorMinimoParcela;
        private string _tabelaFaixaReferencia;
        private string _campoRetornoFaixaReferencia;
        private string _campoPrimaryKeyFaixaReferencia;
        private int _anoReferencia;
        private int _quantidadeDiasAVencer;
        private bool _valorMutavel;
        private bool _permiteBoletoManual;
        private ESituacao _situacaoValorID;
        private NaturezaFinanceira _naturezaFinanceira;
        private TipoCriterioCobranca _tipoCriterioCobranca;
        private readonly List<AcrescimoDecrescimo> _acrescimoDecrescimos = new List<AcrescimoDecrescimo>();
        private readonly List<FaixaCriterioCobranca> _faixas = new List<FaixaCriterioCobranca>();

        internal static CriterioCobrancaBuilder CriarUmNovoCriterio()
        {
            return new CriterioCobrancaBuilder();
        }

        internal CriterioCobrancaBuilder ComCriterioCobrancaID(int criterioCobrancaID)
        {
            _criterioCobrancaID = criterioCobrancaID;
            return this;
        }

        internal CriterioCobrancaBuilder ComNaturezaFinanceira(NaturezaFinanceira naturezaFinanceira)
        {
            _naturezaFinanceira = naturezaFinanceira;
            _naturezaFinanceiraID = naturezaFinanceira.NaturezaFinanceiraID;
            return this;
        }

        internal CriterioCobrancaBuilder ComTipoCriterioCobranca(ETipoCriterioCobranca tipoCriterioCobranca)
        {
            _tipoCriterioCobrancaID = (int)tipoCriterioCobranca;
            return this;
        }

        internal CriterioCobrancaBuilder ComTipoCriterioCobranca(TipoCriterioCobranca tipoCriterioCobranca)
        {
            _tipoCriterioCobranca = tipoCriterioCobranca;
            _tipoCriterioCobrancaID = tipoCriterioCobranca.TipoCriterioCobrancaID;
            return this;
        }

        internal CriterioCobrancaBuilder ComTipoCobranca(ECobranca cobrancaValorID)
        {
            _cobrancaValorID = cobrancaValorID;
            return this;
        }

        internal CriterioCobrancaBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal CriterioCobrancaBuilder ComValorDeDesconto(decimal valorComDesconto)
        {
            _valorComDesconto = valorComDesconto;
            return this;
        }

        internal CriterioCobrancaBuilder ComQuantidadeMaximaParcelamento(int quantidadeMaximaParcelamento)
        {
            _quantidadeMaximaParcelamento = quantidadeMaximaParcelamento;
            return this;
        }

        internal CriterioCobrancaBuilder ComTabelaFaixaReferencia(string tabelaFaixaReferencia)
        {
            _tabelaFaixaReferencia = tabelaFaixaReferencia;
            return this;
        }

        internal CriterioCobrancaBuilder ComCampoRetornoFaixaReferencia(string campoRetornoFaixaReferencia)
        {
            _campoRetornoFaixaReferencia = campoRetornoFaixaReferencia;
            return this;
        }

        internal CriterioCobrancaBuilder ComCampoPrimaryKeyFaixaReferencia(string campoPrimaryKeyFaixaReferencia)
        {
            _campoPrimaryKeyFaixaReferencia = campoPrimaryKeyFaixaReferencia;
            return this;
        }

        internal CriterioCobrancaBuilder ComAnoReferencia(int anoReferencia)
        {
            _anoReferencia = anoReferencia;
            return this;
        }

        internal CriterioCobrancaBuilder ComQuantidadeDiasAVencer(int quantidadeDiasAVencer)
        {
            _quantidadeDiasAVencer = quantidadeDiasAVencer;
            return this;
        }

        internal CriterioCobrancaBuilder ComValorMutavel(bool valorMutavel)
        {
            _valorMutavel = valorMutavel;
            return this;
        }

        internal CriterioCobrancaBuilder PermiteBoletoManual(bool permiteBoletoManual)
        {
            _permiteBoletoManual = permiteBoletoManual;
            return this;
        }

        internal CriterioCobrancaBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal CriterioCobrancaBuilder ComValorMinimoParcela(decimal valorMinimoParcela)
        {
            this.valorMinimoParcela = valorMinimoParcela;
            return this;
        }

        internal CriterioCobrancaBuilder AnuidadeProfissionalSistema(int anoReferencia, decimal valor, decimal valorMinimoParcela)
        {
            ComCriterioCobrancaID(1);
            ComAnoReferencia(anoReferencia);
            ComValor(valor);
            ComValorMinimoParcela(valorMinimoParcela);
            ComNaturezaFinanceira(new NaturezaFinanceira { NaturezaFinanceiraID = 1 });

            var desconto5 = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto)
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.FEVEREIRO, 1))
                .ComAcrescimoDecrescimoID(123123)
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.FEVEREIRO, 1).LastDayOfMonth())
                .ComPorcentagem(10)
                .ComCriterioCobrancaID(1)
                .ComNaturezaFinanceiraMulta()
                .Criar();
            _acrescimoDecrescimos.Add(desconto5);

            var desconto10 = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto)
                .ComAcrescimoDecrescimoID(1212121)
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.JANEIRO, 1))
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.JANEIRO, 31))
                .ComPorcentagem(15)
                .ComCriterioCobrancaID(1)
                .ComNaturezaFinanceiraMulta()
                .Criar();
            _acrescimoDecrescimos.Add(desconto10);

            var acrescimoDecrescimoDescontoRecemFormado = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(15975841)
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.JANEIRO, 1))
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31))
                .ComPorcentagem(90)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave)
                .Criar();
            _acrescimoDecrescimos.Add(acrescimoDecrescimoDescontoRecemFormado);

            var acrescimoDecrescimoDescontoPorIdadeTempoContribuicaoDoencaGrave = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(541231236)
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.JANEIRO, 1))
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31))
                .ComPorcentagem(90)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto_recém___formado)
                .Criar();
            _acrescimoDecrescimos.Add(acrescimoDecrescimoDescontoPorIdadeTempoContribuicaoDoencaGrave);

            var acrescimoDecrescimoDescontoEmpresarioIndividual = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(Guid.NewGuid().GetHashCode())
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.JANEIRO, 1))
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31))
                .ComPorcentagem(90)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto_empresário_individual)
                .Criar();
            _acrescimoDecrescimos.Add(acrescimoDecrescimoDescontoEmpresarioIndividual);

            var multa20 = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)
                .ComAcrescimoDecrescimoID(71557856)
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.ABRIL, 1))
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31))
                .ComPorcentagem(20)
                .ComCriterioCobrancaID(1)
                .ComNaturezaFinanceiraMulta()
                .Criar();
            _acrescimoDecrescimos.Add(multa20);

            var jurosMora = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros)
                .ComAcrescimoDecrescimoID(14255)
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.ABRIL, 1))
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31))
                .ComPorcentagem(1)
                .ComCriterioCobrancaID(1)
                .ComNaturezaFinanceiraMulta()
                .Criar();
            _acrescimoDecrescimos.Add(jurosMora);

            _naturezaFinanceira = new NaturezaFinanceira { NaturezaFinanceiraID = 1, CreditoPlanoContasContabilID = 1, DebitoPlanoContasContabilID = 1 ,GrupoParticionamentoID = 1};
            _tipoCriterioCobranca = new TipoCriterioCobranca();

            return this;
        }

        internal CriterioCobrancaBuilder AnuidadeEmpresaSistema(int anoReferencia, decimal valorFaixa1, decimal valorFaixa2, decimal valorFaixa3, decimal valorFaixa4, decimal valorFaixa5, decimal valorFaixa6, decimal valorFaixa7)
        {
            ComCriterioCobrancaID(1);
            ComAnoReferencia(anoReferencia);

            var desconto5 = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(145632587)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto)
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.FEVEREIRO, 1))
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.FEVEREIRO, 1).LastDayOfMonth())
                .ComPorcentagem(10)
                .ComCriterioCobrancaID(1)
                .ComNaturezaFinanceiraMulta()
                .Criar();
            _acrescimoDecrescimos.Add(desconto5);

            var desconto10 = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(25877158)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto)
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.JANEIRO, 1))
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.JANEIRO, 31))
                .ComPorcentagem(15)
                .ComCriterioCobrancaID(1)
                .ComNaturezaFinanceiraMulta()
                .Criar();
            _acrescimoDecrescimos.Add(desconto10);

            var multa20 = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(7852354)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.ABRIL, 1))
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31))
                .ComPorcentagem(20)
                .ComCriterioCobrancaID(1)
                .ComNaturezaFinanceiraMulta()
                .Criar();
            _acrescimoDecrescimos.Add(multa20);

            var acrescimoDecrescimoDesconto = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1478529)
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.JANEIRO, 1))
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31))
                .ComPorcentagem(50)
                .ComNaturezaFinanceiraMulta()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS)
                .Criar();
            _acrescimoDecrescimos.Add(acrescimoDecrescimoDesconto);

            var jurosMora = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros)
                .ComAcrescimoDecrescimoID(445457)
                .ComDataInicio(new DateTime(anoReferencia, (int)EMes.ABRIL, 1))
                .ComDataFim(new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31))
                .ComPorcentagem(1)
                .ComCriterioCobrancaID(1)
                .ComNaturezaFinanceiraMulta()
                .Criar();
            _acrescimoDecrescimos.Add(jurosMora);

            var natureza = new NaturezaFinanceira { NaturezaFinanceiraID = 1, CreditoPlanoContasContabilID = 1, DebitoPlanoContasContabilID = 1 ,GrupoParticionamentoID = 1};
            var faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComFaixaCriterioCobrancaID(6464578)
                .ComNaturezaFinanceira(natureza)
                .ComInicio(0)
                .ComFim(50000)
                .ComValor(valorFaixa1)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComFaixaCriterioCobrancaID(8979789)
                .ComNaturezaFinanceira(natureza)
                .ComInicio(50000.01)
                .ComFim(200000)
                .ComValor(valorFaixa2)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComFaixaCriterioCobrancaID(645345)
                .ComNaturezaFinanceira(natureza)
                .ComInicio(200000.01)
                .ComFim(500000)
                .ComValor(valorFaixa3)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComFaixaCriterioCobrancaID(141414)
                .ComNaturezaFinanceira(natureza)
                .ComInicio(500000.01)
                .ComFim(1000000)
                .ComValor(valorFaixa4)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComFaixaCriterioCobrancaID(14758)
                .ComNaturezaFinanceira(natureza)
                .ComInicio(1000000.01)
                .ComFim(2000000)
                .ComValor(valorFaixa5)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComFaixaCriterioCobrancaID(745)
                .ComNaturezaFinanceira(natureza)
                .ComInicio(2000000.01)
                .ComFim(10000000)
                .ComValor(valorFaixa6)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComFaixaCriterioCobrancaID(5464)
                .ComNaturezaFinanceira(natureza)
                .ComInicio(10000000.01)
                .ComValor(valorFaixa7)
                .Criar();
            _faixas.Add(faixa);

            _tipoCriterioCobranca = new TipoCriterioCobranca();
            return this;
        }

        internal CriterioCobrancaBuilder ComFaixasParaArtObraServico(int anoReferencia, decimal valorFaixa1, decimal valorFaixa2, decimal valorFaixa3)
        {
            var natureza = new NaturezaFinanceira { NaturezaFinanceiraID = 1, CreditoPlanoContasContabilID = 1, DebitoPlanoContasContabilID = 1 };

            var faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(0)
                .ComFim(8000)
                .ComValor(valorFaixa1)
                .ComFaixaCriterioCobrancaID(10)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComFaixaCriterioCobrancaID(157)
                .ComInicio(8000.01)
                .ComFim(15000)
                .ComValor(valorFaixa2)
                .ComFaixaCriterioCobrancaID(11)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(15000.01)
                .ComValor(valorFaixa3)
                .ComFaixaCriterioCobrancaID(12)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            _tipoCriterioCobranca = new TipoCriterioCobranca();

            return this;
        }

        internal CriterioCobrancaBuilder ComFaixasParaArtMultiplaMensal(int anoReferencia, decimal valorFaixa1, decimal valorFaixa2, decimal valorFaixa3, decimal valorFaixa4, decimal valorFaixa5, decimal valorFaixa6, decimal valorFaixa7, decimal valorFaixa8, decimal valorFaixa9, decimal valorFaixa10)
        {
            var natureza = new NaturezaFinanceira { NaturezaFinanceiraID = 1, CreditoPlanoContasContabilID = 1, DebitoPlanoContasContabilID = 1 };

            var faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(0)
                .ComFim(200)
                .ComValor(valorFaixa1)
                .ComFaixaCriterioCobrancaID(1)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(200.01)
                .ComFim(300)
                .ComValor(valorFaixa2)
                .ComFaixaCriterioCobrancaID(2)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(300.01)
                .ComFim(500)
                .ComValor(valorFaixa3)
                .ComFaixaCriterioCobrancaID(3)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(500.01)
                .ComFim(1000)
                .ComValor(valorFaixa4)
                .ComFaixaCriterioCobrancaID(4)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(1000.01)
                .ComFim(2000)
                .ComValor(valorFaixa5)
                .ComFaixaCriterioCobrancaID(5)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(2000.01)
                .ComFim(3000)
                .ComValor(valorFaixa6)
                .ComFaixaCriterioCobrancaID(6)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(3000.01)
                .ComFim(4000)
                .ComValor(valorFaixa7)
                .ComFaixaCriterioCobrancaID(7)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(4000.01)
                .ComFim(8000)
                .ComValor(valorFaixa8)
                .ComFaixaCriterioCobrancaID(8)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(8000.01)
                .ComFim(15000)
                .ComValor(valorFaixa9)
                .ComFaixaCriterioCobrancaID(9)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(15000.01)
                .ComValor(valorFaixa10)
                .ComFaixaCriterioCobrancaID(10)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            _faixas.Add(faixa);

            _tipoCriterioCobranca = new TipoCriterioCobranca();

            return this;
        }

        internal CriterioCobrancaBuilder AdicionarAcrescimoDecrescimo(AcrescimoDecrescimo acrescimoDecrescimo)
        {
            _acrescimoDecrescimos.Add(acrescimoDecrescimo);
            return this;
        }

        internal CriterioCobrancaBuilder AdicionarFaixa(FaixaCriterioCobranca faixa)
        {
            _faixas.Add(faixa);
            return this;
        }

        internal CriterioCobranca Criar()
        {
            var criterioCobranca = new CriterioCobranca
            {
                CriterioCobrancaID = _criterioCobrancaID,
                NaturezaFinanceiraID = _naturezaFinanceiraID,
                TipoCriterioCobrancaID = _tipoCriterioCobrancaID,
                CobrancaValorID = _cobrancaValorID,
                Valor = _valor,
                ValorComDesconto = _valorComDesconto,
                QuantidadeMaximaParcelamento = _quantidadeMaximaParcelamento,
                TabelaFaixaReferencia = _tabelaFaixaReferencia,
                CampoRetornoFaixaReferencia = _campoRetornoFaixaReferencia,
                CampoPrimaryKeyFaixaReferencia = _campoPrimaryKeyFaixaReferencia,
                AnoReferencia = _anoReferencia,
                QuantidadeDiasAVencer = _quantidadeDiasAVencer,
                ValorMutavel = _valorMutavel,
                PermiteBoletoManual = _permiteBoletoManual,
                SituacaoValorID = _situacaoValorID,
                AcrescimosDecrescimos = _acrescimoDecrescimos,
                Faixas = _faixas,
                NaturezaFinanceira = _naturezaFinanceira,
                TipoCriterioCobranca = _tipoCriterioCobranca,
                ValorMinimoParcela = valorMinimoParcela
            };

            return criterioCobranca;
        }
    }
}