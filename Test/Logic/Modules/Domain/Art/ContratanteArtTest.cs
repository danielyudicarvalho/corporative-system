namespace Test.Logic.Modules.Domain.Art
{
    using Builders.Art;
    using Builders.Cadastro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;

    [TestFixture]
    public class ContratanteArtTest : BaseDomainTest
    {
        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var contratante = ContratanteArt();
            contratante.TipoContratanteValorID = 0;

            contratante.EstadoValido();

            Assert.False(contratante.EhValido, contratante.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Nome_Do_Contratante_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var contratante = ContratanteArt();
            contratante.NomeContratante = null;

            contratante.EstadoValido();

            Assert.False(contratante.EhValido, contratante.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Física_E_O_CPF_Do_Contratante_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var contratante = ContratanteArt();
            contratante.TipoContratanteValorID = ETipoContratante.PESSOA_FÍSICA;
            contratante.CpfCnpjContratante = null;

            contratante.EstadoValido();

            Assert.False(contratante.EhValido, contratante.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Física_E_O_CPF_Do_Contratante_Não_Seja_Válido_Deve_Retornar_Quebra_De_Regra()
        {
            var contratante = ContratanteArt();
            contratante.TipoContratanteValorID = ETipoContratante.PESSOA_FÍSICA;
            contratante.CpfCnpjContratante = "12345678915";

            contratante.EstadoValido();

            Assert.False(contratante.EhValido, contratante.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Jurídica_De_Direito_Privado_E_O_CNPJ_Do_Contratante_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var contratante = ContratanteArt();
            contratante.TipoContratanteValorID = ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO;
            contratante.CpfCnpjContratante = null;

            contratante.EstadoValido();

            Assert.False(contratante.EhValido, contratante.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Jurídica_Direito_Privado_E_O_CNPJ_Do_Contratante_Não_Seja_Válido_Deve_Retornar_Quebra_De_Regra()
        {
            var contratante = ContratanteArt();
            contratante.TipoContratanteValorID = ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO;
            contratante.CpfCnpjContratante = "12345678998741";

            contratante.EstadoValido();

            Assert.False(contratante.EhValido, contratante.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Jurídica_De_Direito_Público_E_O_CNPJ_Do_Contratante_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var contratante = ContratanteArt();
            contratante.TipoContratanteValorID = ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PÚBLICO;
            contratante.CpfCnpjContratante = null;

            contratante.EstadoValido();

            Assert.False(contratante.EhValido, contratante.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Jurídica_Direito_Público_E_O_CNPJ_Do_Contratante_Não_Seja_Válido_Deve_Retornar_Quebra_De_Regra()
        {
            var contratante = ContratanteArt();
            contratante.TipoContratanteValorID = ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PÚBLICO;
            contratante.CpfCnpjContratante = "12345678998741";

            contratante.EstadoValido();

            Assert.False(contratante.EhValido, contratante.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Endereço_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var contratante = ContratanteArt();
            contratante.EnderecoArt = null;

            contratante.EstadoValido();

            Assert.False(contratante.EhValido, contratante.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Atenda_Todos_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var contratante = ContratanteArt();

            contratante.EstadoValido();

            Assert.True(contratante.EhValido, contratante.ObterMensagensPorExtenso());
        }

        private ContratanteArt ContratanteArt()
        {
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComUf(EUF.MS.Descricao())
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(100)
                .ComNome("Município")
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
            var endereco = EnderecoArtBuilder
                .CriarUmNovoEndereco()
                .ComNumero("123")
                .ComBairro("Bairro")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComMunicipio(municipio)
                .ComPaisID((int)EPais.Brasil)
                .Criar();
            return ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComArtID(10)
                .ComCpfCnpjContratante("55481011000122")
                .ComNomeContratante("Nome Contratante")
                .ComTipoContratante(ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO)
                .ComEndereco(endereco)
                .Criar();
        }
    }
}