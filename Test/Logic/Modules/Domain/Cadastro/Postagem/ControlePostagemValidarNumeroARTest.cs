using NUnit.Framework;

namespace Test.Logic.Modules.Domain.Cadastro.Postagem
{
    public partial class ControlePostagemTest
    {
        [Test]
        public void Ao_Invocar_O_ValidarNumeroAR_Com_NumeroAR_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.NumeroAR = null;

            Assert.False(controle.ValidarNumeroAR(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_ValidarNumeroAR_Com_NumeroAR_Diferente_De_13_Caracteres_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.NumeroAR = "123456";

            Assert.False(controle.ValidarNumeroAR(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_ValidarNumeroAR_Com_NumeroAR_Com_Os_Dois_Primeiros_Caracteres_Preenchidos_Com_Numeros_Retornar_Quebra_De_Regra()
        {
            //JT469579293BR
            var controle = ControleTeste();
            controle.NumeroAR = "33469579293BR";

            Assert.False(controle.ValidarNumeroAR(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_ValidarNumeroAR_Com_NumeroAR_Com_Caracteres_Preenchidos_Com_Letras_Entre_3_Ao_11_Posicão_Da_string_Retornar_Quebra_De_Regra()
        {
            //JT469579293BR
            var controle = ControleTeste();
            controle.NumeroAR = "JT469T79293BR";

            Assert.False(controle.ValidarNumeroAR(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_ValidarNumeroAR_Com_NumeroAR_Com_Dois_Ultimos_Caracteres_Preenchidos_Com_Numeros_Retornar_Quebra_De_Regra()
        {
            //JT469579293BR
            var controle = ControleTeste();
            controle.NumeroAR = "JT469579293B4";

            Assert.False(controle.ValidarNumeroAR(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_ValidarNumeroAR_Com_NumeroAR_Correto_Retornar_Sucesso()
        {
            //JT469579293BR
            var controle = ControleTeste();
            controle.NumeroAR = "JT469579293BR";

            Assert.True(controle.ValidarNumeroAR(), controle.ObterMensagensPorExtenso());
        }


    }
}
