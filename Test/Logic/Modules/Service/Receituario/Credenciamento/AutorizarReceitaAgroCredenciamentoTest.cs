namespace Test.Logic.Modules.Service.Receituario.Credenciamento
{
    using Builders.Autenticacao.Usuario;
    using Builders.Receituario.Credenciamento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using Moq;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public class AutorizarReceitaAgroCredenciamentoTest : BaseReceitaAgroCredenciamentoTest
    {
        [Test]
        public void Ao_Autorizar_Credenciamento_E_O_Usuario_Logado_Não_For_Profissional_Do_Sistema_Retornar_Quebra_De_Regra()
        {

            UsuarioLogado.PerfilID = (int)EPerfil.DAT;

            var pessoa = Service.Autorizar(0, "2121", true, UsuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_Credenciamento_E_Não_For_Possível_Obter_O_Usuario_Do_Profissional_Do_Sistema_Retornar_Quebra_De_Regra()
        {

            UsuarioLogado.PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA;

            UsuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>()));

            var pessoa = Service.Autorizar(0, "2121", true, UsuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_Credenciamento_E_A_Senha_Não_foi_Informada_Retornar_Quebra_De_Regra()
        {
            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSenhaMd5("123456")
                .Criar();

            UsuarioLogado.PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA;

            UsuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>())).Returns(usuario);

            var pessoa = Service.Autorizar(0, string.Empty, true, UsuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_Credenciamento_E_A_Senha_Informada_For_Diferente_Retornar_Quebra_De_Regra()
        {
            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSenhaMd5("123456")
                .Criar();

            UsuarioLogado.PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA;

            UsuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>())).Returns(usuario);

            var pessoa = Service.Autorizar(0, "321456", true, UsuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_Credenciamento_E_Não_For_Possível_Obter_O_Credenciamento_Retornar_Quebra_De_Regra()
        {
            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSenhaMd5("123456")
                .Criar();

            UsuarioLogado.PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA;

            UsuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>())).Returns(usuario);

            var pessoa = Service.Autorizar(0, "123456", true, UsuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_Credenciamento_E_Satisfazer_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSenhaMd5("123456")
                .Criar();

            UsuarioLogado.PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA;

            UsuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>())).Returns(usuario);

            var credenciamento = ReceitaAgroCredenciamentoBuilder
                .CriarUmaNovaReceitaAgroCredenciamento()
                .ComSituacao(ESituacaoReceitaAgroCredenciamento.ATIVO)
                .ComReceitaAgroCredenciamentoID(10)
                .ComDataCadastro(DateTime.Today)
                .ComUsuarioCadastroID(5)
                .Criar();

            var credenciamentoProfissional = ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComProfissionalSistemaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO)
                .Criar();
            credenciamento.Profissionais.Add(credenciamentoProfissional);

            Repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(credenciamento);


            var pessoa = Service.Autorizar(10, "123456", true, UsuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }
    }
}