namespace Test.Logic.Modules.Domain.Receituario
{
    using NUnit.Framework;

    [TestFixture]
    public partial class ReceitaAgronomicaTest
    {
        [Test]
        public void Ao_Invocar_VerificaSePossuiNumeroGerado_E_Não_Tiver_Numero_Preenchido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
                receita.NumeroReceita = null;

           receita.VerificaSePossuiNumeroGerado();

            Assert.False(receita.EhValido,receita.ObterMensagensPorExtenso());
            
        }

        [Test]
        public void Ao_Invocar_VerificaSePossuiNumeroGerado_E_Tiver_Numero_Preenchido_Retornar_Sucesso()
        {
            var receita = ReceitaTeste();
            receita.NumeroReceita = "00012016024514";

            receita.VerificaSePossuiNumeroGerado();

            Assert.True(receita.EhValido, receita.ObterMensagensPorExtenso());

        }
    }
}
