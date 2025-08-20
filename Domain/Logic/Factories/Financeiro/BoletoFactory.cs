using Domain.Logic.Entities.Financeiro.Boleto;

namespace Domain.Logic.Factories.Financeiro
{
    using Interfaces.Factories.Financeiro;
    using Entities.Financeiro;
    using Cadastro;
    using Interfaces.Factories.Cadastro;
    using static System.DateTime;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using System.Collections.Generic;

    public class BoletoFactory : IBoletoFactory
    {
        private readonly IPessoaFactory pessoaFactory;
        private Boleto _boleto;

        public BoletoFactory()
        {
            pessoaFactory = new PessoaFactory();
        }

        public Boleto BoletoComPagadorComEnderecoDeCorrespondencia
        {
            get
            {
                MontarBoletoBasico();
                return _boleto;
            }
        }

        public Boleto BoletoComPagadorSemEnderecoDeCorrespondencia
        {
            get
            {
                MontarBoletoBasico();
                _boleto.PagadorPessoa = pessoaFactory.PessoaSemEnderecoDeCorrespondecia;
                return _boleto;
            }
        }

        public Boleto BoletoComValorDiferenteDoValorDasGuias
        {
            get
            {
                MontarBoletoBasico();
                _boleto.Valor = 50;
                _boleto.Guias = new List<Guia> { new Guia(1, 100, Today.Year, 1, 1, 1, 1, Today, 1, EFormaPagamento.Boleto_Bancário) { NaturezaFinanceira = new NaturezaFinanceira { NaturezaFinanceiraID = 1, GrupoParticionamentoID = 1 } } };

                return _boleto;
            }
        }

        public Boleto BoletoComValorIgualAoValorDasGuias
        {
            get
            {
                MontarBoletoBasico();
                return _boleto;
            }
        }

        public Boleto BoletoComValorInferiorA10Reais
        {
            get
            {
                MontarBoletoBasico();
                _boleto.Valor = 9;

                return _boleto;
            }
        }

        public Boleto BoletoComNossoNumero
        {
            get
            {
                MontarBoletoBasico();
                _boleto.NossoNumero = "000000000000000000";
                return _boleto;
            }
        }

        private void MontarBoletoBasico()
        {
            _boleto = new Boleto
            {
                BoletoID = 1,
                NossoNumero = string.Empty,
                BeneficiarioContaBancariaID = 1,
                CarteiraCobrancaValorID = ECarteiraCobranca.RG,
                Valor = 100,
                DataVencimento = Today,
                DataDocumento = Now,
                PagadorPessoaID = 1,
                SituacaoValorID = ESituacaoBoleto.PENDENTE,
                Mensagem = string.Empty,
                MensagemCriteriosCobranca = string.Empty
            };
            _boleto.Guias.Add(new Guia(1, 100, Today.Year, 1, 1, 1, 1, Today, 1, EFormaPagamento.Boleto_Bancário) { NaturezaFinanceira = new NaturezaFinanceira { NaturezaFinanceiraID = 1, GrupoParticionamentoID = 1 } });
            _boleto.PagadorPessoa = pessoaFactory.PessoaComEnderecoDeCorrespondecia;
        }
    }
}