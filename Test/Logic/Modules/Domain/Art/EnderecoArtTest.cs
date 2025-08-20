namespace Test.Logic.Modules.Domain.Art
{
    using Builders.Art;
    using Builders.Cadastro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;

    [TestFixture]
    public class EnderecoArtTest : BaseDomainTest
    {
        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Logradouro_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.Logradouro = string.Empty;

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tamanho_Do_Logradouro_Seja_Maior_Que_100_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.Logradouro = "Logradouro Teste Logradouro Teste Logradouro Teste Logradouro Teste Logradouro Teste Logradouro Teste";

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Número_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.Numero = string.Empty;

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tamanho_Do_Número_Seja_Maior_Que_20_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.Numero = "123456789987456321147";

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Bairro_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.Bairro = string.Empty;

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tamanho_Do_Bairro_Seja_Maior_Que_250_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.Bairro = "Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bairro Teste Bair";

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tamanho_Do_Complemento_Seja_Maior_Que_100_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.Complemento = "Complemento Teste Complemento Teste Complemento Teste Complemento Teste Complemento Teste Complemento";

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_País_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.PaisID = 0;

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_País_Seja_Brasil_E_O_Cep_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.PaisID = (int)EPais.Brasil;
            endereco.Cep = null;

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_País_Seja_Brasil_E_O_Tamanho_Do_Cep_Seja_Diferente_De_8_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.PaisID = (int)EPais.Brasil;
            endereco.Cep = "123456789";

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_País_Seja_Brasil_E_O_Município_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.PaisID = (int)EPais.Brasil;
            endereco.MunicipioID = 0;

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_País_Seja_Diferente_Do_Brasil_E_O_Município_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.PaisID = (int)EPais.Paraguai;
            endereco.MunicipioID = 10;
            endereco.Estado = "Estado";
            endereco.Cidade = "Cidade";

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_País_Seja_Diferente_Do_Brasil_E_A_Cidade_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.PaisID = (int)EPais.Paraguai;
            endereco.Estado = "Estado";
            endereco.Cidade = null;

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_País_Seja_Diferente_Do_Brasil_E_O_Estado_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();
            endereco.PaisID = (int)EPais.Paraguai;
            endereco.Estado = null;
            endereco.Cidade = "Cidade";

            endereco.EstadoValido();

            Assert.False(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Atenda_Todos_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoArt();

            endereco.EstadoValido();

            Assert.True(endereco.EhValido, endereco.ObterMensagensPorExtenso());
        }

        private EnderecoArt EnderecoArt()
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
            return EnderecoArtBuilder
                .CriarUmNovoEndereco()
                .ComNumero("123")
                .ComBairro("Bairro")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComMunicipio(municipio)
                .ComPaisID((int)EPais.Brasil)
                .Criar();
        }
    }
}