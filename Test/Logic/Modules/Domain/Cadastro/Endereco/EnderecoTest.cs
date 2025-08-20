namespace Test.Logic.Modules.Domain.Cadastro.Endereco
{
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using Test.Logic.Builders.Cadastro.Endereco;

    using global::Domain.Logic.Entities.Cadastro;
    [TestFixture]
    public class EnderecoTest
    {

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_Tipo_Endereco_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoTeste();
            endereco.TipoEnderecoValorID = 0;

            Assert.False(endereco.EstadoValido(), endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_Cep_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoTeste();
            endereco.Cep = null;

            Assert.False(endereco.EstadoValido(), endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Valor_Do_Campo_Cep_For_Diferente_De_Oito_Digitos_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoTeste();
            endereco.Cep = "99999";

            Assert.False(endereco.EstadoValido(), endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_MunicipioID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoTeste();
            endereco.MunicipioID = 0;

            Assert.False(endereco.EstadoValido(), endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_PaisID_Não_Estiver_Preenchido_Retornar_Sucesso()
        {
            var endereco = EnderecoTeste();
            endereco.PaisID = null;

            Assert.True(endereco.EstadoValido(), endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_PaisID_For_Zero_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoTeste();
            endereco.PaisID = 0;

            Assert.False(endereco.EstadoValido(), endereco.ObterMensagensPorExtenso());
        }
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_Logradouro_E_Caixa_Postal_Não_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoTeste();
            endereco.Logradouro = string.Empty;
            endereco.CaixaPostal = null;

            Assert.False(endereco.EstadoValido(), endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_Bairro_E_Caixa_Postal_Não_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoTeste();
            endereco.Bairro = string.Empty;
            endereco.CaixaPostal = null;

            Assert.False(endereco.EstadoValido(), endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_Numero_E_Caixa_Postal_Não_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var endereco = EnderecoTeste();
            endereco.Numero = string.Empty;
            endereco.CaixaPostal = null;

            Assert.False(endereco.EstadoValido(), endereco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Atender_A_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var endereco = EnderecoTeste();

            Assert.True(endereco.EstadoValido(), endereco.ObterMensagensPorExtenso());
        }

        Endereco EnderecoTeste()
        {
            return EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComBairro("Bairro")
                .ComCep("79037100")
                .ComLogradouro("Logradouro")
                .ComNumero("15545")
                .ComMunicipioID(154848)
                .ComPaisID((int) EPais.Brasil)
                .Criar();
        }
    }
}
