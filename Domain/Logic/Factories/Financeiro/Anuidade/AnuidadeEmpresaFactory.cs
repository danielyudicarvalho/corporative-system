using System;
using System.Collections.Generic;
using static  System.DateTime;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.Entities.Anuidade;
using Domain.Logic.Entities.Financeiro;
using Domain.Logic.Entities.Financeiro.Boleto;
using Domain.Logic.Interfaces.Factories.Financeiro.Anuidade;
using Commons.Util;

namespace Domain.Logic.Factories.Financeiro.Anuidade
{
    public class AnuidadeEmpresaFactory : IAnuidadeEmpresaFactory
    {
        private AnuidadeEmpresa _anuidadeEmpresa;

        public AnuidadeEmpresa AnuidadeEmpresaEmAberto
        {
            get
            {
                MontarAnuidadeEmpresaBasica();
                _anuidadeEmpresa.TipoAnuidadeValorID = ETipoAnuidade.Integral;

                return _anuidadeEmpresa;
            }
        }

        public AnuidadeEmpresa AnuidadeEmpresaDoExercicioPaga
        {
            get
            {
                MontarAnuidadeEmpresaBasica();
                _anuidadeEmpresa.TipoAnuidadeValorID = ETipoAnuidade.Integral;
                _anuidadeEmpresa.Ano = Today.Year;
                _anuidadeEmpresa.DataPagamento = Today;
                _anuidadeEmpresa.Parcelas.Add(new AnuidadeEmpresaParcela { NumeroParcela = 1, DataPagamento = Today, ValorPago = 10, DataVencimento = Today,SituacaoValorID = ESituacaoAnuidade.ATIVA, Boleto = new Boleto { Valor = 10 } });

                return _anuidadeEmpresa;
            }
        }

        public AnuidadeEmpresa AnuidadeEmpresaPrimeiraAnuidadeEmAberto
        {
            get
            {
                MontarAnuidadeEmpresaBasica();
                _anuidadeEmpresa.TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
                _anuidadeEmpresa.Parcelas.Add(new AnuidadeEmpresaParcela { NumeroParcela = 1, DataVencimento = Today.AddMonths(-1), SituacaoValorID = ESituacaoAnuidade.ATIVA, Boleto = new Boleto { Valor = 10 } });

                return _anuidadeEmpresa;
            }
        }

        public AnuidadeEmpresa AnuidadeEmpresaRenegociacaoEmAberto
        {
            get
            {
                MontarAnuidadeEmpresaBasica();
                _anuidadeEmpresa.Titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Renegociação_Anuidade_PJ;
                _anuidadeEmpresa.Parcelas.Add(new AnuidadeEmpresaParcela { NumeroParcela = 1, DataVencimento = Today.AddMonths(-1), SituacaoValorID = ESituacaoAnuidade.ATIVA, Boleto = new Boleto { Valor = 10 } });

                return _anuidadeEmpresa;
            }
        }

        public AnuidadeEmpresa AnuidadeEmpresaExercicioAnteriorEmAberto
        {
            get
            {
                MontarAnuidadeEmpresaBasica();
                _anuidadeEmpresa.Ano = Today.Year - 1;

                return _anuidadeEmpresa;
            }
        }
        


        public AnuidadeEmpresa AnuidadeEmpresaComParcelamentoEmAberto
        {
            get
            {
                MontarAnuidadeEmpresaBasica();
                _anuidadeEmpresa.EhParcelamento = true;
                _anuidadeEmpresa.Parcelas = new List<AnuidadeEmpresaParcela>
                {
                    new AnuidadeEmpresaParcela { NumeroParcela = 1,DataPagamento = Today.AddMonths(-3), ValorPago =  10,DataVencimento = Today.AddMonths(-3),SituacaoValorID = ESituacaoAnuidade.ATIVA, Boleto = new Boleto { Valor = 10 } },
                    new AnuidadeEmpresaParcela { NumeroParcela = 2,DataVencimento = Today.AddMonths(-2),SituacaoValorID = ESituacaoAnuidade.ATIVA, Boleto = new Boleto { Valor = 10 } },
                    new AnuidadeEmpresaParcela { NumeroParcela = 3,DataVencimento = Today.AddMonths(-1),SituacaoValorID = ESituacaoAnuidade.ATIVA, Boleto = new Boleto { Valor = 10 } }
                };

                return _anuidadeEmpresa;
            }
        }

        public AnuidadeEmpresa AnuidadeEmpresaComParcelamentoEmDia
        {
            get
            {
                MontarAnuidadeEmpresaBasica();
                _anuidadeEmpresa.DataPagamento = Today;
                _anuidadeEmpresa.Ano = Today.Year;
                _anuidadeEmpresa.Parcelas = new List<AnuidadeEmpresaParcela>
                {
                    new AnuidadeEmpresaParcela { NumeroParcela = 1,DataVencimento = Today, DataPagamento = Today, ValorPago = 10,SituacaoValorID = ESituacaoAnuidade.ATIVA, Boleto = new Boleto { Valor = 10 } },
                    new AnuidadeEmpresaParcela { NumeroParcela = 2,DataVencimento = Today.AddMonths(1),SituacaoValorID = ESituacaoAnuidade.ATIVA, Boleto = new Boleto { Valor = 10 } },
                    new AnuidadeEmpresaParcela { NumeroParcela = 3,DataVencimento = Today.AddMonths(2),SituacaoValorID = ESituacaoAnuidade.ATIVA, Boleto = new Boleto { Valor = 10 } }
                };

                return _anuidadeEmpresa;
            }
        }

        public AnuidadeEmpresa GeraAnuidadeEmAberto(int ano)
        {
            MontarAnuidadeEmpresaBasica();

            var data = Today.Month == EMes.FEVEREIRO.ToInt16() && Today.Day == 29 && !DateTime.IsLeapYear(ano) ?
              new DateTime(ano, Today.Month, 28) : new DateTime(ano, Today.Month, Today.Day);

            _anuidadeEmpresa.Ano = ano;
            _anuidadeEmpresa.Parcelas.Add(new AnuidadeEmpresaParcela { NumeroParcela = 1, DataVencimento = data.AddMonths(2), SituacaoValorID = ESituacaoAnuidade.ATIVA, Boleto = new Boleto { Valor = 10 } });

            return _anuidadeEmpresa;
        }

        public AnuidadeEmpresa CriaAnuidade(int ano)
        {
            MontarAnuidadeEmpresaBasica();
            _anuidadeEmpresa.Ano = ano;


            return _anuidadeEmpresa;
        }

        private void MontarAnuidadeEmpresaBasica()
        {
            _anuidadeEmpresa = new AnuidadeEmpresa
            {
                SituacaoValorID =  ESituacaoAnuidade.ATIVA,
                TipoAnuidadeValorID =  ETipoAnuidade.Integral,
                Titulo = new Titulo { DataVencimento  = Now, Valor = 100}
            };
        }
    }
}