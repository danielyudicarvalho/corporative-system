namespace Test.Logic.Modules.Service.Autenticacao.Usuario
{
    using System;
    using global::Domain.Logic.ConstantTypes;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Autenticacao.Usuario;
    using Moq;
    using NUnit.Framework;
    using global::Domain.Logic.Entities.Autenticacao;
    using static System.DateTime;
    public partial class UsuarioServiceTest
    {
        const string  cpf  = "55548137808";
        [Test]
        public void Ao_Solicitar_A_Redefinicao_De_Senha_E_Nao_Encontrar_O_Usuario_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCpf(It.IsAny<string>()));

            var usuario = _service.SolicitarRedefinicaoSenha(null, null);

            Assert.False(usuario.EhValido,usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_A_Redefinicao_De_Senha_E_Nao_Informar_O_Ip_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCpf(It.IsAny<string>())).Returns(UsuarioValidoTrocarSenha());

            var usuario = _service.SolicitarRedefinicaoSenha(cpf, null);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_A_Redefinicao_De_Senha_E_Nao_For_Possivel_Obter_As_Configuracoes_Do_Sistema_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCpf(It.IsAny<string>())).Returns(UsuarioValidoTrocarSenha());
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.SolicitarRedefinicaoSenha(cpf, "10.25.25.25");

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Solicitar_A_Redefinicao_De_Senha_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorCpf(It.IsAny<string>())).Returns(UsuarioValidoTrocarSenha());
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva()).Returns(ConfiguracaoSistemaBuilder
                .CriarUmaNovaConfiguracao()
                .ComSituacao(ESituacao.ATIVO)
                .ComEnderecoDaAplicacao("ecrea.creams.gov.br")
                .ComEmailDeSuporte("contato@creams.org.br")
                .ComTelefoneDeSuporte("08000")
                .ComQuantidadeDiasValidadeSenha(180).Criar());

            var usuario = _service.SolicitarRedefinicaoSenha(cpf, "10.25.25.25");

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Solicitar_A_Redefinicao_De_Senha_O_Último_Historico_De_Redifinicao_De_Senha_Deve_Estar_Preenchido()
        {
            _repository.Setup(x => x.ObterPorCpf(It.IsAny<string>())).Returns(UsuarioValidoTrocarSenha());
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva()).Returns(ConfiguracaoSistemaBuilder
                .CriarUmaNovaConfiguracao()
                .ComSituacao(ESituacao.ATIVO)
                .ComEnderecoDaAplicacao("ecrea.creams.gov.br")
                .ComEmailDeSuporte("contato@creams.org.br")
                .ComTelefoneDeSuporte("08000")
                .ComQuantidadeDiasValidadeSenha(180).Criar());
            var ip = "10.25.25.25";

            var usuario = _service.SolicitarRedefinicaoSenha(cpf, ip);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.AreEqual(ip,usuario.UltimaSolicitacaoRedefinicaoDeSenha.Ip);
            Assert.AreEqual(Today, usuario.UltimaSolicitacaoRedefinicaoDeSenha.DataCadastro.Date);
            Assert.AreNotEqual(Guid.Empty, usuario.UltimaSolicitacaoRedefinicaoDeSenha.Codigo);

        }

        private Usuario UsuarioValidoTrocarSenha()
        {
            return UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(6)
                .ComNome("Teste")
                .ComEmail("teste.teste@teste.com")
                .ComCpf(cpf)
                .ComSenhaMd5("123456")
                .Criar();
        }
    }
}
