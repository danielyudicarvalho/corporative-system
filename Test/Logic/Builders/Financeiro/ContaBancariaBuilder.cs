namespace Test.Logic.Builders.Financeiro
{
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Financeiro;

    internal class ContaBancariaBuilder
    {
        private int _contaBancariaID { get; set; }
        private int _pessoaID { get; set; }
        private EContaBancaria _contaBancariaValorID { get; set; }
        private int _bancoID { get; set; }
        private string _agenciaNumero { get; set; }
        private string _agenciaDigito { get; set; }
        private string _contaNumero { get; set; }
        private string _contaDigito { get; set; }
        private int? _codigoOperacao { get; set; }
        private ECarteiraCobranca? _carteiraCobrancaValorID { get; set; }
        private ESituacaoContaBancaria _situacaoValorID { get; set; }
        private Banco _banco;
        private Pessoa _pessoa;

        private IList<ContaBancariaConvenio> convenios = new List<ContaBancariaConvenio>();

        internal static ContaBancariaBuilder CriarUmaNovaContaBancaria()
        {
            return new ContaBancariaBuilder();
        }

        internal ContaBancariaBuilder ComContacaBancariaID(int contaBancariaID)
        {
            _contaBancariaID = contaBancariaID;
            return this;
        }

        internal ContaBancariaBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal ContaBancariaBuilder AdicionarConvenio(ContaBancariaConvenio convenio)
        {
            convenios.Add(convenio);
            return this;
        }

        internal ContaBancariaBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            _pessoaID = pessoa.PessoaID;
            return this;
        }

        internal ContaBancariaBuilder ComTipoContaBancaria(EContaBancaria contaBancariaValorID)
        {
            _contaBancariaValorID = contaBancariaValorID;
            return this;
        }

        internal ContaBancariaBuilder ComBancoID(int bancoID)
        {
            _bancoID = bancoID;
            return this;
        }

        internal ContaBancariaBuilder ComBanco(Banco banco)
        {
            _banco = banco;
            _bancoID = banco.BancoID;
            return this;
        }

        internal ContaBancariaBuilder ComAgenciaNumero(string agenciaNumero)
        {
            _agenciaNumero = agenciaNumero;
            return this;
        }

        internal ContaBancariaBuilder ComAgenciaDigito(string agenciaDigito)
        {
            _agenciaDigito = agenciaDigito;
            return this;
        }

        internal ContaBancariaBuilder ComContaNumero(string contaNumero)
        {
            _contaNumero = contaNumero;
            return this;
        }

        internal ContaBancariaBuilder ComContaDigito(string contaDigito)
        {
            _contaDigito = contaDigito;
            return this;
        }

        internal ContaBancariaBuilder ComCarteiraCobranca(ECarteiraCobranca carteiraCobrancaValorID)
        {
            _carteiraCobrancaValorID = carteiraCobrancaValorID;
            return this;
        }

        internal ContaBancariaBuilder ComSituacao(ESituacaoContaBancaria situacao)
        {
            _situacaoValorID = situacao;
            return this;
        }

        internal ContaBancaria Criar()
        {
            return new ContaBancaria
            {
                Pessoa = _pessoa,
                AgenciaNumero = _agenciaNumero,
                ContaBancariaValorID = _contaBancariaValorID,
                BancoID = _bancoID,
                PessoaID = _pessoaID,
                ContaDigito = _contaDigito,
                AgenciaDigito = _agenciaDigito,
                ContaNumero = _contaNumero,
                SituacaoValorID = _situacaoValorID,
                CodigoOperacao = _codigoOperacao,
                Banco = _banco,
                ContaBancariaID = _contaBancariaID,
                CarteiraCobrancaValorID = _carteiraCobrancaValorID,
                Convenios = convenios
            };
        }
    }
}