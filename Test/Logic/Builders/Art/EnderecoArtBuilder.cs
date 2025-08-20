namespace Test.Logic.Builders.Art
{
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Cadastro;

    internal class EnderecoArtBuilder
    {
        private int _enderecoArtID;
        private string _logradouro;
        private string _numero;
        private string _cep;
        private int? _paisID;
        private string _bairro;
        private int _municipioID;
        private string _complemento;
        private Municipio _municipio;
        private Pais _pais;
        private string _cidade;
        private string _estado;
        private CoordenadaGeografica _coordenadaGeografica;

        internal static EnderecoArtBuilder CriarUmNovoEndereco()
        {
            return new EnderecoArtBuilder();
        }

        internal EnderecoArtBuilder ComEnderecoArtID(int enderecoArtID)
        {
            _enderecoArtID = enderecoArtID;
            return this;
        }

        internal EnderecoArtBuilder ComLogradouro(string logradouro)
        {
            _logradouro = logradouro;
            return this;
        }

        internal EnderecoArtBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal EnderecoArtBuilder ComCep(string cep)
        {
            _cep = cep;
            return this;
        }

        internal EnderecoArtBuilder ComPaisID(int paisID)
        {
            _paisID = paisID;
            return this;
        }

        internal EnderecoArtBuilder ComBairro(string bairro)
        {
            _bairro = bairro;
            return this;
        }

        internal EnderecoArtBuilder ComMunicipioID(int municipioID)
        {
            _municipioID = municipioID;
            return this;
        }

        internal EnderecoArtBuilder ComComplemento(string complemento)
        {
            _complemento = complemento;
            return this;
        }

        internal EnderecoArtBuilder ComMunicipio(Municipio municipio)
        {
            _municipioID = municipio.MunicipioID;
            _municipio = municipio;
            return this;
        }

        internal EnderecoArtBuilder ComPais(Pais pais)
        {
            _paisID = pais.PaisID;
            _pais = pais;
            return this;
        }

        internal EnderecoArtBuilder ComCidade(string cidade)
        {
            _cidade = cidade;
            return this;
        }

        internal EnderecoArtBuilder ComEstado(string estado)
        {
            _estado = estado;
            return this;
        }

        internal EnderecoArtBuilder ComCoordenadaGeografica(CoordenadaGeografica coordenadaGeografica)
        {
            _coordenadaGeografica = coordenadaGeografica;
            return this;
        }

        internal EnderecoArt Criar()
        {
            return new EnderecoArt
            {
                EnderecoArtID = _enderecoArtID,
                Logradouro = _logradouro,
                Numero = _numero,
                Cep = _cep,
                PaisID = _paisID ?? 0,
                Bairro = _bairro,
                MunicipioID = _municipioID,
                Complemento = _complemento,
                Municipio = _municipio,
                Pais = _pais,
                CoordenadaGeografica = _coordenadaGeografica,
                CoordenadaGeograficaID = _coordenadaGeografica?.CoordenadaGeograficaID,
                Cidade = _cidade,
                Estado = _estado
            };
        }
    }
}