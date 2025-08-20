namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using NUnit.Framework;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PF_E_O_Usuário_Devedor_Não_Foi_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioDevedorID = null;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PF_E_O_Usuário_Devedor_Não_For_O_Usuário_Do_Devedor_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioDevedorID = 33;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PF_E_O_Usuário_Devedor_For_O_Mesmo_Do_Usuário_Primeira_Testemunha_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioDevedorID = recuperacaoCredito.UsuarioPrimeiraTestemunhaID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PF_E_O_Usuário_Devedor_For_O_Mesmo_Do_Usuário_Segunda_Testemunha_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioDevedorID = recuperacaoCredito.UsuarioSegundaTestemunhaID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PF_E_O_Usuário_Representante_Legal_For_O_Mesmo_Do_Usuário_Devedor_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioRepresentanteLegalID = recuperacaoCredito.UsuarioDevedorID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PF_E_O_Usuário_Representante_Legal_For_O_Mesmo_Do_Usuário_Colaborador_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioRepresentanteLegalID = recuperacaoCredito.UsuarioColaboradorCREAID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PF_E_O_Usuário_Representante_Legal_For_O_Mesmo_Do_Usuário_Primeira_Testemunha_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioRepresentanteLegalID = recuperacaoCredito.UsuarioPrimeiraTestemunhaID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PF_E_O_Usuário_Representante_Legal_For_O_Mesmo_Do_Usuário_Segunda_Testemunha_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioRepresentanteLegalID = recuperacaoCredito.UsuarioSegundaTestemunhaID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_Para_Devedor_PF_Retornar_Sucesso()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();

            recuperacaoCredito.ValidarPasso4();

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }
    }
}