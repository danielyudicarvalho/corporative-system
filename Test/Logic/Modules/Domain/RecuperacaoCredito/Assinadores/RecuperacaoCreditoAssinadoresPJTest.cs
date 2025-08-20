namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using NUnit.Framework;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PJ_E_O_Usuário_Representante_Legal_Não_Estiver_No_Grupo_Acesso_Da_Empresa_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioRepresentanteLegalID = 67;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PJ_E_O_Usuário_Devedor_Estiver_Preenchido_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioDevedorID = 1;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PJ_E_O_Usuário_Representante_Legal_For_O_Mesmo_Do_Usuário_Colaborador_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioRepresentanteLegalID = recuperacaoCredito.UsuarioColaboradorCREAID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PJ_E_O_Usuário_Representante_Legal_For_O_Mesmo_Do_Usuário_Primeira_Testemunha_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioRepresentanteLegalID = recuperacaoCredito.UsuarioPrimeiraTestemunhaID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_Devedor_For_PJ_E_O_Usuário_Representante_Legal_For_O_Mesmo_Do_Usuário_Segunda_Testemunha_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioRepresentanteLegalID = recuperacaoCredito.UsuarioSegundaTestemunhaID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_Para_Devedor_PJ_Deve_Retornar_Sucesso()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso4();

            recuperacaoCredito.ValidarPasso4();

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }
    }
}