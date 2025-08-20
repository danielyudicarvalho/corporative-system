namespace Test.Logic.Modules.Service.Autenticacao.Usuario
{
    using System;
    using Test.Logic.Builders.Autenticacao.Usuario;
    using System.Linq;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using Test.Logic.Builders.Administracao;
    using Moq;
    using NUnit.Framework;
    using global::Domain.Logic.Entities.Autenticacao;
    using static System.DateTime;
    public partial class UsuarioServiceTest
    {
        [Test]
        public void Ao_Alterar_Senha_E_Nao_Encontrar_O_Usuario_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var usuario = _service.AlterarSenha("Test1015", "Teste4554", _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_E_Nao_Informar_A_Senha_Atual_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioValidoTrocarSenha());

            var usuario = _service.AlterarSenha(null, "Teste4554", _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_E_A_Senha_Atual_Nao_Corresponder_Com_A_Cadastrada_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioValidoTrocarSenha());

            var usuario = _service.AlterarSenha("Test1015", "Teste4554", _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_E_Nao_Informar_A_Nova_Senha_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioValidoTrocarSenha());

            var usuario = _service.AlterarSenha("123456", null, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_E_Nova_Senha_For_Igual_A_Atual_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioValidoTrocarSenha());

            var usuario = _service.AlterarSenha("123456", "123456", _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_E_Nova_Senha_Nao_Atender_Os_Requisitos_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioValidoTrocarSenha());

            var usuario = _service.AlterarSenha("123456", "testeteste", _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_E_Nova_Senha_Ja_Foi_Utilizada_No_Passado_Retornar_Quebra_De_Regra()
        {

            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.HistoricoSenhas.Add(new UsuarioHistoricoSenha { Senha = Util.Md5.Codifique("Teste@8957") });


            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioBD);

            var usuario = _service.AlterarSenha("123456", "Teste@8957", _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_E_Nao_For_Possivel_Obter_Configuracao_Do_Sistema_Retornar_Quebra_De_Regra()
        {

            var usuarioBD = UsuarioValidoTrocarSenha();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioBD);

            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.AlterarSenha("123456", "Teste@8957", _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Que_Satisfaca_As_Regras_Do_Negocio_Retornar_Sucesso()
        {

            var usuarioBD = UsuarioValidoTrocarSenha();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioBD);

            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva()).Returns(ConfiguracaoSistemaBuilder
                .CriarUmaNovaConfiguracao()
                .ComSituacao(ESituacao.ATIVO)
                .ComEnderecoDaAplicacao("ecrea.creams.gov.br")
                .ComEmailDeSuporte("contato@creams.org.br")
                .ComTelefoneDeSuporte("08000")
                .ComQuantidadeDiasValidadeSenha(180).Criar());

            var usuario = _service.AlterarSenha("123456", "Teste@8957", _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Um_Novo_Historico_Deve_Ser_Gerardo()
        {

            var usuarioBD = UsuarioValidoTrocarSenha();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioBD);

            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva()).Returns(ConfiguracaoSistemaBuilder
                .CriarUmaNovaConfiguracao()
                .ComSituacao(ESituacao.ATIVO)
                .ComEnderecoDaAplicacao("ecrea.creams.gov.br")
                .ComEmailDeSuporte("contato@creams.org.br")
                .ComTelefoneDeSuporte("08000")
                .ComQuantidadeDiasValidadeSenha(180).Criar());

            var usuario = _service.AlterarSenha("123456", "Teste@8957", _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.True(usuario.HistoricoSenhas.Any(x => x.Senha == usuario.Senha && x.DataCadastro.Date == Today));
        }

        [Test]
        public void Ao_Alterar_Senha_A_Data_De_Validade_Deve_Ser_A_Data_Atual_Acrescida_Da_Quantidade_De_Dias_Da_Configuracao_Do_Sistema()
        {

            var usuarioBD = UsuarioValidoTrocarSenha();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioBD);

            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva()).Returns(ConfiguracaoSistemaBuilder
                .CriarUmaNovaConfiguracao()
                .ComSituacao(ESituacao.ATIVO)
                .ComEnderecoDaAplicacao("ecrea.creams.gov.br")
                .ComEmailDeSuporte("contato@creams.org.br")
                .ComTelefoneDeSuporte("08000")
                .ComQuantidadeDiasValidadeSenha(180).Criar());

            var usuario = _service.AlterarSenha("123456", "Teste@8957", _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.AreEqual(Today.AddDays(180), usuario.DataValidadeSenha.Value);
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_E_Nao_Encontrar_O_Usuario_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>()));

            var usuario = _service.AlterarSenhaExterno(Guid.Empty, "Teste4554");

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_E_O_Ultima_Solicitacao_Estiver_Nula_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(UsuarioValidoTrocarSenha());

            var usuario = _service.AlterarSenhaExterno(Guid.NewGuid(), "Teste4554");

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_E_O_Codigo_For_Diferente_Da_Ultima_Solicitacao_Retornar_Quebra_De_Regra()
        {
            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.UltimaSolicitacaoRedefinicaoDeSenha = UsuarioHistoricoRedefinirSenhaBuilder
                .CriarUmNoovoHistoricoRedefinirSenhaBuilder()
                .ComCodigo(Guid.NewGuid())
                .ComDataValidade(Now.AddHours(1))
                .ComEmail(usuarioBD.Email)
                .ComUsuario(usuarioBD)
                .Criar();

            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(usuarioBD);

            var usuario = _service.AlterarSenhaExterno(Guid.NewGuid(), "Teste4554");

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_E_O_Email_Do_Usuario_For_Diferente_Da_Ultima_Solicitacao_Retornar_Quebra_De_Regra()
        {

            var codigo = Guid.NewGuid();
            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.UltimaSolicitacaoRedefinicaoDeSenha = UsuarioHistoricoRedefinirSenhaBuilder
                .CriarUmNoovoHistoricoRedefinirSenhaBuilder()
                .ComCodigo(codigo)
                .ComDataValidade(Now.AddHours(1))
                .ComEmail("crea@creams.org.br")
                .ComUsuario(usuarioBD)
                .Criar();

            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(usuarioBD);

            var usuario = _service.AlterarSenhaExterno(codigo, "Teste4554");

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_E_A_Data_De_Validade_Expirou_Retornar_Quebra_De_Regra()
        {
            var codigo = Guid.NewGuid();

            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.UltimaSolicitacaoRedefinicaoDeSenha = UsuarioHistoricoRedefinirSenhaBuilder
                .CriarUmNoovoHistoricoRedefinirSenhaBuilder()
                .ComCodigo(codigo)
                .ComDataValidade(Now.AddHours(-1))
                .ComUsuario(usuarioBD)
                .ComEmail(usuarioBD.Email)
                .Criar();

            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(usuarioBD);

            var usuario = _service.AlterarSenhaExterno(codigo, "Teste4554");

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Alterar_Senha_Externo_E_Nao_Informar_A_Nova_Senha_Retornar_Quebra_De_Regra()
        {
            var codigo = Guid.NewGuid();

            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.UltimaSolicitacaoRedefinicaoDeSenha = UsuarioHistoricoRedefinirSenhaBuilder
                .CriarUmNoovoHistoricoRedefinirSenhaBuilder()
                .ComCodigo(codigo)
                .ComDataValidade(Now.AddHours(1))
                .ComUsuario(usuarioBD)
                .ComEmail(usuarioBD.Email)
                .Criar();

            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(usuarioBD);

            var usuario = _service.AlterarSenhaExterno(codigo, "");

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_E_Nova_Senha_For_Igual_A_Atual_Retornar_Quebra_De_Regra()
        {
            var codigo = Guid.NewGuid();

            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.UltimaSolicitacaoRedefinicaoDeSenha = UsuarioHistoricoRedefinirSenhaBuilder
                .CriarUmNoovoHistoricoRedefinirSenhaBuilder()
                .ComCodigo(codigo)
                .ComDataValidade(Now.AddHours(1))
                .ComUsuario(usuarioBD)
                .ComEmail(usuarioBD.Email)
                .Criar();

            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(usuarioBD);

            var usuario = _service.AlterarSenhaExterno(codigo, "123456");

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_E_Nova_Senha_Nao_Atender_Os_Requisitos_Retornar_Quebra_De_Regra()
        {
            var codigo = Guid.NewGuid();

            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.UltimaSolicitacaoRedefinicaoDeSenha = UsuarioHistoricoRedefinirSenhaBuilder
                .CriarUmNoovoHistoricoRedefinirSenhaBuilder()
                .ComCodigo(codigo)
                .ComDataValidade(Now.AddHours(1))
                .ComUsuario(usuarioBD)
                .ComEmail(usuarioBD.Email)
                .Criar();

            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(usuarioBD);

            var usuario = _service.AlterarSenhaExterno(codigo, "testeteste");

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_E_Nova_Senha_Ja_Foi_Utilizada_No_Passado_Retornar_Quebra_De_Regra()
        {
            var codigo = Guid.NewGuid();

            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.HistoricoSenhas.Add(new UsuarioHistoricoSenha { Senha = Util.Md5.Codifique("Teste@8957") });
            usuarioBD.UltimaSolicitacaoRedefinicaoDeSenha = UsuarioHistoricoRedefinirSenhaBuilder
                .CriarUmNoovoHistoricoRedefinirSenhaBuilder()
                .ComCodigo(codigo)
                .ComUsuario(usuarioBD)
                .ComEmail(usuarioBD.Email)
                .ComDataValidade(Now.AddHours(1))
                .Criar();

            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(usuarioBD);


            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioBD);

            var usuario = _service.AlterarSenhaExterno(codigo, "Teste@8957");

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_E_Nao_For_Possivel_Obter_Configuracao_Do_Sistema_Retornar_Quebra_De_Regra()
        {

            var codigo = Guid.NewGuid();

            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.UltimaSolicitacaoRedefinicaoDeSenha = UsuarioHistoricoRedefinirSenhaBuilder
                .CriarUmNoovoHistoricoRedefinirSenhaBuilder()
                .ComCodigo(codigo)
                .ComUsuario(usuarioBD)
                .ComEmail(usuarioBD.Email)
                .ComDataValidade(Now.AddHours(1))
                .Criar();

            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(usuarioBD);
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());



            var usuario = _service.AlterarSenhaExterno(codigo, "Teste@8957");

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_Que_Satisfaca_As_Regras_Do_Negocio_Retornar_Sucesso()
        {

            var codigo = Guid.NewGuid();

            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.UltimaSolicitacaoRedefinicaoDeSenha = UsuarioHistoricoRedefinirSenhaBuilder
                .CriarUmNoovoHistoricoRedefinirSenhaBuilder()
                .ComCodigo(codigo)
                .ComUsuario(usuarioBD)
                .ComEmail(usuarioBD.Email)
                .ComDataValidade(Now.AddHours(1))
                .Criar();

            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(usuarioBD);

            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva()).Returns(ConfiguracaoSistemaBuilder
                .CriarUmaNovaConfiguracao()
                .ComSituacao(ESituacao.ATIVO)
                .ComEnderecoDaAplicacao("ecrea.creams.gov.br")
                .ComEmailDeSuporte("contato@creams.org.br")
                .ComTelefoneDeSuporte("08000")
                .ComQuantidadeDiasValidadeSenha(180).Criar());

            var usuario = _service.AlterarSenhaExterno(codigo, "Teste@8957");

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_Um_Novo_Historico_Deve_Ser_Gerardo()
        {

            var codigo = Guid.NewGuid();

            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.UltimaSolicitacaoRedefinicaoDeSenha = UsuarioHistoricoRedefinirSenhaBuilder
                .CriarUmNoovoHistoricoRedefinirSenhaBuilder()
                .ComCodigo(codigo)
                .ComUsuario(usuarioBD)
                .ComEmail(usuarioBD.Email)
                .ComDataValidade(Now.AddHours(1))
                .Criar();

            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(usuarioBD);

            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva()).Returns(ConfiguracaoSistemaBuilder
                .CriarUmaNovaConfiguracao()
                .ComSituacao(ESituacao.ATIVO)
                .ComEnderecoDaAplicacao("ecrea.creams.gov.br")
                .ComEmailDeSuporte("contato@creams.org.br")
                .ComTelefoneDeSuporte("08000")
                .ComQuantidadeDiasValidadeSenha(180).Criar());

            var usuario = _service.AlterarSenhaExterno(codigo, "Teste@8957");

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.True(usuario.HistoricoSenhas.Any(x => x.Senha == usuario.Senha && x.DataCadastro.Date == Today));
        }

        [Test]
        public void Ao_Alterar_Senha_Externo_A_Data_De_Validade_Deve_Ser_A_Data_Atual_Acrescida_Da_Quantidade_De_Dias_Da_Configuracao_Do_Sistema()
        {

            var codigo = Guid.NewGuid();

            var usuarioBD = UsuarioValidoTrocarSenha();
            usuarioBD.UltimaSolicitacaoRedefinicaoDeSenha = UsuarioHistoricoRedefinirSenhaBuilder
                .CriarUmNoovoHistoricoRedefinirSenhaBuilder()
                .ComCodigo(codigo)
                .ComUsuario(usuarioBD)
                .ComEmail(usuarioBD.Email)
                .ComDataValidade(Now.AddHours(1))
                .Criar();

            _repository.Setup(x => x.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(It.IsAny<Guid>())).Returns(usuarioBD);

            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva()).Returns(ConfiguracaoSistemaBuilder
                .CriarUmaNovaConfiguracao()
                .ComSituacao(ESituacao.ATIVO)
                .ComEnderecoDaAplicacao("ecrea.creams.gov.br")
                .ComEmailDeSuporte("contato@creams.org.br")
                .ComTelefoneDeSuporte("08000")
                .ComQuantidadeDiasValidadeSenha(180).Criar());

            var usuario = _service.AlterarSenhaExterno(codigo, "Teste@8957");

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.AreEqual(Today.AddDays(180), usuario.DataValidadeSenha.Value);
        }


    }
}
