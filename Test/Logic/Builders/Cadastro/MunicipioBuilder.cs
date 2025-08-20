namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.Entities.Cadastro;

    internal class MunicipioBuilder
    {
        private int _municipioID;
        private int _unidadeFederativaID;
        private string _nome;
        private int _municipioIBGE;
        private int? _municipioIDGalera;
        private UnidadeFederativa _unidadeFederativa;

        //private List<Endereco> Enderecos;
        //private List<PessoaFisica> PessoaFisicas;
        //private List<Area> Areas;
        //private List<MunicipioAgrupador> LocaisVotacao;

        internal static MunicipioBuilder CriarUmNovoMunicipio()
        {
            return new MunicipioBuilder();
        }

        internal MunicipioBuilder ComMunicipioID(int municipioID)
        {
            _municipioID = municipioID;
            return this;
        }

        internal MunicipioBuilder ComUnidadeFederativaID(int unidadeFederativaID)
        {
            _unidadeFederativaID = unidadeFederativaID;
            return this;
        }

        internal MunicipioBuilder ComUnidadeFederativa(UnidadeFederativa unidadeFederativa)
        {
            _unidadeFederativa = unidadeFederativa;
            _unidadeFederativaID = unidadeFederativa.UnidadeFederativaID;
            return this;
        }

        internal MunicipioBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal MunicipioBuilder ComMunicipioIBGE(int municipioIBGE)
        {
            _municipioIBGE = municipioIBGE;
            return this;
        }

        internal MunicipioBuilder ComMunicipioIDGalera(int municipioIDGalera)
        {
            _municipioIDGalera = municipioIDGalera;
            return this;
        }

        internal Municipio Criar()
        {
            return new Municipio
            {
                MunicipioIBGE = _municipioIBGE,
                MunicipioID = _municipioID,
                MunicipioIDGalera = _municipioIDGalera,
                Nome = _nome,
                UnidadeFederativa = _unidadeFederativa,
                UnidadeFederativaID = _unidadeFederativaID
            };
        }
    }
}