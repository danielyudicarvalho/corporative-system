namespace Test.Logic.Builders.Cadastro.Endereco
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;

    internal class EnderecoBuilder
    {
        private int _enderecoID;
        private ETipoEndereco _tipoEnderecoValorID;
        private int? _pessoaID;
        private string _logradouro;
        private string _numero;
        private string _cep;
        private int? _paisID;
        private string _bairro;
        private int _municipioID;
        private string _complemento;
        private ESituacaoEndereco _situacaoValorID;
        private string _caixaPostal;
        private Municipio _municipio;
        private Pais _pais;

        internal static EnderecoBuilder CriarUmNovoEndereco()
        {
            return new EnderecoBuilder();
        }

        internal EnderecoBuilder ComEnderecoID(int enderecoID)
        {
            _enderecoID = enderecoID;
            return this;
        }

        internal EnderecoBuilder ComTipoEndereco(ETipoEndereco tipoEnderecoValorID)
        {
            _tipoEnderecoValorID = tipoEnderecoValorID;
            return this;
        }

        internal EnderecoBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal EnderecoBuilder ComLogradouro(string logradouro)
        {
            _logradouro = logradouro;
            return this;
        }

        internal EnderecoBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal EnderecoBuilder ComCep(string cep)
        {
            _cep = cep;
            return this;
        }

        internal EnderecoBuilder ComPaisID(int paisID)
        {
            _paisID = paisID;
            return this;
        }

        internal EnderecoBuilder ComBairro(string bairro)
        {
            _bairro = bairro;
            return this;
        }

        internal EnderecoBuilder ComMunicipioID(int municipioID)
        {
            _municipioID = municipioID;
            return this;
        }

        internal EnderecoBuilder ComComplemento(string complemento)
        {
            _complemento = complemento;
            return this;
        }

        internal EnderecoBuilder ComSituacao(ESituacaoEndereco situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal EnderecoBuilder ComCaixaPostal(string caixaPostal)
        {
            _caixaPostal = caixaPostal;
            return this;
        }

        internal EnderecoBuilder ComMunicipio(Municipio municipio)
        {
            _municipioID = municipio.MunicipioID;
            _municipio = municipio;
            return this;
        }

        internal EnderecoBuilder ComPais(Pais pais)
        {
            _pais = pais;
            return this;
        }

        internal Endereco Criar()
        {
            return new Endereco
            {
                EnderecoID = _enderecoID,
                TipoEnderecoValorID = _tipoEnderecoValorID,
                PessoaID = _pessoaID,
                Logradouro = _logradouro,
                Numero = _numero,
                Cep = _cep,
                PaisID = _paisID,
                Bairro = _bairro,
                MunicipioID = _municipioID,
                Complemento = _complemento,
                SituacaoValorID = _situacaoValorID,
                CaixaPostal = _caixaPostal,
                Municipio = _municipio,
                Pais = _pais
            };
        }
    }
}