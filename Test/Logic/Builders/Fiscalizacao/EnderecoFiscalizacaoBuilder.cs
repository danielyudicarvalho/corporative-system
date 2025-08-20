namespace Test.Logic.Builders.Fiscalizacao
{
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao;

    internal class EnderecoFiscalizacaoBuilder
    {
        private int _enderecoFiscalizacaoID;
        private string _logradouro;
        private string _numero;
        private string _cep;
        private string _bairro;
        private int _municipioID;
        private string _complemento;
        private string _caixaPostal;
        private Municipio _municipio;
        private CoordenadaGeografica _coordenadaGeografica;

        internal static EnderecoFiscalizacaoBuilder CriarUmNovoEndereco()
        {
            return new EnderecoFiscalizacaoBuilder();
        }

        internal EnderecoFiscalizacaoBuilder ComEnderecoID(int enderecoFiscalizacaoID)
        {
            _enderecoFiscalizacaoID = enderecoFiscalizacaoID;
            return this;
        }

        internal EnderecoFiscalizacaoBuilder ComLogradouro(string logradouro)
        {
            _logradouro = logradouro;
            return this;
        }

        internal EnderecoFiscalizacaoBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal EnderecoFiscalizacaoBuilder ComCep(string cep)
        {
            _cep = cep;
            return this;
        }

        internal EnderecoFiscalizacaoBuilder ComBairro(string bairro)
        {
            _bairro = bairro;
            return this;
        }

        internal EnderecoFiscalizacaoBuilder ComMunicipioID(int municipioID)
        {
            _municipioID = municipioID;
            return this;
        }

        internal EnderecoFiscalizacaoBuilder ComComplemento(string complemento)
        {
            _complemento = complemento;
            return this;
        }

        internal EnderecoFiscalizacaoBuilder ComCaixaPostal(string caixaPostal)
        {
            _caixaPostal = caixaPostal;
            return this;
        }

        internal EnderecoFiscalizacaoBuilder ComMunicipio(Municipio municipio)
        {
            _municipio = municipio;
            return this;
        }

        internal EnderecoFiscalizacaoBuilder ComCoordenadaGeografica(CoordenadaGeografica coordenadaGeografica)
        {
            _coordenadaGeografica = coordenadaGeografica;
            return this;
        }

        internal EnderecoFiscalizacao Criar()
        {
            return new EnderecoFiscalizacao
            {
                EnderecoFiscalizacaoID = _enderecoFiscalizacaoID,
                Logradouro = _logradouro,
                Numero = _numero,
                Cep = _cep,
                Bairro = _bairro,
                MunicipioID = _municipioID,
                Complemento = _complemento,
                CaixaPostal = _caixaPostal,
                Municipio = _municipio,
                CoordenadaGeografica = _coordenadaGeografica
            };
        }
    }
}