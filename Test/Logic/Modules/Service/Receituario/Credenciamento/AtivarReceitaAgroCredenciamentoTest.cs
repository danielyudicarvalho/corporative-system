namespace Test.Logic.Modules.Service.Receituario.Credenciamento
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Receituario.Credenciamento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Receituario.Credenciamento;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class AtivarReceitaAgroCredenciamentoTest : BaseReceitaAgroCredenciamentoTest
    {
        [Test]
        public void Dado_Um_Credenciado_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Ativar()
        {
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>()));

            var receitaAgroCredenciamento = Service.Ativar(1, UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Credenciado_Em_Que_A_Situação_Não_Seja_Cancelado_Não_Deve_Permitir_Ativar()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            receitaAgroCredenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.ATIVO;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Ativar(1, UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Um_Credenciado_Em_Que_O_Usuário_Logado_Não_Seja_Do_Crea_Não_Deve_Permitir_Ativar()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            var usuarioLogado = new UsuarioLogado { CPF = "33256190537", Email = "teste@teste.com.br", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, PerfilID = (int)EPerfil.EMPRESA_DO_SISTEMA, UsuarioID = 10, PessoaID = 10 };
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Ativar(1, usuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Ativação_Realizada_O_Campo_SituaçãoValorID_Deve_Ser_Ativo()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Ativar(1, UsuarioLogado);

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReceitaAgroCredenciamento.ATIVO, receitaAgroCredenciamento.SituacaoValorID);
        }

        [Test]
        public void Dado_Uma_Ativação_Realizada_O_Campo_DataAtualizacao_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Ativar(1, UsuarioLogado);

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.True(receitaAgroCredenciamento.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, receitaAgroCredenciamento.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Uma_Ativação_Realizada_O_Campo_UsuarioAtualizacaoID_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Ativar(1, UsuarioLogado);

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.True(receitaAgroCredenciamento.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(UsuarioLogado.UsuarioID, receitaAgroCredenciamento.UsuarioAtualizacaoID);
        }

        private ReceitaAgroCredenciamento ReceitaAgroCredenciamento()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(15)
                .ComNome("Pessoa")
                .ComCpfCnpj("42125645211")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComPessoa(pessoa)
                .ComUsuarioWbsID(20)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            return ReceitaAgroCredenciamentoBuilder
                .CriarUmaNovaReceitaAgroCredenciamento()
                .ComSituacao(ESituacaoReceitaAgroCredenciamento.CANCELADO)
                .ComUsuarioWbs(usuarioWbs)
                .ComReceitaAgroCredenciamentoID(10)
                .Criar();
        }
    }
}