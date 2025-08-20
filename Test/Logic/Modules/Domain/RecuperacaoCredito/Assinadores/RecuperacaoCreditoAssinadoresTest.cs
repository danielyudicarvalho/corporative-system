namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Ao_Validar_Passo_4_E_O_Usuário_Colaborador_Não_Foi_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioColaboradorCREAID = null;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_O_Usuário_Colaborador_For_O_Mesmo_Do_Usuário_Primeira_Testemunha_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioColaboradorCREAID = recuperacaoCredito.UsuarioPrimeiraTestemunhaID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_O_Usuário_Colaborador_For_O_Mesmo_Do_UsuárioSegundaTestemunhaID_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioColaboradorCREAID = recuperacaoCredito.UsuarioSegundaTestemunhaID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_O_Usuário_Primeira_Testemunha_Não_Foi_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioPrimeiraTestemunhaID = null;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_O_Usuário_Segunda_Testemunha_Não_Foi_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioSegundaTestemunhaID = null;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_O_Usuário_Segunda_Testemunha_For_Igual_Ao_Usuário_Primeira_Testemunha_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.UsuarioSegundaTestemunhaID = recuperacaoCredito.UsuarioPrimeiraTestemunhaID;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_4_E_O_ProcessoAdministrativoID_Não_Foi_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso4();
            recuperacaoCredito.ProcessoAdministrativoID = null;

            recuperacaoCredito.ValidarPasso4();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        private RecuperacaoCredito RecuperacaoCreditoPFValidaParaSalvarPasso4()
        {
            var recuperacao = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacao.UsuarioDevedorID = ((PessoaFisica)recuperacao.Pessoa).Usuarios.First().UsuarioID;
            recuperacao.UsuarioColaboradorCREAID = 2;
            recuperacao.UsuarioPrimeiraTestemunhaID = 3;
            recuperacao.UsuarioSegundaTestemunhaID = 4;
            recuperacao.ProcessoAdministrativoID = 11555;
            return recuperacao;
        }
        private RecuperacaoCredito RecuperacaoCreditoPJValidaParaSalvarPasso4()
        {
            var recuperacao = RecuperacaoCreditoPJValidaParaSalvarPasso1();
            recuperacao.UsuarioRepresentanteLegalID = 1500;
            recuperacao.UsuarioColaboradorCREAID = 2;
            recuperacao.UsuarioPrimeiraTestemunhaID = 3;
            recuperacao.UsuarioSegundaTestemunhaID = 4;
            recuperacao.ProcessoAdministrativoID = 11555;
            return recuperacao;
        }
    }
}