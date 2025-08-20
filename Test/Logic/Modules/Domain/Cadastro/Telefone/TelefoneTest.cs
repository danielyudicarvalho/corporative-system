using Domain.Logic.ConstantTypes;

namespace Test.Logic.Modules.Domain.Cadastro.Telefone
{
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro;
    [TestFixture]
    public class TelefoneTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_TipoTelefoneValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var telefone = TelefoneTeste();
            telefone.TipoTelefoneValorID = 0;

            Assert.False(telefone.EstadoValido(), telefone.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_DDD_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var telefone = TelefoneTeste();
            telefone.DDD = null;

            Assert.False(telefone.EstadoValido(), telefone.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Valor_Do_Campo_DDD_Estiver_Diferente_De_Dois_Caracters_Retornar_Quebra_De_Regra()
        {
            var telefone = TelefoneTeste();
            telefone.DDD = "225";

            Assert.False(telefone.EstadoValido(), telefone.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_Numero_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var telefone = TelefoneTeste();
            telefone.Numero = null;

            Assert.False(telefone.EstadoValido(), telefone.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Valor_Do_Campo_Numero_Estiver_Menor_Que_Oito_Digitos_Retornar_Quebra_De_Regra()
        {
            var telefone = TelefoneTeste();
            telefone.Numero = "225";

            Assert.False(telefone.EstadoValido(), telefone.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Atender_A_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var telefone = TelefoneTeste();
            Assert.True(telefone.EstadoValido(), telefone.ObterMensagensPorExtenso());
        }

        global::Domain.Logic.Entities.Cadastro.Telefone TelefoneTeste()
        {
            return 
            TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("999999999")
                .ComDDD("67")
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .ComSituacao(ESituacaoTelefone.ATIVO)
                .Criar();
        }
    }
}
