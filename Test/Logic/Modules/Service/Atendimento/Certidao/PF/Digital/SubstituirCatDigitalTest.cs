namespace Test.Logic.Modules.Service.Atendimento.Certidao.PF.Digital
{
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
    internal class SubstituirCatDigitalTest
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



        public SubstituirCatDigitalTest()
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

            repository.Setup(_ => _.Atualizar(It.IsAny<CertidaoPessoaFisica>())).Returns(true);

            service = new CertidaoPessoaFisicaService(repository.Object, profissionalSistemaService.Object, processoAIRepository.Object, artRepository.Object, artLegadoRepository.Object, processoAtendimentoRepository.Object, anexoService.Object,enviarEmail.Object,configuracaoSistemaService.Object, mensagemPadraoService.Object);
        }



        [Test]
        public void Ao_Substituir_A_Cat_Digital_E_Nao_Encontrala_Na_Base_De_Dados_Retornar_Quebra_De_Regras()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var certidaoPessoaFisica = service.SubstituirCatDigital(1,  usuarioLogado);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Substituir_A_Cat_Digital_E_O_Tipo_Da_Certidao_Nao_For_Acervo_Técnico_com_registro_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.TipoCertidaoPFValorID = ETipoCertidaoPF.Acervo_Técnico_sem_registro;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Substituir_A_Cat_Digital_E_A_Mesma_Nao_Possuir_Documento_Do_Atestado_Vinculado_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.DocumentosAtestado.Clear();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Substituir_A_Cat_Digital_E_A_Mesma_Nao_Estiver_Com_A_Situacao_Ativa_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.SituacaoValorID = ESituacaoCertidaoPessoaFisica.PENDENTE;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Substituir_A_Da_Cat_Digital_E_A_Mesma_Nao_Possuir_O_Pdf_Gerado_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.SumarioAnexoID = null;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Substituir_A_Da_Cat_Digital_E_A_Mesma_Nao_Possuir_Numero_De_Selo_Inicial_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.SeloInicial = null;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Substituir_A_Cat_Digital_E_A_Mesma_Nao_Possuir_Numero_De_Selo_Final_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.SeloFinal = null;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Substituir_A_Cat_Digital_E_O_Tipo_Do_Selo_Nao_For_Digital_Retornar_Quebra_De_Regras()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();
            certidaoBD.TipoSeloValorID = ETipoSelo.Físico;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Substituir_A_Cat_Digital_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Substituir_A_Cat_Digital_A_Situacao_Da_Mesma_Deve_Ser_Substituida()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaFisica.SUBSTITUÍDA, certidaoPessoaFisica.SituacaoValorID);

        }

        [Test]
        public void Ao_Substituir_A_Cat_Digital_O_Usuario_De_Atualizacao_Deve_Ser_O_Logado()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, certidaoPessoaFisica.UsuarioAtualizacaoID);

        }

        [Test]
        public void Ao_Substituir_A_Cat_Digital_A_Data_De_Atualizacao_Deve_Ser_A_Atual()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, certidaoPessoaFisica.DataAtualizacao.Value.Date);

        }


        [Test]
        public void Ao_Substituir_A_Cat_Digital_Uma_Certidao_Pendente_Deve_Estar_Vinculada_A_Substituta()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);
            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaFisica.PENDENTE, certidaoPessoaFisica.CertidoesSubstitutas.Last().SituacaoValorID);
        }


        [Test]
        public void Ao_Substituir_A_Cat_Digital_A_Substituta_Deve_Ser_Um_Clone_Da_Atual()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);

            var substituta = certidaoPessoaFisica.CertidoesSubstitutas.Last();

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(certidaoPessoaFisica.TipoCertidaoPFValorID, substituta.TipoCertidaoPFValorID);
            Assert.AreEqual(certidaoPessoaFisica.ProfissionalPessoaID, substituta.ProfissionalPessoaID);
            Assert.AreEqual(certidaoPessoaFisica.Nome, substituta.Nome);
            Assert.AreEqual(certidaoPessoaFisica.RegistroNacionalProfissional, substituta.RegistroNacionalProfissional);
            Assert.AreEqual(certidaoPessoaFisica.RG, substituta.RG);
            Assert.AreEqual(certidaoPessoaFisica.DataRegistro, substituta.DataRegistro);
            Assert.AreEqual(certidaoPessoaFisica.NumeroRegistro, substituta.NumeroRegistro);
            Assert.AreEqual(certidaoPessoaFisica.NumeroVisto, substituta.NumeroVisto);
            Assert.AreEqual(certidaoPessoaFisica.Endereco, substituta.Endereco);
            Assert.AreEqual(certidaoPessoaFisica.Titulo, substituta.Titulo);
            Assert.AreEqual(certidaoPessoaFisica.Endereco, substituta.Endereco);
            Assert.AreEqual(certidaoPessoaFisica.InformacoesComplementares, substituta.InformacoesComplementares);
            Assert.AreEqual(certidaoPessoaFisica.Cats.Count, substituta.Cats.Count);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().DataRegistro, substituta.Cats.First().DataRegistro);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().ArtID, substituta.Cats.First().ArtID);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Tipo, substituta.Cats.First().Tipo);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().DataBaixa, substituta.Cats.First().DataBaixa);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().DataCelebracaoContratoObraServico, substituta.Cats.First().DataCelebracaoContratoObraServico);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().FormaRegistro, substituta.Cats.First().FormaRegistro);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().ParticipacaoTecnica, substituta.Cats.First().ParticipacaoTecnica);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().EmpresaContratadaID, substituta.Cats.First().EmpresaContratadaID);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().NomeEmpresaContratada, substituta.Cats.First().NomeEmpresaContratada);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().CnpjEmpresaContratada, substituta.Cats.First().CnpjEmpresaContratada);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Numero, substituta.Cats.First().Numero);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().FinalidadeObraServico, substituta.Cats.First().FinalidadeObraServico);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().CpfCnpjProprietarioObraServico, substituta.Cats.First().CpfCnpjProprietarioObraServico);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().NomeProprietarioObraServico, substituta.Cats.First().NomeProprietarioObraServico);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().InformacoesComplementares, substituta.Cats.First().InformacoesComplementares);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().OrigemArtValorID, substituta.Cats.First().OrigemArtValorID);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Observacao, substituta.Cats.First().Observacao);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().EnderecoObra, substituta.Cats.First().EnderecoObra);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().BairroObra, substituta.Cats.First().BairroObra);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().CidadeObra, substituta.Cats.First().CidadeObra);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().CepObra, substituta.Cats.First().CepObra);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().UFObra, substituta.Cats.First().UFObra);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().CpfCnpjContratante, substituta.Cats.First().Contratantes.First().CpfCnpjContratante);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().NomeContratante, substituta.Cats.First().Contratantes.First().NomeContratante);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().DataInicio, substituta.Cats.First().Contratantes.First().DataInicio); 
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().NumeroContrato, substituta.Cats.First().Contratantes.First().NumeroContrato);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().CustoObraValorContrato, substituta.Cats.First().Contratantes.First().CustoObraValorContrato);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().PrevisaoTermino, substituta.Cats.First().Contratantes.First().PrevisaoTermino);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().TipoContratante, substituta.Cats.First().Contratantes.First().TipoContratante);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().Atividades.First().DescricaoAtividadeArt, substituta.Cats.First().Contratantes.First().Atividades.First().DescricaoAtividadeArt);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().Atividades.First().DescricaoGrupoArt, substituta.Cats.First().Contratantes.First().Atividades.First().DescricaoGrupoArt);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().Atividades.First().DescricaoNivelAtividadeArt, substituta.Cats.First().Contratantes.First().Atividades.First().DescricaoNivelAtividadeArt);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().Atividades.First().DescricaoGrupoArtPai, substituta.Cats.First().Contratantes.First().Atividades.First().DescricaoGrupoArtPai);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().Atividades.First().DescricaoTipoObraServicoArt, substituta.Cats.First().Contratantes.First().Atividades.First().DescricaoTipoObraServicoArt);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().Atividades.First().Numero, substituta.Cats.First().Contratantes.First().Atividades.First().Numero);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().Atividades.First().DescricaoTipoObraServicoArtComplementar, substituta.Cats.First().Contratantes.First().Atividades.First().DescricaoTipoObraServicoArtComplementar);
            Assert.AreEqual(certidaoPessoaFisica.Cats.First().Contratantes.First().Atividades.First().Quantidade, substituta.Cats.First().Contratantes.First().Atividades.First().Quantidade);
            Assert.AreEqual(certidaoPessoaFisica.Titulos.Count, substituta.Titulos.Count);
            Assert.AreEqual(certidaoPessoaFisica.Titulos.First().Atribuicao, substituta.Titulos.First().Atribuicao);
            Assert.AreEqual(certidaoPessoaFisica.Titulos.First().DataColacaoFormacao, substituta.Titulos.First().DataColacaoFormacao);
            Assert.AreEqual(certidaoPessoaFisica.Titulos.First().InstituicaoCampus, substituta.Titulos.First().InstituicaoCampus);
            Assert.AreEqual(certidaoPessoaFisica.Titulos.First().Titulo, substituta.Titulos.First().Titulo);
            Assert.AreEqual(certidaoPessoaFisica.Titulos.First().TipoTitulo, substituta.Titulos.First().TipoTitulo);
            Assert.AreEqual(certidaoPessoaFisica.Titulos.First().Restricao, substituta.Titulos.First().Restricao);
            Assert.AreEqual(certidaoPessoaFisica.Titulos.First().DataFim, substituta.Titulos.First().DataFim);

        }



        [Test]
        public void Ao_Substituir_A_Cat_Digital_A_Substituta_Nao_Deve_Possuir_Numero_De_Selo()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);

            var substituta = certidaoPessoaFisica.CertidoesSubstitutas.Last();

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(null,substituta.SeloInicial);
            Assert.AreEqual(null, substituta.SeloFinal);
            Assert.AreEqual(null, substituta.TipoSeloValorID);
        }

        [Test]
        public void Ao_Substituir_A_Cat_Digital_A_Substituta_A_Data_De_Cadastro_Deve_Ser_Igual_A_Hoje()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);

            var substituta = certidaoPessoaFisica.CertidoesSubstitutas.Last();

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, substituta.DataCadastro.Date);
         
        }

        [Test]
        public void Ao_Substituir_A_Cat_Digital_A_Substituta_O_Usuario_De_Cadastro_Deve_Ser_Igual_Ao_Logado()
        {
            var certidaoBD = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoBD);

            var certidaoPessoaFisica = service.SubstituirCatDigital(1, usuarioLogado);

            var substituta = certidaoPessoaFisica.CertidoesSubstitutas.Last();

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, substituta.UsuarioCadastroID);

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
