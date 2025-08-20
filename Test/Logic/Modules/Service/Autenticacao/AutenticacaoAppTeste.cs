namespace Test.Logic.Modules.Service.Autenticacao
{
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Services.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Autenticacao.Usuario;

    [TestFixture]
    public class AutenticacaoAppTeste
    {
        private readonly IUsuarioService _service;
        private readonly Mock<IUsuarioRepository> _repositorioUsuario;
        private readonly Mock<IGrupoAcessoPerfilRepository> _grupoAcessoPerfilRepository;
        private readonly Mock<IPessoaFisicaRepository> _pessoaFisicaRepository;
        private readonly Mock<IEnviarEmail> _enviarEmail;
        private readonly Mock<IConfiguracaoSistemaRepository> _configuracaoSistemaRepository;
        private readonly Mock<IAnexoService> anexoService;
        private readonly Mock<IExpedienteRepository> expedienteRepository;
        private readonly Mock<IFeriadoRepository> feriadoRepository;

        public AutenticacaoAppTeste()
        {
            _repositorioUsuario = new Mock<IUsuarioRepository>();
            _grupoAcessoPerfilRepository = new Mock<IGrupoAcessoPerfilRepository>();
            _pessoaFisicaRepository = new Mock<IPessoaFisicaRepository>();
            _configuracaoSistemaRepository = new Mock<IConfiguracaoSistemaRepository>();
            _enviarEmail = new Mock<IEnviarEmail>();
            anexoService = new Mock<IAnexoService>();
            expedienteRepository = new Mock<IExpedienteRepository>();
            feriadoRepository = new Mock<IFeriadoRepository>();
            _service = new UsuarioService(_repositorioUsuario.Object,_pessoaFisicaRepository.Object,_grupoAcessoPerfilRepository.Object,_enviarEmail.Object,_configuracaoSistemaRepository.Object,anexoService.Object, expedienteRepository.Object,feriadoRepository.Object);
        }

        [Test]
        public void Dado_Usuario_Que_Não_Informou_Cpf_Ao_Chamar_O_Método_AutenticarApp_Não_Deve_Autenticar()
        {
            ConfigurarMokUsuarioPadrao();

            var retorno = _service.AutenticarApp(string.Empty, "123456");

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Usuario_Que_Informou_Cpf_Inválido_Ao_Chamar_O_Método_AutenticarApp_Não_Deve_Autenticar()
        {
            ConfigurarMokUsuarioPadrao();

            var retorno = _service.AutenticarApp("9999999999", "123456");

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Usuario_Que_Não_Informou_Senha_Ao_Chamar_O_Método_AutenticarApp_Não_Deve_Autenticar()
        {
            ConfigurarMokUsuarioPadrao();

            var retorno = _service.AutenticarApp("19164664600", string.Empty);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Usuario_Que_Informou_Senha_E_Cpf_Inorreto_Ao_Chamar_O_Método_AutenticarApp_Não_Deve_Autenticar()
        {
            ConfigurarMok(null);

            var retorno = _service.AutenticarApp("19164664600", "123456");

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Usuario_Que_Informou_Senha_E_Cpf_Correto_Ao_Chamar_O_Método_AutenticarApp_Deve_Autenticar()
        {
            ConfigurarMokUsuarioPadrao();

            var retorno = _service.AutenticarApp("19164664600", "123456");

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Usuario_Que_Informou_Senha_E_Cpf_Correto_Mas_esteja_Inativo_Ao_Chamar_O_Método_AutenticarApp_Deve_Autenticar()
        {
            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComSituacaoUsuario(ESituacao.INATIVO)
                .ComCargoDeFiscal()
                .ComCpf("19164664600")
                .ComSenha("123456")
                .Criar();
            ConfigurarMok(usuario);

            var retorno = _service.AutenticarApp("19164664600", "123456");

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Usuario_Que_Informou_Senha_E_Cpf_Correto_Mas_esteja_Cancelado_Ao_Chamar_O_Método_AutenticarApp_Deve_Autenticar()
        {
            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComSituacaoUsuario(ESituacao.CANCELADO)
                .ComCargoDeFiscal()
                .ComCpf("19164664600")
                .ComSenha("123456")
                .Criar();
            ConfigurarMok(usuario);

            var retorno = _service.AutenticarApp("19164664600", "123456");

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Usuario_Que_Informou_Senha_E_Cpf_Correto_Mas_Que_Não_Seja_Fiscal_Ao_Chamar_O_Método_AutenticarApp_Não_Deve_Autenticar()
        {
            ConfigurarMok(UsuarioBuilder.CriarUmNovoUsuario()
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComCpf("19164664600")
                .ComSenha("123456")
                .ComSituacaoSenha(ESituacao.ATIVO)
                .Criar());

            var retorno = _service.AutenticarApp("19164664600", "123456");

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        private void ConfigurarMok(global::Domain.Logic.Entities.Autenticacao.Usuario usuario)
        {
            _repositorioUsuario.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(usuario);
        }

        private void ConfigurarMokUsuarioPadrao()
        {
            ConfigurarMok(UsuarioBuilder.CriarUmNovoUsuario()
                .ComCargoDeFiscal()
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComCpf("19164664600")
                .ComSenha(Util.Md5.Codifique("123456"))
                .Criar());
        }
    }
}