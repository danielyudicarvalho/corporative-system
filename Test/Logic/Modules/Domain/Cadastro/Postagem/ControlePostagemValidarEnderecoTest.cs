namespace Test.Logic.Modules.Domain.Cadastro.Postagem
{
    using NUnit.Framework;

    public partial class ControlePostagemTest
    {
        [Test]
        public void Ao_Invocar_O_Validar_Endereço_Com_Cep_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.Cep = null;

            Assert.False(controle.ValidarEndereco(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Validar_Endereço_E_O_Valor_Do_Campo_Cep_For_Diferente_De_Oito_Digitos_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.Cep = "99999";

            Assert.False(controle.ValidarEndereco(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Validar_Endereço_E_O_Campo_MunicipioID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.MunicipioID = 0;

            Assert.False(controle.ValidarEndereco(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Validar_Endereço_E_O_Campo_Logradouro_E_Caixa_Postal_Não_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.Logradouro = string.Empty;
            controle.CaixaPostal = null;

            Assert.False(controle.ValidarEndereco(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Validar_Endereço_E_O_Campo_Bairro_E_Caixa_Postal_Não_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.Bairro = string.Empty;
            controle.CaixaPostal = null;

            Assert.False(controle.ValidarEndereco(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Validar_Endereço_E_O_Campo_Numero_E_Caixa_Postal_Não_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.Numero = string.Empty;
            controle.CaixaPostal = null;

            Assert.False(controle.ValidarEndereco(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Validar_Endereço_E_O_Campo_Complemento_E_Caixa_Postal_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.Logradouro = string.Empty;
            controle.Bairro = string.Empty;
            controle.Numero = string.Empty;
            controle.Complemento = "Complemento";
            controle.CaixaPostal = "123456";

            Assert.False(controle.ValidarEndereco(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Validar_Endereço_E_O_Campo_Logradouro_E_Caixa_Postal_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.Logradouro = "Logradouro";
            controle.Bairro = string.Empty;
            controle.Numero = string.Empty;
            controle.Complemento = string.Empty;
            controle.CaixaPostal = "123456";

            Assert.False(controle.ValidarEndereco(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Validar_Endereço_E_O_Campo_Bairro_E_Caixa_Postal_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.Logradouro = string.Empty;
            controle.Bairro = "Bairro";
            controle.Numero = string.Empty;
            controle.Complemento = string.Empty;
            controle.CaixaPostal = "123456";

            Assert.False(controle.ValidarEndereco(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Validar_Endereço_E_O_Campo_Numero_E_Caixa_Postal_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.Logradouro = string.Empty;
            controle.Bairro = string.Empty;
            controle.Numero = "12347";
            controle.Complemento = string.Empty;
            controle.CaixaPostal = "123456";

            Assert.False(controle.ValidarEndereco(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Validar_Endereço_E_Atender_A_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var controle = ControleTeste();

            Assert.True(controle.ValidarEndereco(), controle.ObterMensagensPorExtenso());
        }
    }
}