namespace Test.Logic.Modules.Service.Atendimento.Certidao.PF
{
    using Builders.Atendimento.Certidao.PF;
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Builders.RecuperacaoCredito;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Atendimento.Certidao.PF;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Services.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Test.Logic.Builders.DividaAtiva;
    using static System.DateTime;

    [TestFixture]
    public partial class NovaCertidaoPessoaFisicaTest
    {
        private readonly ICertidaoPessoaFisicaService _service;
        private readonly Mock<IProcessoAutoInfracaoRepository> _processoAIRepository;
        private readonly Mock<IProfissionalSistemaService> _profissionalSistemaService;
        private readonly Mock<IArtRepository> _artRepository;
        private readonly UsuarioLogado _usuarioLogado;
        private readonly Mock<IArtSistemaLegadoRepository> artLegadoRepository;
        private readonly Mock<IAnexoService> anexoService;
        private readonly Mock<IEnviarEmail> enviarEmail;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly Mock<IMensagemPadraoService> mensagemPadraoService;

        public NovaCertidaoPessoaFisicaTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36 };

            _processoAIRepository = new Mock<IProcessoAutoInfracaoRepository>();
            _profissionalSistemaService = new Mock<IProfissionalSistemaService>();
            _artRepository = new Mock<IArtRepository>();
            artLegadoRepository = new Mock<IArtSistemaLegadoRepository>();
            enviarEmail = new Mock<IEnviarEmail>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            var repository = new Mock<ICertidaoPessoaFisicaRepository>();
            var processoAtendimentoRepository = new Mock<IProcessoAtendimentoRepository>();
            anexoService = new Mock<IAnexoService>();
            mensagemPadraoService = new Mock<IMensagemPadraoService>();

            repository.Setup(_ => _.Inserir(It.IsAny<CertidaoPessoaFisica>())).Returns(true);

            _service = new CertidaoPessoaFisicaService(repository.Object, _profissionalSistemaService.Object, _processoAIRepository.Object, _artRepository.Object, artLegadoRepository.Object, processoAtendimentoRepository.Object, anexoService.Object, enviarEmail.Object, configuracaoSistemaService.Object, mensagemPadraoService.Object);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Em_Que_O_Profissional_Do_Sistema_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Emitir_Certidão()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Em_Que_O_Tipo_Da_Certidão_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Emitir_Certidão()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Em_Que_O_Profissional_Do_Sistema_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Emitir_Certidão()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            profissionalSistema.EhValido = false;
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComProfissionalPessoaID(10)
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Em_Que_O_Tipo_Da_Certidão_Seja_Georreferenciamento_E_O_Profissional_Do_Sistema_Não_Possui_Títulos_Válidos_Que_PossuiGeorreferenciamento_Não_Deve_Permitir_Emitir_Certidão()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            profissionalSistema.Titulos.ToList().ForEach(t => t.PossuiGeorreferenciamento = false);
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Georreferenciamento)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_O_Campo_SituaçãoValorID_Deve_Ser_Ativa()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaFisica.ATIVA, certidaoPessoaFisica.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_O_Campo_Numero_Deve_Ter_Sido_Gerado()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreNotEqual(Guid.Empty, certidaoPessoaFisica.Numero);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_O_Campo_Título_Deve_Corresponder_Aos_Títulos_Válidos_Do_Profissional()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(string.Join(" - ", profissionalSistema.TitulosValidos.Select(x => x.DescricaoTitulo)), certidaoPessoaFisica.Titulo);
        }

        //[Test]
        //public void Dada_Uma_Emissão_De_Certidão_Realizada_O_Campo_Endereco_Deve_Corresponder_Ao_Endereço_De_Correspondência_Do_Profissional()
        //{
        //    var profissionalSistema = ProfissionalSistemaValido();
        //    var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
        //        .CriarUmaNovaCertidaoPessoaFisica()
        //        .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
        //        .ComProfissionalPessoaID(10)
        //        .Criar();
        //    var endereco = profissionalSistema.Enderecos.First(x => x.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA);
        //    _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

        //    certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

        //    Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        //    Assert.AreEqual(endereco.ToString(), certidaoPessoaFisica.Endereco);
        //}

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_A_Quantidade_De_Títulos_Da_Certidão_Deve_Ser_A_Quantidade_De_Títulos_Válidos_Do_Profissional()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(profissionalSistema.TitulosValidos.Count(), certidaoPessoaFisica.Titulos.Count);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_A_Quantidade_De_Cursos_Da_Certidão_Deve_Ser_A_Quantidade_De_Anotações_De_Cursos_Ativos_Do_Profissional()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(profissionalSistema.CursosAtivos.Count(), certidaoPessoaFisica.Cursos.Count);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Georreferenciamento_O_Campo_Título_Deve_Corresponder_Aos_Títulos_Válidos_Que_Possui_Georreferenciamento_Do_Profissional()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Georreferenciamento)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(string.Join(" - ", profissionalSistema.TitulosValidos.Where(x => x.PossuiGeorreferenciamento).Select(x => x.DescricaoTitulo)), certidaoPessoaFisica.Titulo);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Georreferenciamento_A_Quantidade_De_Títulos_Da_Certidão_Deve_Ser_A_Quantidade_De_Títulos_Válidos_Que_Possui_Georreferenciamento_Do_Profissional()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Georreferenciamento)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(profissionalSistema.TitulosValidos.Count(x => x.PossuiGeorreferenciamento), certidaoPessoaFisica.Titulos.Count);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Os_Campos_RG_UFRgID_Nome_NumeroRegistro_NumeroVisto_RegistroNacionalProfissional_UFRegistroValorID_ProfissionalPessoaID_Devem_Corresponder_Aos_Dados_Do_Profissional()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            _processoAIRepository
                .Setup(_ => _.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(It.IsAny<string>())).Returns(Enumerable.Empty<ProcessoAutoInfracao>().AsQueryable);


            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(profissionalSistema.RG, certidaoPessoaFisica.RG);
            Assert.AreEqual(profissionalSistema.UFRG, certidaoPessoaFisica.UFRgID);
            Assert.AreEqual(profissionalSistema.Nome, certidaoPessoaFisica.Nome);
            Assert.AreEqual(profissionalSistema.NumeroRegistro, certidaoPessoaFisica.NumeroRegistro);
            Assert.AreEqual(profissionalSistema.NumeroVisto, certidaoPessoaFisica.NumeroVisto);
            Assert.AreEqual(profissionalSistema.RegistroNacionalProfissional, certidaoPessoaFisica.RegistroNacionalProfissional);
            Assert.AreEqual(profissionalSistema.UFRegistroID, certidaoPessoaFisica.UFRegistroValorID);
            Assert.AreEqual(profissionalSistema.PessoaID, certidaoPessoaFisica.ProfissionalPessoaID);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_O_Campo_DataCadastro_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, certidaoPessoaFisica.DataCadastro.Date);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_O_Campo_UsuarioCadastroID_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, certidaoPessoaFisica.UsuarioCadastroID);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_O_Profissional_Com_Anuidade_Quitada_E_Sem_Processo_AI_A_Data_De_Validade_Deve_Ser_Trinta_E_Um_De_Marco_Do_Próximo_Ano()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _processoAIRepository
                .Setup(_ => _.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(It.IsAny<string>())).Returns(Enumerable.Empty<ProcessoAutoInfracao>().AsQueryable);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);


            var dataEsperada = new DateTime(Today.AddYears(1).Year, (int)EMes.MARÇO, 31);


            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(dataEsperada, certidaoPessoaFisica.DataValidade);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_O_Profissional_Com_Anuidade_Quitada_E_Com_Processo_AI_A_Data_De_Validade_Deve_Ser_A_Menor_Data_De_Validade_Da_Parcela_Sem_Pagamento()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();

            var processosAI = new List<ProcessoAutoInfracao> { ProcessoAutoInfracaoValido() };

            var dataParcela = ProcessoAutoInfracaoValido().ConfissoesDeDivida.First().ParcelasAtivas
                .Select(x => x.DataVencimento).Min();

            _processoAIRepository
                .Setup(_ => _.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(It.IsAny<string>()))
                .Returns(processosAI.AsQueryable);

            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(dataParcela, certidaoPessoaFisica.DataValidade);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_O_Profissional_Com_Anuidade_Parcelada_E_Com_Processo_AI_A_Data_De_Validade_Deve_Ser_A_Menor_Data_De_Validade_Da_Parcela_Sem_Pagamento()
        {
            var profissionalSistema = ProfissionalSistemaValido();

            var anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(Today.Year)
                .ComPagamentoIniciadoEmAberto(Today)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComDataDePagamento(Today)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();

            profissionalSistema.AnuidadesProfissional.Clear();
            profissionalSistema.AnuidadesProfissional.Add(anuidadeEmAberto);

            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();

            var processosAI = new List<ProcessoAutoInfracao> { ProcessoAutoInfracaoValido() };

            var dataParcelaAnuidade = anuidadeEmAberto.Parcelas.Where(t => t.DataPagamento == null).Select(x => x.DataVencimento).Min();

            var dataParcelaProcesso = ProcessoAutoInfracaoValido().ConfissoesDeDivida.First().ParcelasAtivas
                .Select(x => x.DataVencimento).Min();

            var dataParcela = dataParcelaAnuidade > dataParcelaProcesso ? dataParcelaProcesso : dataParcelaAnuidade;

            _processoAIRepository
                .Setup(_ => _.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(It.IsAny<string>()))
                .Returns(processosAI.AsQueryable);

            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(dataParcela, certidaoPessoaFisica.DataValidade);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Profissional_Possua_Recuperação_De_Crédito_Ativa_Em_Aberto_A_Data_De_Validade_Deve_Ser_A_Menor_Data_De_Validade_Da_Parcela_Sem_Pagamento()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var parcela1RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(1)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComValorPago(300)
                .ComDataPagamento(Today)
                .Criar();
            var parcela2RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(2)
                .ComDataVencimento(Today.AddMonths(1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .Criar();
            var parcela3RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(3)
                .ComDataVencimento(Today.AddMonths(2))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComRecuperacaoCreditoID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComPessoa(profissionalSistema)
                .ComValorDevido(900)
                .ComTotalParcelas(3)
                .ComTotalParcelasPagas(1)
                .AdicionarParcela(parcela1RecuperacaoCredito)
                .AdicionarParcela(parcela2RecuperacaoCredito)
                .AdicionarParcela(parcela3RecuperacaoCredito)
                .Criar();
            profissionalSistema.RecuperacoesCredito.Add(recuperacaoCredito);
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(parcela2RecuperacaoCredito.DataVencimento, certidaoPessoaFisica.DataValidade);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Profissional_Possua_Recuperação_De_Crédito_Ativa_Em_Aberto_Com_Baixa_Manual_A_Data_De_Validade_Deve_Ser_A_Menor_Data_De_Validade_Da_Parcela_Sem_Pagamento_Com_Baixa_Manual()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var parcela1RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(1)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComValorPago(300)
                .ComDataPagamento(Today)
                .Criar();
            var parcela2RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(2)
                .ComDataVencimento(Today.AddMonths(1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComDataBaixaManual(Today)
                .ComDataValidadeBaixaManual(Today.AddDays(5))
                .ComSituacaoBaixa(ESituacaoBaixaRecuperacaoCredito.BAIXADO_MANUAL)
                .Criar();
            var parcela3RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(3)
                .ComDataVencimento(Today.AddMonths(2))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComRecuperacaoCreditoID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComPessoa(profissionalSistema)
                .ComValorDevido(900)
                .ComTotalParcelas(3)
                .ComTotalParcelasPagas(1)
                .AdicionarParcela(parcela1RecuperacaoCredito)
                .AdicionarParcela(parcela2RecuperacaoCredito)
                .AdicionarParcela(parcela3RecuperacaoCredito)
                .Criar();
            profissionalSistema.RecuperacoesCredito.Add(recuperacaoCredito);
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(parcela2RecuperacaoCredito.DataValidadeBaixaManual, certidaoPessoaFisica.DataValidade);
        }


        [Test]
        public void Ao_Emitir_Uma_Certidao_Em_Que_O_Profissional_Possua_Termo_De_Confissao_De_Divida_A_Data_De_Validade_Deve_Ser_A_Menor_Data_De_Vencimento_Da_Parcela_Sem_Pagamento()
        {
            var profissionalSistema = ProfissionalSistemaValido();

            var dataValidade = Today.AddDays(15);

            var termo = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
                .ComPessoaInteressado(profissionalSistema)
                .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                                .ComNumero(1)
                                .ComDataVencimento(Today.AddDays(-15))
                                .ComDataPagamento(Today)
                                .ComValor(1500)
                                .ComValorPago(1500)
                                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                                .Criar())


                .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                                .ComNumero(2)
                                .ComValor(1500)
                                .ComDataVencimento(dataValidade)
                                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                                .Criar())

                .Criar();


            profissionalSistema.TermosConfissaoDividaAtiva.Add(termo);
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(dataValidade, certidaoPessoaFisica.DataValidade);
        }


        [Test]
        public void Ao_Emitir_Uma_Certidao_Em_Que_O_Profissional_Possua_Termo_De_Confissao_De_Divida_E_Nao_Pagou_Nenhuma_Parcela_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValido();

            var dataValidade = Today.AddDays(15);

            var termo = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
                .ComPessoaInteressado(profissionalSistema)
                .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                                .ComNumero(1)
                                .ComDataVencimento(Today.AddDays(-15))                                
                                .ComValor(1500)                                
                                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                                .Criar())


                .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                                .ComNumero(2)
                                .ComValor(1500)
                                .ComDataVencimento(dataValidade)
                                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                                .Criar())

                .Criar();


            profissionalSistema.TermosConfissaoDividaAtiva.Add(termo);
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
         
        }


        [Test]
        public void Ao_Emitir_Uma_Certidao_Em_Que_O_Profissional_Possua_Termo_De_Confissao_De_Divida_Que_Nao_Esta_Ativo_Retornar_Sucesso()
        {
            var profissionalSistema = ProfissionalSistemaValido();

            var dataValidade = Today.AddDays(15);

            var termo = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.EM_DÍVIDA_ATIVA)
                .ComPessoaInteressado(profissionalSistema)
                .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                                .ComNumero(1)
                                .ComDataVencimento(Today.AddDays(-15))
                                .ComValor(1500)
                                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                                .Criar())


                .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                                .ComNumero(2)
                                .ComValor(1500)
                                .ComDataVencimento(dataValidade)
                                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                                .Criar())

                .Criar();


            profissionalSistema.TermosConfissaoDividaAtiva.Add(termo);
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Registro_de_Pessoa_Física)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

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
                .ComDataDeRegistroEm(Today.AddDays(-100))
                .ComTipoProfissional(ETipoProfissional.Registro)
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
            return profissionalSistema;
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("06617605292")
                .ComEmail("interessado@gmail.com")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("123456")
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarInteressado(interessado)
                .Criar();

            var parcela1 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComValor(500)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComDataVencimento(Today)
                .Criar();

            var parcela2 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(2)
                .ComValor(500)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComDataVencimento(Today.AddDays(30))
                .Criar();

            var parcela3 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(3)
                .ComValor(500)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComDataVencimento(Today.AddDays(60))
                .Criar();

            var confissao = ProcessoAIConfissaoDividaBuilder.CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(1500)
                .ComQuantidadeParcela(3)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .AdicionarParcela(parcela3)
                .Criar();

            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .AdicionarConfissaoDivida(confissao)
                .Criar();

            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComDataEnvioInstancia(Today.AddDays(-5))
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAIJulgamentoID(1)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            confissao.ProcessoAIJulgamento = processoAIJulgamento;
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            return processoAutoInfracao;
        }
        private EmpresaSistema EmpresaContratada()
        {
            return EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNome("Empresa Contratada")
                .ComCnpj("63631131000197")
                .ComPessoaID(10)
                .Criar();
        }
    }
}