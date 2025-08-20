namespace Test.Logic.Modules.Service.Autenticacao.Usuario
{
    using Builders.Administracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class UsuarioServiceTest
    {
        [Test]
        public void Ao_Cadastar_Novo_Usuario_Por_Perfil_Cuja_Pessoa_Fisica_Não_Estiver_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var usuario = _service.NovoUsuarioPorPerfil(0,EPerfil.CONSELHEIRO, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuario_Por_Perfil_E_Não_For_Possível_Obter_Grupo_Acesso_Por_Perfil_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaFisicaLeiga);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfiPorPerfilEGrupoAcesso(It.IsAny<EPerfil>(),It.IsAny<EGrupoAcesso>()));
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.NovoUsuarioPorPerfil(2, 0, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuario_Por_Perfil_Cujo_Email_Já_Exista_Para_Outro_Usuário_Retornar_Quebra_De_Regra()
        {
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaFisicaLeiga);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfiPorPerfilEGrupoAcesso(It.IsAny<EPerfil>(), It.IsAny<EGrupoAcesso>())).Returns(GrupoAcessoPerfil(EPerfil.CONSELHEIRO));
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(true);
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.NovoUsuarioPorPerfil(2, EPerfil.CONSELHEIRO, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuario_Por_Perfil_Sem_Informar_O_Email_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaFisicaLeiga();
            pessoaFisica.Email = null;
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfiPorPerfilEGrupoAcesso(It.IsAny<EPerfil>(), It.IsAny<EGrupoAcesso>())).Returns(GrupoAcessoPerfil(EPerfil.CONSELHEIRO));
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.NovoUsuarioPorPerfil(2, EPerfil.CONSELHEIRO, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuario_Por_Perfil_Cujo_Email_Estiver_Invalido_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaFisicaLeiga();
            pessoaFisica.Email = "email";
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfiPorPerfilEGrupoAcesso(It.IsAny<EPerfil>(), It.IsAny<EGrupoAcesso>())).Returns(GrupoAcessoPerfil(EPerfil.CONSELHEIRO));
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.NovoUsuarioPorPerfil(2, EPerfil.CONSELHEIRO, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuario_Por_Perfil_E_Não_For_Possível_Obter_A_Configuracao_Do_Sistema_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaFisicaLeiga();
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfiPorPerfilEGrupoAcesso(It.IsAny<EPerfil>(), It.IsAny<EGrupoAcesso>())).Returns(GrupoAcessoPerfil(EPerfil.CONSELHEIRO));
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.NovoUsuarioPorPerfil(2, EPerfil.CONSELHEIRO, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuario_Por_Perfil_Que_Satisfaçam_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var pessoaFisica = PessoaFisicaLeiga();
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfiPorPerfilEGrupoAcesso(It.IsAny<EPerfil>(), It.IsAny<EGrupoAcesso>())).Returns(GrupoAcessoPerfil(EPerfil.CONSELHEIRO));
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva()).Returns(ConfiguracaoSistemaBuilder.CriarUmaNovaConfiguracao().ComQuantidadeDiasValidadeSenha(180).Criar());

            var usuario = _service.NovoUsuarioPorPerfil(2, EPerfil.CONSELHEIRO, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuario_Por_Perfil_Que_Ja_Exista_Com_Perfil_Informado_Retornar_Sucesso()
        {
            var usuarioPF = new Usuario { UsuarioID = 1, PessoaID = 2 };
            usuarioPF.AdicionarUsuarioGrupoAcessoPerfil(2, 3);
            usuarioPF.UsuarioGrupoAcessoPerfils.First().GrupoAcessoPerfil = GrupoAcessoPerfil(EPerfil.CONSELHEIRO);
            var pessoaFisica = PessoaFisicaLeiga();
            pessoaFisica.Usuarios.Add(usuarioPF);
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfiPorPerfilEGrupoAcesso(It.IsAny<EPerfil>(), It.IsAny<EGrupoAcesso>())).Returns(GrupoAcessoPerfil(EPerfil.CONSELHEIRO));
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);

            var usuario = _service.NovoUsuarioPorPerfil(2, EPerfil.CONSELHEIRO, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuario_Por_Perfil_Que_Ja_Exista_E_Não_Tenha_Perfil_Informado_Associar_O_Perfil_E_Retornar_Sucesso()
        {
            var usuarioPF = new Usuario { UsuarioID = 1, PessoaID = 2 };
            var pessoaFisica = PessoaFisicaLeiga();
            pessoaFisica.Usuarios.Add(usuarioPF);
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfiPorPerfilEGrupoAcesso(It.IsAny<EPerfil>(), It.IsAny<EGrupoAcesso>())).Returns(GrupoAcessoPerfil(EPerfil.CONSELHEIRO));
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);

            var usuario = _service.NovoUsuarioPorPerfil(2, EPerfil.CONSELHEIRO, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.True(usuario.UsuarioGrupoAcessoPerfils.Any(), usuario.ObterMensagensPorExtenso());
        }

        private GrupoAcessoPerfil GrupoAcessoPerfil(EPerfil perfilID)
        {
            return new GrupoAcessoPerfil
            { GrupoAcessoPerfilID = 1, PerfilID = (int)perfilID, GrupoAcessoID = (int)EGrupoAcesso.CREA, SituacaoValorID = ESituacao.ATIVO };
        }
    }
}