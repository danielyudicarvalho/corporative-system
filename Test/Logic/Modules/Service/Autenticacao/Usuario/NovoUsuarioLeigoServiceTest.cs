namespace Test.Logic.Modules.Service.Autenticacao.Usuario
{
    using Builders.Administracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Autenticacao.GovBr;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class UsuarioServiceTest
    {
        [Test]
        public void Ao_Cadastar_Novo_Usuário_Leigo_Cuja_Pessoa_Física_Não_Estiver_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var usuario = _service.NovoUsuarioLeigo(0, EOrigemCadastro.ECrea, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuário_Leigo_E_Não_For_Possível_Obter_Grupo_Acesso_Leigo_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaFisicaLeiga);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfilLeigo());
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.NovoUsuarioLeigo(2, EOrigemCadastro.ECrea, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuário_Leigo_Cujo_Email_Já_Exista_Para_Outro_Usuário_Retornar_Quebra_De_Regra()
        {
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaFisicaLeiga);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfilLeigo()).Returns(GrupoAcessoPerfilLeigo);
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(true);
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.NovoUsuarioLeigo(2, EOrigemCadastro.ECrea, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuário_Sem_Informar_O_Email_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaFisicaLeiga();
            pessoaFisica.Email = null;
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfilLeigo()).Returns(GrupoAcessoPerfilLeigo);
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.NovoUsuarioLeigo(2, EOrigemCadastro.ECrea, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuário_Cujo_Email_Esteja_Invalido_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaFisicaLeiga();
            pessoaFisica.Email = "email";
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfilLeigo()).Returns(GrupoAcessoPerfilLeigo);
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.NovoUsuarioLeigo(2, EOrigemCadastro.ECrea, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuário_E_Não_For_Possível_Obter_A_Configuracao_Do_Sistema_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaFisicaLeiga();
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfilLeigo()).Returns(GrupoAcessoPerfilLeigo);
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva());

            var usuario = _service.NovoUsuarioLeigo(2, EOrigemCadastro.ECrea, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuário_Que_Satisfaçam_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var pessoaFisica = PessoaFisicaLeiga();
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfilLeigo()).Returns(GrupoAcessoPerfilLeigo);
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);
            _configuracaoSistemaRepository.Setup(x => x.ObterConfiguracaoAtiva()).Returns(ConfiguracaoSistemaBuilder.CriarUmaNovaConfiguracao().ComQuantidadeDiasValidadeSenha(180).Criar());

            var usuario = _service.NovoUsuarioLeigo(2, EOrigemCadastro.ECrea, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuário_Que_Ja_Exista_Com_Perfil_De_Leigo_Retornar_Sucesso()
        {
            var usuarioPF = new Usuario { UsuarioID = 1, PessoaID = 2 };
            usuarioPF.AdicionarUsuarioGrupoAcessoPerfil(1, 3);
            usuarioPF.UsuarioGrupoAcessoPerfils.First().GrupoAcessoPerfil = GrupoAcessoPerfilLeigo();
            var pessoaFisica = PessoaFisicaLeiga();
            pessoaFisica.Usuarios.Add(usuarioPF);
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfilLeigo()).Returns(GrupoAcessoPerfilLeigo);
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);

            var usuario = _service.NovoUsuarioLeigo(2, EOrigemCadastro.ECrea, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Novo_Usuário_Que_Ja_Exista_E_Não_Tenha_Perfil_De_Leigo_Associar_O_Perfil_E_Retornar_Sucesso()
        {
            var usuarioPF = new Usuario { UsuarioID = 1, PessoaID = 2 };
            var pessoaFisica = PessoaFisicaLeiga();
            pessoaFisica.Usuarios.Add(usuarioPF);
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _grupoAcessoPerfilRepository.Setup(x => x.ObterGrupoAcessoPerfilLeigo()).Returns(GrupoAcessoPerfilLeigo);
            _repository.Setup(x => x.ExisteUsuarioComEmailInformado(It.IsAny<string>())).Returns(false);

            var usuario = _service.NovoUsuarioLeigo(2, EOrigemCadastro.ECrea, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.True(usuario.UsuarioGrupoAcessoPerfils.Any(), usuario.ObterMensagensPorExtenso());
        }

        private PessoaFisica PessoaFisicaLeiga()
        {
            return new PessoaFisica { PessoaID = 2, Nome = "Manuel", CpfCnpj = "86416312085", Email = "manuel@teste.com" };
        }
        private GrupoAcessoPerfil GrupoAcessoPerfilLeigo()
        {
            return new GrupoAcessoPerfil
            { GrupoAcessoPerfilID = 1, PerfilID = (int)EPerfil.LEIGO, GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, SituacaoValorID = ESituacao.ATIVO };
        }
    }
}