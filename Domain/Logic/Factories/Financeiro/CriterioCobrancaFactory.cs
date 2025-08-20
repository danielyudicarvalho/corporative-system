namespace Domain.Logic.Factories.Financeiro
{
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Financeiro;
    using FluentDateTime;
    using Interfaces.Factories.Financeiro;
    using System;
    using System.Collections.Generic;
    public class CriterioCobrancaFactory : ICriterioCobrancaFactory
    {
        private CriterioCobranca _criterioCobranca;

        public CriterioCobranca CriterioCobrancaSuperior(int anoReferencia, decimal valor)
        {
            MontarCriterioAnuidade(anoReferencia, valor);
            _criterioCobranca.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            return _criterioCobranca;
        }

        public CriterioCobranca CriterioCobrancaTecnico(int anoReferencia, decimal valor)
        {
            MontarCriterioAnuidade(anoReferencia, valor);
            _criterioCobranca.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico;
            return _criterioCobranca;
        }

        public CriterioCobranca CriterioCobrancaRenegociacaoEmpresa(int anoReferencia, decimal faixa1, decimal faixa2, decimal faixa3, decimal faixa4, decimal faixa5, decimal faixa6, decimal faixa7)
        {
            var criterio = CriterioCobrancaEmpresa(anoReferencia, faixa1, faixa2, faixa3, faixa4, faixa5, faixa6, faixa7);
            criterio.TipoCriterioCobrancaID = (int)ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PJ;
            return criterio;
        }

        public CriterioCobranca CriterioCobrancaEmpresa(int anoReferencia, decimal faixa1, decimal faixa2, decimal faixa3, decimal faixa4, decimal faixa5, decimal faixa6, decimal faixa7)
        {
            MontarCriterioAnuidade(anoReferencia, faixa2);
            _criterioCobranca.TipoCriterioCobrancaID = (int)ETipoCriterioCobrancaAnuidade.Anuidade_PJ;

            var natureza = _criterioCobranca.NaturezaFinanceira;
            _criterioCobranca.NaturezaFinanceiraID = null;
            _criterioCobranca.NaturezaFinanceira = null;
            _criterioCobranca.Valor = null;

            _criterioCobranca.Faixas.Add(new FaixaCriterioCobranca { FaixaCriterioCobrancaID = 1, CriterioCobrancaID = 1, NaturezaFinanceira = natureza, NaturezaFinanceiraID = 1, Inicio = new decimal(0.00), Fim = new decimal(50000.00), Valor = faixa1 });
            _criterioCobranca.Faixas.Add(new FaixaCriterioCobranca { FaixaCriterioCobrancaID = 2, CriterioCobrancaID = 1, NaturezaFinanceira = natureza, NaturezaFinanceiraID = 1, Inicio = new decimal(50000.01), Fim = new decimal(200000.00), Valor = faixa2 });
            _criterioCobranca.Faixas.Add(new FaixaCriterioCobranca { FaixaCriterioCobrancaID = 3, CriterioCobrancaID = 1, NaturezaFinanceira = natureza, NaturezaFinanceiraID = 1, Inicio = new decimal(200000.01), Fim = new decimal(500000.00), Valor = faixa3 });
            _criterioCobranca.Faixas.Add(new FaixaCriterioCobranca { FaixaCriterioCobrancaID = 4, CriterioCobrancaID = 1, NaturezaFinanceira = natureza, NaturezaFinanceiraID = 1, Inicio = new decimal(500000.01), Fim = new decimal(1000000.00), Valor = faixa4 });
            _criterioCobranca.Faixas.Add(new FaixaCriterioCobranca { FaixaCriterioCobrancaID = 5, CriterioCobrancaID = 1, NaturezaFinanceira = natureza, NaturezaFinanceiraID = 1, Inicio = new decimal(1000000.01), Fim = new decimal(2000000.00), Valor = faixa5 });
            _criterioCobranca.Faixas.Add(new FaixaCriterioCobranca { FaixaCriterioCobrancaID = 6, CriterioCobrancaID = 1, NaturezaFinanceira = natureza, NaturezaFinanceiraID = 1, Inicio = new decimal(2000000.01), Fim = new decimal(10000000.00), Valor = faixa6 });
            _criterioCobranca.Faixas.Add(new FaixaCriterioCobranca { FaixaCriterioCobrancaID = 7, CriterioCobrancaID = 1, NaturezaFinanceira = natureza, NaturezaFinanceiraID = 1, Inicio = new decimal(10000000.01), Valor = faixa7 });
            return _criterioCobranca;
        }

        private void MontarCriterioAnuidade(int anoReferencia, decimal valor)
        {
            _criterioCobranca = new CriterioCobranca
            {
                CriterioCobrancaID = 1,
                AnoReferencia = anoReferencia,
                Valor = valor,
                NaturezaFinanceiraID = 1,
                NaturezaFinanceira = new NaturezaFinanceira { NaturezaFinanceiraID = 1, CreditoPlanoContasContabilID = 1, DebitoPlanoContasContabilID = 1,GrupoParticionamentoID = 1, GrupoParticionamento = new GrupoParticionamento {GrupoParticionamentoID = 1, Nome = "teste",SituacaoValorID =  ESituacao.ATIVO}},
                TipoCriterioCobranca = new TipoCriterioCobranca(),
                AcrescimosDecrescimos = new List<AcrescimoDecrescimo>
                {
                    new AcrescimoDecrescimo
                    {
                        AcrescimoDecrescimoID = 1,
                        DataInicio = new DateTime(anoReferencia, (int)EMes.FEVEREIRO, 1),
                        DataFim = new DateTime(anoReferencia, (int)EMes.FEVEREIRO,1).LastDayOfMonth(),
                        Porcentagem = 10,
                        CriterioCobrancaID = 1,
                        AcrescimoDecrescimoValorID = EAcrescimoDecrescimo.Desconto
                    },
                    new AcrescimoDecrescimo
                    {
                        AcrescimoDecrescimoID = 2,
                        DataInicio = new DateTime(anoReferencia, (int)EMes.JANEIRO, 1),
                        DataFim = new DateTime(anoReferencia, (int)EMes.JANEIRO, 31),
                        Porcentagem = 15,
                        CriterioCobrancaID = 1,
                        AcrescimoDecrescimoValorID = EAcrescimoDecrescimo.Desconto
                    },
                    new AcrescimoDecrescimo
                    {
                        AcrescimoDecrescimoID = 3,
                        DataInicio = new DateTime(anoReferencia, (int)EMes.ABRIL, 1),
                        DataFim = new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31),
                        Porcentagem = 20,
                        CriterioCobrancaID = 1,
                        AcrescimoDecrescimoValorID = EAcrescimoDecrescimo.Multa,
                        NaturezaFinanceiraID = 1,
                        NaturezaFinanceira = new NaturezaFinanceira { NaturezaFinanceiraID = 1, CreditoPlanoContasContabilID = 1, DebitoPlanoContasContabilID = 1 }
                    },
                    new AcrescimoDecrescimo
                    {
                        AcrescimoDecrescimoID = 3,
                        DataInicio = new DateTime(anoReferencia, (int)EMes.ABRIL, 1),
                        DataFim = new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31),
                        Porcentagem = 20,
                        CriterioCobrancaID = 1,
                        AcrescimoDecrescimoValorID = EAcrescimoDecrescimo.Multa_Moratória_2ª_Via,
                        NaturezaFinanceiraID = 1,
                        NaturezaFinanceira = new NaturezaFinanceira { NaturezaFinanceiraID = 1, CreditoPlanoContasContabilID = 1, DebitoPlanoContasContabilID = 1 }
                    },
                    new AcrescimoDecrescimo
                    {
                        AcrescimoDecrescimoID = 4,
                        DataInicio = new DateTime(anoReferencia, (int)EMes.JANEIRO, 1),
                        DataFim = new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31),
                        Porcentagem = 90,
                        CriterioCobrancaID = 1,
                        AcrescimoDecrescimoValorID = EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave,
                        NaturezaFinanceiraID = 1,
                        NaturezaFinanceira = new NaturezaFinanceira { NaturezaFinanceiraID = 1, CreditoPlanoContasContabilID = 1, DebitoPlanoContasContabilID = 1 }
                    },
                    new AcrescimoDecrescimo
                    {
                        AcrescimoDecrescimoID = 5,
                        DataInicio = new DateTime(anoReferencia, (int)EMes.JANEIRO, 1),
                        DataFim = new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31),
                        Porcentagem = 90,
                        CriterioCobrancaID = 1,
                        AcrescimoDecrescimoValorID = EAcrescimoDecrescimo.Desconto_recém___formado,
                        NaturezaFinanceiraID = 1,
                        NaturezaFinanceira = new NaturezaFinanceira { NaturezaFinanceiraID = 1, CreditoPlanoContasContabilID = 1, DebitoPlanoContasContabilID = 1 }
                    },
                    new AcrescimoDecrescimo
                    {
                        AcrescimoDecrescimoID = 6,
                        DataInicio = new DateTime(anoReferencia, (int)EMes.JANEIRO, 1),
                        DataFim = new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31),
                        Porcentagem = 50,
                        CriterioCobrancaID = 1,
                        AcrescimoDecrescimoValorID = EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS,
                        NaturezaFinanceiraID = 1,
                        NaturezaFinanceira = new NaturezaFinanceira { NaturezaFinanceiraID = 1, CreditoPlanoContasContabilID = 1, DebitoPlanoContasContabilID = 1 }
                    },
                    new AcrescimoDecrescimo
                    {
                        AcrescimoDecrescimoID = 7,
                        DataInicio = new DateTime(anoReferencia, (int)EMes.JANEIRO, 1),
                        DataFim = new DateTime(anoReferencia, (int)EMes.DEZEMBRO, 31),
                        Porcentagem = 90,
                        CriterioCobrancaID = 1,
                        AcrescimoDecrescimoValorID = EAcrescimoDecrescimo.Desconto_empresário_individual,
                        NaturezaFinanceiraID = 1,
                        NaturezaFinanceira = new NaturezaFinanceira { NaturezaFinanceiraID = 1, CreditoPlanoContasContabilID = 1, DebitoPlanoContasContabilID = 1 }
                    }
                }
            };
        }
    }
}