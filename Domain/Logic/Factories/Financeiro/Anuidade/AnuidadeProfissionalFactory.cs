using Domain.Logic.Entities.Anuidade;
using Domain.Logic.Entities.Financeiro.Boleto;

namespace Domain.Logic.Factories.Financeiro.Anuidade
{
    using Interfaces.Factories.Financeiro.Anuidade;
    using Entities.Financeiro;
    using ConstantTypes.Financeiro;
    using static System.DateTime;
    using System.Collections.Generic;
    using ConstantTypes;

    public class AnuidadeProfissionalFactory : IAnuidadeProfissionalFactory
    {
        private AnuidadeProfissional _anuidadeProfissional;
        private readonly int exercicioGeracaoAnuidade;

        public AnuidadeProfissionalFactory(int exercicioGeracaoAnuidade)
        {
            this.exercicioGeracaoAnuidade = exercicioGeracaoAnuidade;
        }

        public AnuidadeProfissional AnuidadeProfissionalEmAberto
        {
            get
            {
                MontarAnuidadeProfissionalBasica();
                return _anuidadeProfissional;
            }
        }

        public AnuidadeProfissional AnuidadeProfissionalPrimeiraAnuidadeEmAberto
        {
            get
            {
                MontarAnuidadeProfissionalBasica();
                _anuidadeProfissional.TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;

                return _anuidadeProfissional;
            }
        }

        public AnuidadeProfissional AnuidadeProfissionalRenegociacaoEmAberto
        {
            get
            {
                MontarAnuidadeProfissionalBasica();
                _anuidadeProfissional.Titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior;

                return _anuidadeProfissional;
            }
        }

        public AnuidadeProfissional AnuidadeProfissionalExercicioAnteriorEmAberto
        {
            get
            {
                MontarAnuidadeProfissionalBasica();
                _anuidadeProfissional.Ano = exercicioGeracaoAnuidade - 1;

                return _anuidadeProfissional;
            }
        }

        public AnuidadeProfissional AnuidadeProfissionalExercicioAnteriorEmAbertoCancelado
        {
            get
            {
                MontarAnuidadeProfissionalBasica();
                _anuidadeProfissional.Ano = exercicioGeracaoAnuidade - 1;
                _anuidadeProfissional.SituacaoValorID = ESituacaoAnuidade.CANCELADA;
                return _anuidadeProfissional;
            }
        }

        public AnuidadeProfissional AnuidadeProfissionalComMaisDeUmaParcelaEComAprimeiraParcelaPaga
        {
            get
            {
                MontarAnuidadeProfissionalBasica();
                _anuidadeProfissional.EhParcelamento = true;
                _anuidadeProfissional.DataPagamento = Today;
                _anuidadeProfissional.Parcelas = new List<AnuidadeProfissionalParcela>
                {
                    new AnuidadeProfissionalParcela { SituacaoValorID = ESituacaoAnuidade.ATIVA, NumeroParcela = 1, DataPagamento = Today, ValorPago = 10, Boleto = new Boleto { Valor = 10 } },
                    new AnuidadeProfissionalParcela { SituacaoValorID = ESituacaoAnuidade.ATIVA, NumeroParcela = 2, Boleto = new Boleto { Valor = 10 } },
                    new AnuidadeProfissionalParcela { SituacaoValorID = ESituacaoAnuidade.ATIVA, NumeroParcela = 3, Boleto = new Boleto { Valor = 10 } }
                };

                return _anuidadeProfissional;
            }
        }

        public AnuidadeProfissional AnuidadeProfissionalComParcelamentoEmDia
        {
            get
            {
                MontarAnuidadeProfissionalBasica();
                _anuidadeProfissional.DataPagamento = Today;
                _anuidadeProfissional.Ano = Today.Year;
                _anuidadeProfissional.Parcelas = new List<AnuidadeProfissionalParcela>
                {
                    new AnuidadeProfissionalParcela { SituacaoValorID = ESituacaoAnuidade.ATIVA, NumeroParcela = 1,DataVencimento = Today, DataPagamento = Today, ValorPago = 10, Boleto = new Boleto { Valor = 10 } },
                    new AnuidadeProfissionalParcela { SituacaoValorID = ESituacaoAnuidade.ATIVA, NumeroParcela = 2,DataVencimento = Today.AddMonths(1), Boleto = new Boleto { Valor = 10 } },
                    new AnuidadeProfissionalParcela { SituacaoValorID = ESituacaoAnuidade.ATIVA, NumeroParcela = 3,DataVencimento = Today.AddMonths(2), Boleto = new Boleto { Valor = 10 } }
                };

                return _anuidadeProfissional;
            }
        }

        public AnuidadeProfissional AnuidadeProfissionalExercicioAnteriorQuite
        {
            get
            {
                MontarAnuidadeProfissionalBasica();
                _anuidadeProfissional.DataPagamento = Today;
                _anuidadeProfissional.Ano = exercicioGeracaoAnuidade - 1;
                return _anuidadeProfissional;
            }
        }

        public AnuidadeProfissional AnuidadeProfissionalRecebidaDoConfeaEmAberto
        {
            get
            {
                MontarAnuidadeProfissionalBasica();
                _anuidadeProfissional.SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Recebida;
                _anuidadeProfissional.SituacaoPagamentoValorID = ESituacaoPagamento.Aberto;
                return _anuidadeProfissional;
            }
        }

        private void MontarAnuidadeProfissionalBasica()
        {
            _anuidadeProfissional = new AnuidadeProfissional
            {
                TipoAnuidadeValorID = ETipoAnuidade.Integral,
                Ano = exercicioGeracaoAnuidade,
                SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Pendente,
                SituacaoValorID = ESituacaoAnuidade.ATIVA,
                Titulo = new Titulo
                {
                    DataVencimento = Today,
                    SituacaoValorID = ESituacaoTitulo.ATIVO,
                    Guias = new List<Guia>
                    {
                        new Guia(1, 10, exercicioGeracaoAnuidade,1, 1, 1, 1, Today, 1, EFormaPagamento.Boleto_Bancário) { BoletoID = 1, Boleto = new Boleto() }
                    }
                }
            };
            _anuidadeProfissional.Titulo.AnuidadesProfissional.Add(_anuidadeProfissional);
        }
    }
}