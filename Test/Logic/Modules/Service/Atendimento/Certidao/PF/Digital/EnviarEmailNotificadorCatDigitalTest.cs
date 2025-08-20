namespace Test.Logic.Modules.Service.Atendimento.Certidao.PF.Digital
{
    using Commons.Util;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Atendimento.Certidao.PF;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using global::Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Services.Atendimento.Certidao.PF;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Atendimento.Certidao.PF;
    using Test.Logic.Builders.Atendimento.Processo;
    using Test.Logic.Builders.Atendimento.Solicitacao;
    using Test.Logic.Builders.Financeiro;
    using Test.Logic.Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Art;
    using static System.DateTime;
    using Commons.Util.PDF;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Services.Administracao;
    using Infra.Architecture;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Services.Cadastro;

    [TestFixture]
    internal class EnviarEmailNotificadorCatDigitalTest
    {

        private readonly ICertidaoPessoaFisicaService service;
        private readonly Mock<ICertidaoPessoaFisicaRepository> repository;
        private readonly Mock<IProcessoAutoInfracaoRepository> processoAIRepository;
        private readonly Mock<IProfissionalSistemaService> profissionalSistemaService;
        private readonly Mock<IArtRepository> artRepository;
        private readonly UsuarioLogado usuarioLogado;
        private readonly Mock<IArtSistemaLegadoRepository> artLegadoRepository;
        private readonly Mock<IAnexoService> anexoService;
        private readonly Mock<IEnviarEmail> enviarEmail;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly Mock<IMensagemPadraoService> mensagemPadraoService;



        public EnviarEmailNotificadorCatDigitalTest()
        {
            usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36 };
            repository = new Mock<ICertidaoPessoaFisicaRepository>();
            processoAIRepository = new Mock<IProcessoAutoInfracaoRepository>();
            profissionalSistemaService = new Mock<IProfissionalSistemaService>();
            artRepository = new Mock<IArtRepository>();
            artLegadoRepository = new Mock<IArtSistemaLegadoRepository>();
            anexoService = new Mock<IAnexoService>();
            enviarEmail = new Mock<IEnviarEmail>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            var processoAtendimentoRepository = new Mock<IProcessoAtendimentoRepository>();
            mensagemPadraoService = new Mock<IMensagemPadraoService>();


            configuracaoSistemaService.Setup(x => x.ObterConfiguracaoAtiva()).Returns(ConfiguracaoSistemaBuilder
                .CriarUmaNovaConfiguracao()
                .ComSituacao(ESituacao.ATIVO)
                .ComEnderecoDaAplicacao("teste.creams.org.br")
                .Criar()
            );

            var mensagemPadrao = MensagemPadraoBuilder.CriarUmaNovaMensagemPadrao()
                .ComTipoMensagemPadrao(ETipoMensagemPadrao.Email_CAT)
                .ComMensagem("Teste teste")
                .ComSituacao(ESituacao.ATIVO)
                .ComMensagemPadraoID(5)
                .ComQuantidadeDeArgumentos(2)
                .ÉHtml()
                .Criar();
            mensagemPadrao.MensagemFormatada = "<p>Teste </p> <Br> Teste";

            mensagemPadraoService.Setup(x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(mensagemPadrao);

            repository.Setup(_ => _.Atualizar(It.IsAny<CertidaoPessoaFisica>())).Returns(true);

            service = new CertidaoPessoaFisicaService(repository.Object, profissionalSistemaService.Object, processoAIRepository.Object, artRepository.Object, artLegadoRepository.Object, processoAtendimentoRepository.Object, anexoService.Object,enviarEmail.Object,configuracaoSistemaService.Object, mensagemPadraoService.Object);
        }



        [Test]
        public void Ao_Enviar_Email_E_Nao_Encontrala_Na_Base_De_Dados_Retornar_Quebra_De_Regras()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1,  usuarioLogado.UsuarioID);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Enviar_Email_E_O_Tipo_Da_Certidao_Nao_For_Acervo_Técnico_com_registro_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.TipoCertidaoPFValorID = ETipoCertidaoPF.Acervo_Técnico_sem_registro;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Enviar_Email_E_A_Mesma_Nao_Possuir_Documento_Do_Atestado_Vinculado_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.DocumentosAtestado.Clear();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Enviar_Email_E_A_Mesma_Nao_Estiver_Com_A_Situacao_Ativa_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.SituacaoValorID = ESituacaoCertidaoPessoaFisica.PENDENTE;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Enviar_Email_E_A_Mesma_Nao_Possuir_O_Pdf_Gerado_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.SumarioAnexoID = null;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Enviar_Email_E_A_Mesma_Nao_Possuir_Numero_De_Selo_Inicial_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.SeloInicial = null;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Enviar_Email_E_A_Mesma_Nao_Possuir_Numero_De_Selo_Final_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.SeloFinal = null;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Enviar_Email_E_O_Tipo_Do_Selo_Nao_For_Digital_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.TipoSeloValorID = ETipoSelo.Físico;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Enviar_Email_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Enviar_Email_A_Situacao_Da_Mesma_Deve_Continuar_Ativa()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaFisica.ATIVA, certidaoPessoaFisica.SituacaoValorID);

        }

        [Test]
        public void Ao_Enviar_Email_O_Usuario_De_Envio_Deve_Ser_O_Logado()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, certidaoPessoaFisica.UsuarioEnvioID);

        }

        [Test]
        public void Ao_Enviar_Email_A_Data_De_Envio_Deve_Ser_A_Atual()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, certidaoPessoaFisica.DataEnvio.Value.Date);

        }


        [Test]
        public void Ao_Enviar_Email_O_Campo_Email_Deve_Estar_Preenchido()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.EnviarEmailNotificadorCat(1, usuarioLogado.UsuarioID);
            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(!string.IsNullOrEmpty(certidaoPessoaFisica.Email));
        }

        private CertidaoPessoaFisica CertidaoPessoaFisicaValida()
        {
            var processo = ProcessoBuilder
                .CriarUmNovoProcesso()
                .ComProcessoID(1)
                .ComDataCadastro(DateTime.Now.AddDays(-1))
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                    .ComProcessoAdministrativoID(6)
                    .AdicionarDocumento(ProcessoAdmDocumentoBuilder
                        .CriarUmNovoProcessoAdmDocumento()
                        .ComProcessoAdmDocumentoID(6)
                        .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                        .ComTexto("<b>jttttt</b>")
                        .ComTitulo("Atestado")
                        .ComDataCadastro(DateTime.Today)
                        .Criar())
                    .Criar())
                .ComSolicitacao(SolicitacaoBuilder
                    .CriarUmaNovaSolicitacao()
                    .ComProtocolo(ProtocoloBuilder.CriarUmNovoProtocolo()
                        .ComNumeroProtocolo("123456789")
                        .ComTipo("F")
                        .Criar())
                    .ComServico(ServicoBuilder
                        .CriarUmNovoServico()
                        .ComDescricao(EServicoPF.Baixa_de_ART_com_Registro_de_Atestado.Descricao())
                        .ComServicoID(EServicoPF.Baixa_de_ART_com_Registro_de_Atestado.ToInt16())
                        .ComSituacao(ESituacao.ATIVO)
                        .Criar())
                    .ComPessoa(PessoaBuilder.CriarUmaNovaPessoa()
                        .ComSituacao(ESituacaoPessoa.ATIVO)
                        .ComNome("Zé fulano")
                        .ComCpfCnpj("25277794255")
                        .Criar()
                        )
                    .ComSolicitacaoID(1)
                    .AdicionarTitulo(TituloBuilder
                        .CriarUmTitulo()
                        .ComSituacao(ESituacaoTitulo.ATIVO)
                        .ComValor(200)
                        .ComSaldo(0)
                        .Criar())
                    .ComSituacao(ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO)
                    .Criar())
                .Criar();


            return CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComCertidaoPessoaFisicaID(1)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.ATIVA)
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_com_registro)                
                .ComProcesso(processo)
                .AdicionarDocumento(processo.ProcessoAdministrativo.Documentos.First())
                .ComProfissionalPessoaID(98)
                .ComNome("Fulano de tal")
                .ComRg("6565656566")
                .ComUfRgID(EUF.MS)
                .ComNumeroRegistro("6565")
                .ComUfRegistro(EUF.MS)
                .ComDataRegistro(Today.AddDays(-10))
                .ComRegistroNacionalProfissional("135656565")
                .ComTitulo("Engenheiro Civil")
                .ComEndereco("Rua teste, 3333 cep 6565")
                .ComInformacoesComplementares("Não pode plantar grama")                
                .ComSeloInicial(66)
                .ComSeloFinal(67)
                .ComTipoSeloValorID(ETipoSelo.Digital)
                .ComSumarioAnexoID(99)
                .ComProfissionalSistema(ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                    .ComNumeroDeRegistro("6565")
                    .ComUfRegistro(EUF.MS)
                    .AdicionarPessoaFisica(PessoaFisicaBuilder.CriarUmaNovaPessoaFisica()
                        .ComRg("6565656566")
                        .ComPessoa(PessoaBuilder.CriarUmaNovaPessoa()
                            .ComSituacao(ESituacaoPessoa.ATIVO)
                            .ComNome("Zé fulano")
                            .ComCpfCnpj("25277794255")
                            .Criar())
                        .Criar())
                    .Criar())
                .AdicionarCat(CertidaoAcervoTecnicoBuilder
                    .CriarUmaNovaCertidaoAcervoTecnico()
                    .ComArtID(58)
                    .ComTipo("D")
                    .ComDataRegistro(Today.AddMonths(-20))
                    .ComDataBaixa(Today.AddMonths(-10))
                    .ComFormaRegistro("Inicial")
                    .ComParticipacaoTecnica("Teste teste teste")
                    .ComEmpresaContratadaID(6)
                    .ComNomeEmpresaContratada("Empresa teste")
                    .ComCnpjEmpresaContratada("04928613000144")
                    .ComNumero("1355555")
                    .ComDataCelebracaoContratoObraServico(Today.AddMonths(-21))
                    .ComFinalidadeObraServico("Finalidade teste")
                    .ComNomeProprietarioObraServico("Proprietario teste")
                    .ComCpfCnpjProprietarioObraServico("51420492926")
                    .ComObservacao("Observação")
                    .ComInformacoesComplementares("info comp teste")
                    .ComOrigemArtValorID(EOrigemArt.eCrea)
                    .ComEnderecoObra("Endereço")
                    .ComBairroObra("Bairro")
                    .ComCidadeObra("Cidade")
                    .ComCepObra("790000")
                    .ComUFObra("MS")
                    .AdicionarContratante(CertidaoAcervoTecnicoContratanteBuilder
                        .CriarUmaNovaCertidaoAcervoTecnicoContratante()
                        .ComCpfCnpjContratante("51420492926")
                        .ComNomeContratante("Contratante")
                        .ComDataInicio(Today.AddDays(-9))
                        .ComNumeroContrato("123456")
                        .ComCustoObraValorContrato(5000.00m)
                        .ComPrevisaoTermino(Today)
                        .ComTipoContratante("Tipo Contratante")
                        .AdicionarAtividade(CertidaoAcervoTecnicoContratanteAtividadeBuilder
                            .CriarUmaNovaCertidaoAcervoTecnicoContratanteAtividade()
                            .ComDescricaoAtividadeArt("teste")
                            .ComDescricaoGrupoArt("grupo")
                            .ComDescricaoGrupoArtPai("grupo pai")
                            .ComDescricaoTipoObraServicoArt("tipo obra")
                            .ComNumero(5)
                            .ComDescricaoTipoObraServicoArtComplementar("complemento")
                            .ComDescricaoNivelAtividadeArt("Nivel")
                            .ComQuantidade(100)
                            .Criar())
                        .Criar())
                    .Criar())
                .AdicionarTitulo(TituloCertidaoPessoaFisicaBuilder
                    .CriarUmNovoTituloCertidaoPessoa()
                    .ComAtribuicao("Teste")
                    .ComDataColacaoFormacao(Today.AddYears(-5))
                    .ComInstituicaoCampus("Instituição")
                    .ComTipoTitulo("Definitivo")
                    .ComTipoTitulo("civil")
                    .ComRestricao("Plantar grama")
                    .Criar())
                .Criar();
        }

    }
}
