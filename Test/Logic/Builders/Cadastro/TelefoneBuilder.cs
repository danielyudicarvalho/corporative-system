namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.ConstantTypes;

    internal class TelefoneBuilder
    {
        private int _telefoneID;
        private int? _pessoaID;
        private ETipoTelefone _tipoTelefoneValorID;
        private string _ddd;
        private string _numero;
        private EOperadora? _operadoraValorID;
        private string _contato;
        private Pessoa _pessoa;
        private ESituacaoTelefone _situcaoTelefone;

        internal static TelefoneBuilder CriarUmNovoTelefone()
        {
            return new TelefoneBuilder();
        }

        internal TelefoneBuilder ComTelefoneID(int telefoneID)
        {
            _telefoneID = telefoneID;
            return this;
        }

        internal TelefoneBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal TelefoneBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            _pessoaID = pessoa.PessoaID;
            return this;
        }

        internal TelefoneBuilder ComTipoTelefone(ETipoTelefone tipoTelefoneValorID)
        {
            _tipoTelefoneValorID = tipoTelefoneValorID;
            return this;
        }

        internal TelefoneBuilder ComDDD(string ddd)
        {
            _ddd = ddd;
            return this;
        }

        internal TelefoneBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal TelefoneBuilder ComOperadora(EOperadora operadoraValorID)
        {
            _operadoraValorID = operadoraValorID;
            return this;
        }

        internal TelefoneBuilder ComContato(string contato)
        {
            _contato = contato;
            return this;
        }

        internal TelefoneBuilder ComSituacao(ESituacaoTelefone situacao)
        {
            _situcaoTelefone = situacao;
            return this;
        }

        internal TelefoneBuilder Com()
        {
            return this;
        }

        internal Telefone Criar()
        {
            return new Telefone
            {
                Pessoa = _pessoa,
                Contato = _contato,
                DDD = _ddd,
                Numero = _numero,
                OperadoraValorID = _operadoraValorID,
                PessoaID = _pessoaID,
                TelefoneID = _telefoneID,
                SituacaoValorID = _situcaoTelefone,
                TipoTelefoneValorID = _tipoTelefoneValorID
            };
        }
    }
}