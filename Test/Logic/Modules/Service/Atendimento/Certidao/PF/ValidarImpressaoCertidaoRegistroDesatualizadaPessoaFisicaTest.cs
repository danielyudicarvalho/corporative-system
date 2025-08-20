namespace Test.Logic.Modules.Service.Atendimento.Certidao.PF
{
    using Builders.Atendimento.Certidao.PF;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Atendimento.Certidao.PF;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using global::Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Services.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Moq;
    using NUnit.Framework;
    using System;
    using static System.DateTime;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;

    [TestFixture]
    public class ValidarImpressaoCertidaoRegistroDesatualizadaPessoaFisicaTest
    {
        private readonly ICertidaoPessoaFisicaService _service;
        private readonly Mock<ICertidaoPessoaFisicaRepository> _repository;
        private readonly UsuarioLogado _usuarioLogado;
        private readonly Mock<IArtSistemaLegadoRepository> artLegadoRepository;
        private readonly Mock<IAnexoService> anexoService;
        private readonly Mock<IEnviarEmail> enviarEmail;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly Mock<IMensagemPadraoService> mensagemPadraoService;

        public ValidarImpressaoCertidaoRegistroDesatualizadaPessoaFisicaTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36 };
            _repository = new Mock<ICertidaoPessoaFisicaRepository>();
            var processoAIRepository = new Mock<IProcessoAutoInfracaoRepository>();
            var profissionalSistemaService = new Mock<IProfissionalSistemaService>();
            var artRepository = new Mock<IArtRepository>();
            var processoAtendimentoRepository = new Mock<IProcessoAtendimentoRepository>();
            enviarEmail = new Mock<IEnviarEmail>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            anexoService = new Mock<IAnexoService>();
            artLegadoRepository = new Mock<IArtSistemaLegadoRepository>();
            mensagemPadraoService = new Mock<IMensagemPadraoService>();

            _repository.Setup(_ => _.Inserir(It.IsAny<CertidaoPessoaFisica>())).Returns(true);

            _service = new CertidaoPessoaFisicaService(_repository.Object, profissionalSistemaService.Object, processoAIRepository.Object, artRepository.Object, artLegadoRepository.Object, processoAtendimentoRepository.Object, anexoService.Object, enviarEmail.Object, configuracaoSistemaService.Object,mensagemPadraoService.Object);
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_O_Numero_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_A_Impressão()
        {
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>()));

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistroDesatualizada(Guid.Empty.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Cuja_A_Mesma_Não_For_Do_Tipo_Registro_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Georreferenciamento)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistroDesatualizada(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Cuja_A_Mesma_Não_Estiver_Vencida_E_Tiver_Ativa_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today.AddDays(1))
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistroDesatualizada(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Cuja_A_Mesma_Estiver_DESATUALIZADA_Mas_O_Usuario_Logado_Não_For_do_CREA_Não_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.DESATUALIZADA)
                .ComNumero(numero)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var usuario = new UsuarioLogado { UsuarioID = 6, GrupoAcessoID = (int)EGrupoAcesso.EXTERNO };

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistroDesatualizada(numero.ToString(), usuario);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Cuja_A_Mesma_Estiver_Vencida_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistroDesatualizada(numero.ToString(), _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Cuja_A_Mesma_Estiver_DESATUALIZADA_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.DESATUALIZADA)
                .ComNumero(numero)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistroDesatualizada(numero.ToString(), _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }
    }
}