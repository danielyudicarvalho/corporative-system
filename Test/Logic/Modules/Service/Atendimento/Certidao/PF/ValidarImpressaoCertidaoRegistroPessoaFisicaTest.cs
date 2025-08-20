namespace Test.Logic.Modules.Service.Atendimento.Certidao.PF
{
    using Builders.Atendimento.Certidao.PF;
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Atendimento.Certidao.PF;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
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
    using System.Linq;
    using static System.DateTime;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;

    [TestFixture]
    public class ValidarImpressaoCertidaoRegistroPessoaFisicaTest
    {
        private readonly ICertidaoPessoaFisicaService _service;
        private readonly Mock<ICertidaoPessoaFisicaRepository> _repository;
        private readonly Mock<IProfissionalSistemaService> _profissionalSistemaService;
        private readonly UsuarioLogado _usuarioLogado;
        private readonly Mock<IArtSistemaLegadoRepository> artLegadoRepository;
        private readonly Mock<IAnexoService> anexoService;
        private readonly Mock<IEnviarEmail> enviarEmail;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly Mock<IMensagemPadraoService> mensagemPadraoService;
        public ValidarImpressaoCertidaoRegistroPessoaFisicaTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36 };
            _repository = new Mock<ICertidaoPessoaFisicaRepository>();
            var processoAIRepository = new Mock<IProcessoAutoInfracaoRepository>();
            _profissionalSistemaService = new Mock<IProfissionalSistemaService>();
            var artRepository = new Mock<IArtRepository>();
            var processoAtendimentoRepository = new Mock<IProcessoAtendimentoRepository>();
            artLegadoRepository = new Mock<IArtSistemaLegadoRepository>();
            anexoService = new Mock<IAnexoService>();
            enviarEmail = new Mock<IEnviarEmail>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            mensagemPadraoService = new Mock<IMensagemPadraoService>();

            _repository.Setup(_ => _.Inserir(It.IsAny<CertidaoPessoaFisica>())).Returns(true);

            _service = new CertidaoPessoaFisicaService(_repository.Object, _profissionalSistemaService.Object, processoAIRepository.Object, artRepository.Object, artLegadoRepository.Object, processoAtendimentoRepository.Object, anexoService.Object, enviarEmail.Object, configuracaoSistemaService.Object,mensagemPadraoService.Object);
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_O_Numero_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_A_Impressão()
        {
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>()));

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(Guid.Empty.ToString(), _usuarioLogado);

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

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Cuja_A_Mesma_Estiver_Vencida_Não_Deve_Permitir_A_Impressão()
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

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Cuja_A_Mesma_Não_Estiver_Ativa_Não_Deve_Permitir_A_Impressão()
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

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_O_Nome_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.Nome = "Novo nome";

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_Ao_Obter_O_Profissional_Retorne_Invalido_Invalidar_Certidao_E_Gravar_O_Motivo_Da_Desatualizacao()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            profissionalSistema.AdicionarQuebraDeRegra("Profissional com débito de anuidade");
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaFisica.DESATUALIZADA, certidaoPessoaFisica.SituacaoValorID);
            Assert.True(!string.IsNullOrEmpty(certidaoPessoaFisica.MotivoDesatualizacao));
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_O_RG_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.RG = "98989898";

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_A_UFRG_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.UFRgID = EUF.AM;

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_O_Numero_Do_Registro_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.NumeroRegistro = "6656";

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_A_Data_De_Registro_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.DataRegistro = Today.AddDays(-25);

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_O_Numero_Do_Visto_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.NumeroVisto = "6656";

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_O_Numero_Do_RNP_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.RegistroNacionalProfissional = "6656";

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_A_UF_Do_Registro_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.UFRegistroValorID = EUF.AC;

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_Titulo_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.Titulo = "55a";

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_O_Endereco_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.Endereco = "55a";

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_As_InformacoesComplementares_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.InformacoesComplementares = "55a";

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_A_Quantidade_De_Titulos_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.Titulos.Remove(certidao.Titulos.First());

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_A_Quantidade_De_Anotações_De_Cursos_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.Cursos.Remove(certidao.Cursos.First());

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_As_Informações_Dos_Titulos_Do_Profissional_Não_Forem_Iguais_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            foreach (var titulo in certidao.Titulos) titulo.Restricao = "Restrito";

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_As_Em_Que_A_Data_De_Validade_Da_Contra_Prova_For_Menor_Que_Da_Original_Não_Deve_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            certidao.DataValidade = certidao.DataValidade.Value.AddDays(1);

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_As_Informações_Cadastrais_Não_Forem_Iguais_A_Situação_Da_Certidao_Deve_Ser_DESATUALIZADA()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            foreach (var titulo in certidao.Titulos) titulo.Restricao = "Restrito";

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaFisica.DESATUALIZADA, certidaoPessoaFisica.SituacaoValorID);
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_As_Informações_Cadastrais_Não_Forem_Iguais_A_Certidao_Deve_Estar_Vinculada_A_Uma_Certidao_De_Contraprova()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            certidao = _service.Nova(certidao, _usuarioLogado);
            foreach (var titulo in certidao.Titulos) titulo.Restricao = "Restrito";

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.CertidaoPessoaFisicaContraprova != null);
            Assert.AreEqual(ESituacaoCertidaoPessoaFisica.CONTRAPROVA, certidaoPessoaFisica.CertidaoPessoaFisicaContraprova.SituacaoValorID);
        }

        [Test]
        public void Ao_Validar_A_Impressão_De_Certidão_Em_Que_Todos_Campos_Cadastrais_Forem_Iguais_Permitir_A_Impressão()
        {
            var numero = Guid.NewGuid();
            var certidao = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComDataValidade(Today)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComNumero(numero)
                .ComProfissionalPessoaID(5)
                .Criar();
            _repository.Setup(x => x.ObterPorNumero(It.IsAny<Guid>())).Returns(certidao);
            var profissionalSistema = ProfissionalSistemaValido();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _service.Nova(certidao, _usuarioLogado);

            var certidaoPessoaFisica = _service.ValidarImpressaoCertidaoDeRegistro(numero.ToString(), _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        private ProfissionalSistema ProfissionalSistemaValido()
        {
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComConselhoRegionalID(EConselhoRegional.CREA___MS)
                .ComUf(EUF.MS.Descricao())
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComNome("Municipio")
                .ComMunicipioID(1)
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
            var endereco = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComBairro("Bairro")
                .ComCaixaPostal("123")
                .ComCep("12345789")
                .ComEnderecoID(1)
                .ComLogradouro("Logradouro")
                .ComMunicipio(municipio)
                .ComNumero("123")
                .ComPaisID(1)
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .ComCpfCnpj("94235276808")
                .ComEmail("email@gmail.com")
                .ComNome("Nome")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .AdicionarEndereco(endereco)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComDataEmissaoRG(Today.AddYears(-50))
                .ComDataNascimento(Today.AddYears(-60))
                .ComEstadoCivil(ETipoEstadoCivil.SOLTEIRO)
                .ComFatorRH(EFatorRH.POSITIVO)
                .ComMunicipioEleitoralID(1)
                .ComMunicipioNaturalidadeID(1)
                .ComNaturalidade("Naturalidade")
                .ComNomeMae("Nome mãe")
                .ComNomePai("Nome pai")
                .ComNumeroTituloEleitoral("663311781902")
                .ComOrgaoEmissorID(1)
                .ComPaisNacionalidade(EPais.Brasil)
                .ComPaisNaturalidade(EPais.Brasil)
                .ComRg("139118871")
                .ComSecaoEleitoral(048)
                .ComSexo(ETipoSexo.MASCULINO)
                .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                .ComTipoSanguineo(ETipoSanguineo.O)
                .ComUfRG(EUF.MS)
                .ComZonaEleitoral(123)
                .ComPessoa(pessoa)
                .Criar();
            var anotacaoCurso = ProfissionalSistemaAnotacaoCursoBuilder
                .CriarUmNovoProfissionalSistemaAnotacaoCurso()
                .ComTipoAnotacaoCurso(ETipoAnotacaoCurso.Aperfeiçoamento)
                .ComNomeCurso("Nome")
                .ComDescricao("Descrição")
                .ComInstituicaoEnsino("Instituição")
                .ComDataInicio(Today.AddYears(-1))
                .ComDataConclusao(Today.AddMonths(-2))
                .ComSituacao(ESituacaoProfissionalSistemaAnotacaoCurso.ATIVO)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(10)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTipoProfissional(ETipoProfissional.Registro)
                .ComDataDeRegistroEm(Today.AddDays(-100))
                .ComNumeroDeRegistro("123456")
                .ComPontuacao(10)
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("123456")
                .ComTituloSuperiorDefinitivoValido()
                .ComTituloTecnicoDefinitivoValido()
                .ComTituloQueEmiteRA()
                .ComAnuidadeDoExercicioQuitada(Today.Year, 600, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarPessoaFisica(pessoaFisica)
                .AdicionarAnotacaoCurso(anotacaoCurso)
                .Criar();

            profissionalSistema.Titulos.ToList().ForEach(t => t.Profissional = profissionalSistema);
            profissionalSistema.Cursos.ToList().ForEach(t => t.ProfissionalSistema = profissionalSistema);
            return profissionalSistema;
        }
    }
}