namespace Domain.Logic.Factories.Financeiro.Anuidade
{
    using System;
    using System.Collections.Generic;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Atendimento;
    using Entities.DepartamentoAssessoriaTecnica;
    using Entities.Financeiro;
    using Interfaces.Factories.Financeiro.Anuidade;
    using Interfaces.Factories.Cadastro;
    using Cadastro;
    using Interfaces.Factories.Financeiro;

    public class AnuidadeFactory : IAnuidadeFactory
    {
        private Titulo _titulo;
        private readonly IPessoaFactory pessoaFactory;
        private readonly IBoletoFactory boletoFactory;
        private readonly int anoAnuidade;
        private readonly decimal valorAnuidadeTecnico;
        private readonly decimal valorAnuidadeSuperior;
        private readonly decimal valorAnuidadeEmpresaSistema;

        public AnuidadeFactory(int anoAnuidade, decimal valorAnuidadeTecnico, decimal valorAnuidadeSuperior, decimal valorAnuidadeEmpresaSistema)
        {
            this.anoAnuidade = anoAnuidade;
            this.valorAnuidadeTecnico = valorAnuidadeTecnico;
            this.valorAnuidadeSuperior = valorAnuidadeSuperior;
            this.valorAnuidadeEmpresaSistema = valorAnuidadeEmpresaSistema;

            pessoaFactory = new PessoaFactory();
            boletoFactory = new BoletoFactory();
        }

        public Titulo AnuidadeCancelada
        {
            get
            {
                MontarTituloBasico();
                _titulo.SituacaoValorID = ESituacaoTitulo.CANCELADO;

                return _titulo;
            }
        }

        public Titulo AnuidadeComSaldoZerado
        {
            get
            {
                MontarTituloBasico();
                _titulo.Saldo = 0;
                return _titulo;
            }
        }

        public Titulo AnuidadeComMovimento
        {
            get
            {
                MontarTituloBasico();
                _titulo.Movimentos = new List<TituloMovimento> { new TituloMovimento { Valor = 10 } };
                return _titulo;
            }
        }

        public Titulo AnuidadeGeradaPorSolicitacaoAposJaneiro
        {
            get
            {
                MontarTituloBasico();
                _titulo.ServicoID = (int)EServicoAnuidadePessoaFisica.Registro;
                _titulo.DataCadastro = new DateTime(anoAnuidade, 2, 1);
                _titulo.Solicitacoes.Add(new Solicitacao
                {
                    Processo = new Processo
                    {
                        VotacoesProcesso = new List<VotacaoProcesso>
                        {
                            new VotacaoProcesso
                            {
                                AreaResponsavelProcesso = new AreaResponsavelProcesso { SituacaoValorID =  ESituacaoAreaResponsavelProcessoAtendimento.DEFERIDO },
                                ExecutouRotina = true, DataExecucao = new DateTime(anoAnuidade, 2, 1)
                            }
                        }
                    }
                });
                return _titulo;
            }
        }

        public Titulo AnuidadeRenegociacaoSemExercicioCorrente
        {
            get
            {
                MontarTituloBasico();
                _titulo.TitulosOrigem = new List<Titulo>
                {
                    new Titulo { DataVencimento = DateTime.Today.AddYears(-1) }
                };
                return _titulo;
            }
        }

        public Titulo AnuidadeComVencimentoAteMarco
        {
            get
            {
                MontarTituloBasico();
                _titulo.DataVencimento = new DateTime(anoAnuidade, 3, 31);
                return _titulo;
            }
        }

        public Titulo Anuidade
        {
            get
            {
                MontarTituloBasico();
                return _titulo;
            }
        }

        public Titulo Anuidade90PorCentoNivelTecnico
        {
            get
            {
                MontarTituloBasico();
                _titulo.Valor = valorAnuidadeTecnico - valorAnuidadeTecnico / 100 * 90;
                _titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico;
                return _titulo;
            }
        }

        public Titulo AnuidadeJaParcelada
        {
            get
            {
                MontarTituloBasico();
                _titulo.TotalParcelas = 5;
                return _titulo;
            }
        }

        public Titulo AnuidadeGeradaPorSolicitacaoDeInterrupcao
        {
            get
            {
                MontarTituloBasico();
                _titulo.ServicoID = (int)EServicoAnuidadePessoaFisica.Interrupção_de_Registro;
                return _titulo;
            }
        }

        private void MontarTituloBasico()
        {
            _titulo = new Titulo
            {
                Valor = 100,
                Saldo = 100,
                DataVencimento = new DateTime(anoAnuidade, DateTime.Today.Month, DateTime.Today.Day),
                PessoaID = 1,
                Pessoa = pessoaFactory.PessoaComEnderecoDeCorrespondecia,
                SituacaoValorID = ESituacaoTitulo.ATIVO,
                TotalParcelas = 1,
                Guias = new List<Guia>
                {
                    new Guia(1, 100, anoAnuidade, 1, 1, 1, 1, DateTime.Today, 1, EFormaPagamento.Boleto_Bancário)
                    {
                        Boleto = boletoFactory.BoletoComValorIgualAoValorDasGuias
                    }
                }
            };
        }
    }
}