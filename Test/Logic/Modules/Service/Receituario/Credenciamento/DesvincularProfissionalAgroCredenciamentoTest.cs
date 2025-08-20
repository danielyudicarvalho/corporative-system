namespace Test.Logic.Modules.Service.Receituario.Credenciamento
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Receituario.Credenciamento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Receituario.Credenciamento;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class DesvincularProfissionalAgroCredenciamentoTest : BaseReceitaAgroCredenciamentoTest
    {
        [Test]
        public void Dado_Um_Credenciado_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Desvincular_Profissional()
        {
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var receitaAgroCredenciamento = Service.DesvincularProfissional(1, 1, UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Credenciado_Em_Que_A_Situação_Não_Seja_Ativo_Não_Deve_Permitir_Desvincular_Profissional()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            receitaAgroCredenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.CANCELADO;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.DesvincularProfissional(receitaAgroCredenciamento.ReceitaAgroCredenciamentoID, 1, UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Usuário_Que_Não_Seja_Funcionário_Do_Crea_E_O_Credenciado_Não_Seja_O_Usuário_Logado_Não_Deve_Permitir_Desvincular_Profissional()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            var usuarioLogado = new UsuarioLogado { CPF = "33256190537", Email = "teste@teste.com.br", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, PerfilID = (int)EPerfil.EMPRESA_DO_SISTEMA, UsuarioID = 100, PessoaID = 100 };
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.DesvincularProfissional(receitaAgroCredenciamento.ReceitaAgroCredenciamentoID, receitaAgroCredenciamento.Profissionais.First().ReceitaAgroCredenciamentoProfissionalID, usuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Credenciado_Em_Que_O_Profissional_Não_Exista_Não_Deve_Permitir_Desvincular_Profissional()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            var receitaAgroCredenciamentoProfissionalID = receitaAgroCredenciamento.Profissionais.First().ReceitaAgroCredenciamentoProfissionalID + 100;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.DesvincularProfissional(receitaAgroCredenciamento.ReceitaAgroCredenciamentoID, receitaAgroCredenciamentoProfissionalID, UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Credenciado_Em_Que_O_Profissional_Não_Esteja_Ativo_Ou_Aguardando_Aprovação_Não_Deve_Permitir_Desvincular_Profissional()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            receitaAgroCredenciamento.Profissionais.ToList().ForEach(p => p.SituacaoValorID = ESituacaoReceitaAgroCredenciamentoProfissional.CANCELADO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.DesvincularProfissional(receitaAgroCredenciamento.ReceitaAgroCredenciamentoID, receitaAgroCredenciamento.Profissionais.First().ReceitaAgroCredenciamentoProfissionalID, UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Desvinculação_De_Profissional_Realizada_O_Campo_SituaçãoValorID_Do_Profissional_Desvinculado_Deve_Ser_Cancelado()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            var receitaAgroCredenciamentoProfissionalID = receitaAgroCredenciamento.Profissionais.First().ReceitaAgroCredenciamentoProfissionalID;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.DesvincularProfissional(receitaAgroCredenciamento.ReceitaAgroCredenciamentoID, receitaAgroCredenciamentoProfissionalID, UsuarioLogado);
            var profissionalDesvinculado = receitaAgroCredenciamento.ObterProfissionalPorID(receitaAgroCredenciamentoProfissionalID);

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReceitaAgroCredenciamentoProfissional.CANCELADO, profissionalDesvinculado.SituacaoValorID);
        }

        [Test]
        public void Dado_Uma_Desvinculação_De_Profissional_Realizada_O_Campo_DataCancelamento_Do_Profissional_Desvinculado_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            var receitaAgroCredenciamentoProfissionalID = receitaAgroCredenciamento.Profissionais.First().ReceitaAgroCredenciamentoProfissionalID;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.DesvincularProfissional(receitaAgroCredenciamento.ReceitaAgroCredenciamentoID, receitaAgroCredenciamentoProfissionalID, UsuarioLogado);
            var profissionalDesvinculado = receitaAgroCredenciamento.ObterProfissionalPorID(receitaAgroCredenciamentoProfissionalID);

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.True(profissionalDesvinculado.DataCancelamento.HasValue);
            Assert.AreEqual(Today, profissionalDesvinculado.DataCancelamento.Value.Date);
        }

        [Test]
        public void Dado_Uma_Desvinculação_De_Profissional_Realizada_O_Campo_UsuarioCancelamentoID_Do_Profissional_Desvinculado_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            var receitaAgroCredenciamentoProfissionalID = receitaAgroCredenciamento.Profissionais.First().ReceitaAgroCredenciamentoProfissionalID;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.DesvincularProfissional(receitaAgroCredenciamento.ReceitaAgroCredenciamentoID, receitaAgroCredenciamentoProfissionalID, UsuarioLogado);
            var profissionalDesvinculado = receitaAgroCredenciamento.ObterProfissionalPorID(receitaAgroCredenciamentoProfissionalID);

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.True(profissionalDesvinculado.UsuarioCancelamentoID.HasValue);
            Assert.AreEqual(UsuarioLogado.UsuarioID, profissionalDesvinculado.UsuarioCancelamentoID);
        }

        private ReceitaAgroCredenciamento ReceitaAgroCredenciamento()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(UsuarioLogado.PessoaID)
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
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(50)
                .ComNome("Profissional Sistema")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
            var receitaAgroCredenciamentoProfissional = ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComReceitaAgroCredenciamentoID(10)
                .ComReceitaAgroCredenciamentoProfissionalID(10)
                .ComProfissionalSistema(profissional)
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO)
                .Criar();
            var receitaAgroCredenciamento = ReceitaAgroCredenciamentoBuilder
                .CriarUmaNovaReceitaAgroCredenciamento()
                .ComSituacao(ESituacaoReceitaAgroCredenciamento.ATIVO)
                .ComUsuarioWbs(usuarioWbs)
                .ComReceitaAgroCredenciamentoID(10)
                .AdicionarProfissional(receitaAgroCredenciamentoProfissional)
                .Criar();
            receitaAgroCredenciamentoProfissional.ReceitaAgroCredenciamento = receitaAgroCredenciamento;
            return receitaAgroCredenciamento;
        }
    }
}