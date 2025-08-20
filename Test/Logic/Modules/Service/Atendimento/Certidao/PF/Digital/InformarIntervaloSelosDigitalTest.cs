namespace Test.Logic.Modules.Service.Atendimento.Certidao.PF.Digital
{

    using System;
    using System.Linq;
    using Test.Logic.Builders.Cadastro.Arquivo;
    using Test.Logic.Builders.Cadastro.Arquivo.Documento;
    using NUnit.Framework;
    using System.Collections.Generic;
    using Commons.Util.PDF;
    using Commons.Util.ConstantTypes;
    using Test.Logic.Builders.Atendimento.Certidao.PF;
    using Test.Logic.Builders.Atendimento.Processo;
    using Test.Logic.Builders.Atendimento.Solicitacao;
    using Test.Logic.Builders.Financeiro;
    using Test.Logic.Builders.Processo.Administrativo;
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
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Services.Atendimento.Certidao.PF;
    using Moq;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Services.Cadastro;

    public class InformarIntervaloSelosDigitalTest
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

        public InformarIntervaloSelosDigitalTest()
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
        public void Ao_Informar_Intervalo_De_Selos_Digital_E_Nao_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            var certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1,new List<int>(), usuarioLogado);
            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Intervalo_De_Selos_Digital_E_A_Situação_Da_Certidão_Não_Seja_Pendente_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            certidaoPessoaFisica.SituacaoValorID = ESituacaoCertidaoPessoaFisica.CANCELADA;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1, new List<int>(), usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Intervalo_De_Selos_Digital_Em_Que_O_Tipo_Da_Certidão_Não_Seja_Acervo_Técnico_com_registro_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            certidaoPessoaFisica.TipoCertidaoPFValorID = ETipoCertidaoPF.Acervo_Técnico_sem_registro;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1, new List<int>(), usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Informar_Intervalo_De_Selos_Digital_E_O_Processo_Nao_Possuir_Processo_Adm_Gerado_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            certidaoPessoaFisica.Processo.ProcessoAdministrativo = null;
            certidaoPessoaFisica.Processo.ProcessoAdministrativoID = null;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1, new List<int>(), usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Informar_Intervalo_De_Selos_Digital_E_Nao_Informar_O_Relatorio_Da_Certidao_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1, new List<int>(), usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Informar_Intervalo_De_Selos_Digital_E_Nao_Informar_O_Documento_Do_Que_Compoe_O_Atestado_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1, new List<int>(), usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Intervalo_De_Selos_Digital_E_O_Documento_Do_Que_Compoe_O_Atestado_Nao_Estiver_Ativo_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().SituacaoValorID =
                ESituacaoProcessoAdmDocumento.EXCLUÍDO;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1, new List<int> {6}, usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Intervalo_De_Selos_Digital_E_O_Documento_Do_Que_Compoe_O_Atestado_Nao_Permitir_Gerar_Pdf_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().Texto = null;
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().SumarioAnexoID = 66;
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().Documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .Automatico()
                .Criar();
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().SumarioAnexo = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSituacao(ESituacaoSumarioAnexo.ATIVO)
                .ComNomeArquivo("Teste.xls")
                .Criar();
                

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1, new List<int> { 6 }, usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Informar_Intervalo_De_Selos_Digital_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();

            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().Texto = null;
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().SumarioAnexoID = 66;
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().Documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .Automatico()
                .Criar();
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().SumarioAnexo = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSituacao(ESituacaoSumarioAnexo.ATIVO)
                .ComNomeArquivo("Teste.pdf")
                .Criar();


            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            anexoService.Setup(x => x.ObterPorArquivoID(It.IsAny<Guid>())).Returns(AnexoBuilder.CriarUmNovoAnexo().ComNomeArquivo("Teste.pdf").ComArquivo(Arquivo()).Criar());

            certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1, new List<int> { 6 }, usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Intervalo_De_Selos_Digital_A_Sertidao_Deve_Ter_Documento_Do_Atestado_Vinclulado()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();

            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().Texto = null;
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().SumarioAnexoID = 66;
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().Documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .Automatico()
                .Criar();
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().SumarioAnexo = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSituacao(ESituacaoSumarioAnexo.ATIVO)
                .ComNomeArquivo("Teste.pdf")
                .Criar();


            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            anexoService.Setup(x => x.ObterPorArquivoID(It.IsAny<Guid>())).Returns(AnexoBuilder.CriarUmNovoAnexo().ComNomeArquivo("Teste.pdf").ComArquivo(Arquivo()).Criar());

            certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1, new List<int> { 6 }, usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.DocumentosAtestado.Any());
        }

        [Test]
        public void Ao_Informar_Intervalo_De_Selos_Digital_O_Numero_De_Selo_Deve_Ser_Maior_Que_Zero()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();

            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().Texto = null;
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().SumarioAnexoID = 66;
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().Documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .Automatico()
                .Criar();
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().SumarioAnexo = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSituacao(ESituacaoSumarioAnexo.ATIVO)
                .ComNomeArquivo("Teste.pdf")
                .Criar();


            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            
            anexoService.Setup(x => x.ObterPorArquivoID(It.IsAny<Guid>())).Returns(AnexoBuilder.CriarUmNovoAnexo().ComNomeArquivo("Teste.pdf").ComArquivo(Arquivo()).Criar());

            certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1, new List<int> { 6 }, usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.SeloInicial.HasValue && certidaoPessoaFisica.SeloInicial > 0);
        }

        [Test]
        public void Ao_Informar_Intervalo_De_Selos_Digital_O_Tipo_De_Selo_Deve_Digital()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();

            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().Texto = null;
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().SumarioAnexoID = 66;
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().Documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .Automatico()
                .Criar();
            certidaoPessoaFisica.Processo.ProcessoAdministrativo.Documentos.First().SumarioAnexo = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSituacao(ESituacaoSumarioAnexo.ATIVO)
                .ComNomeArquivo("Teste.pdf")
                .Criar();


            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            anexoService.Setup(x => x.ObterPorArquivoID(It.IsAny<Guid>())).Returns(AnexoBuilder.CriarUmNovoAnexo().ComNomeArquivo("Teste.pdf").ComArquivo(Arquivo()).Criar());

            certidaoPessoaFisica = service.InformarIntervaloSelosDigital(1, new List<int> { 6 }, usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoSelo.Digital, certidaoPessoaFisica.TipoSeloValorID);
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
                .ComSituacao(ESituacaoCertidaoPessoaFisica.PENDENTE)
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_com_registro)
                .ComProcesso(processo)
                .Criar();
        }


        private byte[] Arquivo()
        {
            return Convert.FromBase64String("JVBERi0xLjcKJeLjz9MKNSAwIG9iago8PC9GaWx0ZXIvRmxhdGVEZWNvZGUvTGVuZ3RoIDQ2Nz4+c3RyZWFtCnichVJBbtswELzrFXvowQZcxSIl0epNdWTDhZOgtoCihS+MtEnZyqRN0kaek68VPQT9RcgoKpIaUU9akcPZ2dnZBx/L4GwWQUSgvAloCmxCQxZDWQeDXA3LH0FRBp+D/SkuYWHW4tZolYaZkFxWKLQChKmS9te1aP4lIC8IKAmjluC+DzZOQ9rCHKkRNWouawUc8A6rw8NvBbUyYFAfxYMrdti4q+1Oo+EwWxUFfMm/QllML6+WV/NFDsvyPB+BVLA/IFTKSdYSvYAB9MhIMxImrQyuum5QIyyF/Om/C2k9kXVqYLoq8vcX69HJXJ1/JEnDjL0itWjsid+dADJx+Fci7jlcKss3A7MZOutNxRuQIURplsFmsKi9jFpVhy1Kqz5ATBMW0c3QD/7/Wdmki8CRN261brzVO4iTZMSYY98fuNWq8szG7boS0lkpLW/rSoFGLvyNQft87ivwL/hROcVhX/eEdMGa8u1OwdwvHM+cn0C9lBs8on7KmfshY0J72Qh7M2X0BWwcdSnLjXFJ9vaJW2F54x3Eng4JS7qlfFIujbms9R/4xm8VrNW1FvL7m2v1r+Os83rupnKt/ObOy0XfGzfys0MX3IZA4+wv+hFMUAaSCmVuZHN0cmVhbQplbmRvYmoKNCAwIG9iago8PC9Db250ZW50cyA1IDAgUi9NZWRpYUJveFswIDAgNTk1IDg0Ml0vUGFyZW50IDIgMCBSL1Jlc291cmNlczw8L0ZvbnQ8PC9GMSA2IDAgUi9GMiA3IDAgUi9GMyA4IDAgUj4+Pj4vVHJpbUJveFswIDAgNTk1IDg0Ml0vVHlwZS9QYWdlPj4KZW5kb2JqCjEgMCBvYmoKPDwvUGFnZXMgMiAwIFIvVHlwZS9DYXRhbG9nPj4KZW5kb2JqCjMgMCBvYmoKPDwvQ3JlYXRpb25EYXRlKEQ6MjAyMzAyMDMxNTE0MjUtMDQnMDAnKS9Nb2REYXRlKEQ6MjAyMzAyMDMxNTE0MjUtMDQnMDAnKS9Qcm9kdWNlcihpVGV4dK4gNy4xLjE2IKkyMDAwLTIwMjEgaVRleHQgR3JvdXAgTlYgXChBR1BMLXZlcnNpb25cKSk+PgplbmRvYmoKNiAwIG9iago8PC9CYXNlRm9udC9UaW1lcy1Cb2xkL0VuY29kaW5nL1dpbkFuc2lFbmNvZGluZy9TdWJ0eXBlL1R5cGUxL1R5cGUvRm9udD4+CmVuZG9iago3IDAgb2JqCjw8L0Jhc2VGb250L1RpbWVzLVJvbWFuL0VuY29kaW5nL1dpbkFuc2lFbmNvZGluZy9TdWJ0eXBlL1R5cGUxL1R5cGUvRm9udD4+CmVuZG9iago4IDAgb2JqCjw8L0Jhc2VGb250L1RpbWVzLUl0YWxpYy9FbmNvZGluZy9XaW5BbnNpRW5jb2RpbmcvU3VidHlwZS9UeXBlMS9UeXBlL0ZvbnQ+PgplbmRvYmoKMiAwIG9iago8PC9Db3VudCAxL0tpZHNbNCAwIFJdL1R5cGUvUGFnZXM+PgplbmRvYmoKeHJlZgowIDkKMDAwMDAwMDAwMCA2NTUzNSBmIAowMDAwMDAwNzAwIDAwMDAwIG4gCjAwMDAwMDExNzMgMDAwMDAgbiAKMDAwMDAwMDc0NSAwMDAwMCBuIAowMDAwMDAwNTQ5IDAwMDAwIG4gCjAwMDAwMDAwMTUgMDAwMDAgbiAKMDAwMDAwMDkwMyAwMDAwMCBuIAowMDAwMDAwOTkyIDAwMDAwIG4gCjAwMDAwMDEwODIgMDAwMDAgbiAKdHJhaWxlcgo8PC9JRCBbPDJlYTc2NzdjOTg3ZWY3OTVkYjJlYWI5YmYxNzIwNjY5PjwyZWE3Njc3Yzk4N2VmNzk1ZGIyZWFiOWJmMTcyMDY2OT5dL0luZm8gMyAwIFIvUm9vdCAxIDAgUi9TaXplIDk+PgolaVRleHQtNy4xLjE2IGZvciAuTkVUCnN0YXJ0eHJlZgoxMjI0CiUlRU9GCgoxMSAwIG9iago8PC9GVC9TaWcvVChTaWduYXR1cmUxKS9WIDkgMCBSL0YgMTMyL1R5cGUvQW5ub3QvU3VidHlwZS9XaWRnZXQvUmVjdFswIDAgMCAwXS9BUDw8L04gMTAgMCBSPj4vUCA0IDAgUi9EUjw8Pj4+PgplbmRvYmoKOSAwIG9iago8PC9UeXBlL1NpZy9GaWx0ZXIvQWRvYmUuUFBLTGl0ZS9TdWJGaWx0ZXIvYWRiZS5wa2NzNy5kZXRhY2hlZC9SZWFzb24oKS9Mb2NhdGlvbigpL1Byb3BfQnVpbGQ8PC9BcHA8PC9OYW1lKGlUZXh0U2hhcnCSIDUuNS4xMyCpMjAwMC0yMDE4IGlUZXh0IEdyb3VwIE5WIFwoQUdQTC12ZXJzaW9uXCkpPj4+Pi9Db250YWN0SW5mbygpL00oRDoyMDIzMDIwMzE1MTQyMy0wNCcwMCcpL0J5dGVSYW5nZSBbMCAyMDI0IDE4NDEwIDEyNjQgXSAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIC9Db250ZW50cyA8MzA4MjBhMDcwNjA5MmE4NjQ4ODZmNzBkMDEwNzAyYTA4MjA5ZjgzMDgyMDlmNDAyMDEwMTMxMGIzMDA5MDYwNTJiMGUwMzAyMWEwNTAwMzAwYjA2MDkyYTg2NDg4NmY3MGQwMTA3MDFhMDgyMDdkYTMwODIwN2Q2MzA4MjA1YmVhMDAzMDIwMTAyMDIxMDY3ODA1ODA5NzE4NzkxODg3YzM1YTllOTdkYzYxMTZhMzAwZDA2MDkyYTg2NDg4NmY3MGQwMTAxMGIwNTAwMzA3ODMxMGIzMDA5MDYwMzU1MDQwNjEzMDI0MjUyMzExMzMwMTEwNjAzNTUwNDBhMTMwYTQ5NDM1MDJkNDI3MjYxNzM2OTZjMzEzNjMwMzQwNjAzNTUwNDBiMTMyZDUzNjU2MzcyNjU3NDYxNzI2OTYxMjA2NDYxMjA1MjY1NjM2NTY5NzQ2MTIwNDY2NTY0NjU3MjYxNmMyMDY0NmYyMDQyNzI2MTczNjk2YzIwMmQyMDUyNDY0MjMxMWMzMDFhMDYwMzU1MDQwMzEzMTM0MTQzMjA0MzY1NzI3NDY5NzM2OTY3NmUyMDUyNDY0MjIwNDczNTMwMWUxNzBkMzIzMjMwMzkzMTMzMzEzODMyMzYzNDM5NWExNzBkMzIzNTMwMzkzMTMyMzEzODMyMzYzNDM5NWEzMDgxZTQzMTBiMzAwOTA2MDM1NTA0MDYxMzAyNDI1MjMxMTMzMDExMDYwMzU1MDQwYTBjMGE0OTQzNTAyZDQyNzI2MTczNjk2YzMxMTMzMDExMDYwMzU1MDQwYjBjMGE1MDcyNjU3MzY1NmU2MzY5NjE2YzMxMTczMDE1MDYwMzU1MDQwYjBjMGUzMTM1MzQzNjMxMzYzNzM2MzAzMDMwMzEzNTMwMzEzNjMwMzQwNjAzNTUwNDBiMGMyZDUzNjU2MzcyNjU3NDYxNzI2OTYxMjA2NDYxMjA1MjY1NjM2NTY5NzQ2MTIwNDY2NTY0NjU3MjYxNmMyMDY0NmYyMDQyNzI2MTczNjk2YzIwMmQyMDUyNDY0MjMxMTUzMDEzMDYwMzU1MDQwYjBjMGM1MjQ2NDIyMDY1MmQ0MzUwNDYyMDQxMzMzMTE0MzAxMjA2MDM1NTA0MGIwYzBiMjg2NTZkMjA2MjcyNjE2ZTYzNmYyOTMxMmQzMDJiMDYwMzU1MDQwMzBjMjQ0YTRmNDE0ZjIwNDE0ZTQ0NTI0NTIwNWE0MTQ3NGYyMDUzNGY0MjUyNDk0ZTQ4NGYzYTM5MzczNTMyMzYzMTMxMzgzMTM4MzczMDgyMDEyMjMwMGQwNjA5MmE4NjQ4ODZmNzBkMDEwMTAxMDUwMDAzODIwMTBmMDAzMDgyMDEwYTAyODIwMTAxMDBjM2NkMmU0MzgzM2JhMTM1ZDNkMGIyMmNkZjRmYTNiYTFiMzE2ODZlYmI1YWRmMTQzNTYzZjYzM2IwMTQxZDRjYjcyYTA0NTcxNDMzMzE2OGZlYWQ3YjA0MzNiNDE5Y2UxODc0YmIwNTY3NTZjNzY4OWM3ZTJmMmI2NGI4MDI5MDNiMDkwMzE0YjMxYmRjNWM4Yzc4YmMzNWQ5MjUzZmY1YTUwMDE3YTY0MTA2NDBjMmRkN2E3ZGRmMWE5ZGJhN2Q1OTdkMmU2NmE3NWMwZWU3MWE0YTQ4M2VhYTMyY2ZhODNjNDg5N2FkOTNlMzllZmVmM2YyOWE1NjIyOWU2YmJhNDJkNTYyOWM2Y2JkMGE4ZDg0ZmIzZjZmYTIxMTUwZWEwYjM1NWUyOTA0MTAyOTZiNTYwM2Y0ZTY1YTEwODVhYzIwNzZkMGM0Y2M1NGJhOGEzZmI0MWIyY2I0Y2FiZjRjZWQ2Y2UwMzZkYmNhZmMyYjQ2MDY5NDAzZGJiMTc4NWNjNTkzNTRiY2M1MWEyMWY1NWY4ODhmNTlhNmFlYzk0ZmY5NzI4YTJlYWQ3NjYzMmE3ZjhiMmRjZDhkNDJkODFhYmE1NTgzYTgyMGRiMTU2ZjYxNTZlNjQ3YjRhZDhmMWQ4NDFkNGFiNTQzM2U0OGE2MzQ1MWUxZDdkZDY4YTg4ZDAyMDMwMTAwMDFhMzgyMDJlZDMwODIwMmU5MzA4MTljMDYwMzU1MWQxMTA0ODE5NDMwODE5MWEwM2QwNjA1NjA0YzAxMDMwMWEwMzQwNDMyMzEzMjMwMzczMTM5MzgzMzM5MzczNTMyMzYzMTMxMzgzMTM4MzczMDMwMzAzMDMwMzAzMDMwMzAzMDMwMzAzMDMwMzAzMDMwMzAzMDMxMzEzMzM1MzQzMTM2NTM1MzUwNGQ1M2EwMTcwNjA1NjA0YzAxMDMwNmEwMGUwNDBjMzAzMDMwMzAzMDMwMzAzMDMwMzAzMDMwYTAxZTA2MDU2MDRjMDEwMzA1YTAxNTA0MTMzMDMwMzAzMDMwMzAzMDMwMzAzMDMwMzAzMDMwMzAzMDMwMzAzMDgxMTc2YTZmNjE2ZjJlN2E2MTY3NmY0MDYzNzI2NTYxNmQ3MzJlNmY3MjY3MmU2MjcyMzAwOTA2MDM1NTFkMTMwNDAyMzAwMDMwMWYwNjAzNTUxZDIzMDQxODMwMTY4MDE0NTM3ZDdmOWRiZWQxNjFkMDIwYmFkYTlmZTM4OWE3MTM3MzU4Y2Q0MjMwN2YwNjAzNTUxZDIwMDQ3ODMwNzYzMDc0MDYwNjYwNGMwMTAyMDMwNjMwNmEzMDY4MDYwODJiMDYwMTA1MDUwNzAyMDExNjVjNjg3NDc0NzAzYTJmMmY2OTYzNzAyZDYyNzI2MTczNjk2YzJlNjM2NTcyNzQ2OTczNjk2NzZlMmU2MzZmNmQyZTYyNzIyZjcyNjU3MDZmNzM2OTc0NmY3MjY5NmYyZjY0NzA2MzJmNDE0MzVmNDM2NTcyNzQ2OTczNjk2NzZlNWY1MjQ2NDIyZjQ0NTA0MzVmNDE0MzVmNDM2NTcyNzQ2OTczNjk2NzZlNWY1MjQ2NDIyZTcwNjQ2NjMwODFiYzA2MDM1NTFkMWYwNDgxYjQzMDgxYjEzMDU3YTA1NWEwNTM4NjUxNjg3NDc0NzAzYTJmMmY2OTYzNzAyZDYyNzI2MTczNjk2YzJlNjM2NTcyNzQ2OTczNjk2NzZlMmU2MzZmNmQyZTYyNzIyZjcyNjU3MDZmNzM2OTc0NmY3MjY5NmYyZjZjNjM3MjJmNDE0MzQzNjU3Mjc0Njk3MzY5Njc2ZTUyNDY0MjQ3MzUyZjRjNjE3NDY1NzM3NDQzNTI0YzJlNjM3MjZjMzA1NmEwNTRhMDUyODY1MDY4NzQ3NDcwM2EyZjJmNjk2MzcwMmQ2MjcyNjE3MzY5NmMyZTZmNzU3NDcyNjE2YzYzNzIyZTYzNmY2ZDJlNjI3MjJmNzI2NTcwNmY3MzY5NzQ2ZjcyNjk2ZjJmNmM2MzcyMmY0MTQzNDM2NTcyNzQ2OTczNjk2NzZlNTI0NjQyNDczNTJmNGM2MTc0NjU3Mzc0NDM1MjRjMmU2MzcyNmMzMDBlMDYwMzU1MWQwZjAxMDFmZjA0MDQwMzAyMDVlMDMwMWQwNjAzNTUxZDI1MDQxNjMwMTQwNjA4MmIwNjAxMDUwNTA3MDMwMjA2MDgyYjA2MDEwNTA1MDcwMzA0MzA4MWFjMDYwODJiMDYwMTA1MDUwNzAxMDEwNDgxOWYzMDgxOWMzMDVmMDYwODJiMDYwMTA1MDUwNzMwMDI4NjUzNjg3NDc0NzAzYTJmMmY2OTYzNzAyZDYyNzI2MTczNjk2YzJlNjM2NTcyNzQ2OTczNjk2NzZlMmU2MzZmNmQyZTYyNzIyZjcyNjU3MDZmNzM2OTc0NmY3MjY5NmYyZjYzNjU3Mjc0Njk2NjY5NjM2MTY0NmY3MzJmNDE0MzVmNDM2NTcyNzQ2OTczNjk2NzZlNWY1MjQ2NDI1ZjQ3MzUyZTcwMzc2MzMwMzkwNjA4MmIwNjAxMDUwNTA3MzAwMTg2MmQ2ODc0NzQ3MDNhMmYyZjZmNjM3MzcwMmQ2MTYzMmQ2MzY1NzI3NDY5NzM2OTY3NmUyZDcyNjY2MjJlNjM2NTcyNzQ2OTczNjk2NzZlMmU2MzZmNmQyZTYyNzIzMDBkMDYwOTJhODY0ODg2ZjcwZDAxMDEwYjA1MDAwMzgyMDIwMTAwMDc4NGNhMmYwMmQwYWE1OGYzMTVmMDE3MWQyYTc2NjlmMmVhYjc3YjYyZjVmNjViMDUxOGVhMzZjNTRmYjE4YjhkMTExY2Y1YzdkNzg3NTZkYWVjYmEyY2NiNDI0MjhjZTI0NGZkODA5NzFhZTcxNmQwYzM0ZmY0OTBmZGVjZTA0NWU5MGYyNzY1YmQ5YmFlYWNkYjg4NGNiNWVkNDJmZjFhNjQxYzExNTc2ZWJmNTdiMmM2ZTUxNzRhY2NiMWQ1YjIxYjg5YWJlYTFjM2UwYjA5NThhNmE5MWMzNDhmOTQxODFkYmMyOWQ3ODdlNjA1ZGMwZmEwNDQwYjkxYTUyZDk1ZmQ0Zjk5ZTMwYzc1Yjg0NzIxYmI2MTYxMjQ2MjRiZjNmYmNiZTIzMGUzYTYzN2I3Njc2ZDFmOWY1N2FjMWQ0YTUzMWY5ZTY3ODFmNmI5M2UxMmQ1YzRkMDVjMDdhMjc1ODJmNjcxMzhhNDk5NWJmZWYxMDQ3ZTgxN2UxNDY4ZTM2ZTNmODlmZTE4Yzg1ODRjNTQzNDk4Y2E4N2IzMzBjZWEzYjhlY2QxNGVmOTY3YjdiY2RmYmQxOTE3NmNkOWFjN2FhMjgyM2E0MWZkMzdiMzBkNTY5ZTlkNzhhNTEwMTUxZTZjYTE2ZGU5YWM4ZGU1ZjNmYTBhMTYzZDAxOGE0YWI5NDIwZDQzZWNkNmYzNTkxM2IzNGY3YjZlZGFhY2JhNWEwMWVkN2NmYzkxMjg5MzQxNTBlYmYyMDgzZjgxMjZiNjgxNzI5ZmFjYzUxYzkzNDJkNzEzYTA4NTc5OTI4YzhjYWUwOTIzZTkyZGY4YTM1ZTczOTAzOWM3OGZhMTkxMTMzMWNlODc5NWE3ZjIxOTk5ZmEwNmE3OTYzYTM5ZjNlMGEzN2M1YTZhN2U5M2M1ODZlOTJkZTIwNjgxMDczODdmNTMxNmY2MWFlNDkzYzg4NjI2NzA0ZjMzNjQ0MjkzMWNmYmMwYjY1MjBhYzg1ODRlNDM4OTM5YTc4ZWQxMzcwMzE4MzE2ZDYxYWI1NTI2OTRhZWUzZTUzZGExM2I2NjM4M2Y5NGMwYzY3NzE0MjJmMTRmYTZhZGRiN2Q2MWZiMzQyYWRjYWM5OWQwNmU1MTBjZjNiMmI0MTI0Yzk5MDk4NmY0NTU3YTI4OGM4ZTYwOWYxMzhlNjU1MDM1YzA0YjUzZjBiZGM3YWQ0NDM0Mzc2NGY3MjU5ZTdjOGViMjJjOTFjY2ExNGY5ZTExMjJkMmUxNmIxZWQzNTJkZjBiMTJiYTM3Zjg5NzYyNWMxZmIyMWIzMzUyMWYxYTk1YTFhNGYwMTAxMDk1NWVmZmM0MTI3OGJhMDFhOGQ5ZmRmYjMxODIwMWY1MzA4MjAxZjEwMjAxMDEzMDgxOGMzMDc4MzEwYjMwMDkwNjAzNTUwNDA2MTMwMjQyNTIzMTEzMzAxMTA2MDM1NTA0MGExMzBhNDk0MzUwMmQ0MjcyNjE3MzY5NmMzMTM2MzAzNDA2MDM1NTA0MGIxMzJkNTM2NTYzNzI2NTc0NjE3MjY5NjEyMDY0NjEyMDUyNjU2MzY1Njk3NDYxMjA0NjY1NjQ2NTcyNjE2YzIwNjQ2ZjIwNDI3MjYxNzM2OTZjMjAyZDIwNTI0NjQyMzExYzMwMWEwNjAzNTUwNDAzMTMxMzQxNDMyMDQzNjU3Mjc0Njk3MzY5Njc2ZTIwNTI0NjQyMjA0NzM1MDIxMDY3ODA1ODA5NzE4NzkxODg3YzM1YTllOTdkYzYxMTZhMzAwOTA2MDUyYjBlMDMwMjFhMDUwMGEwM2YzMDE4MDYwOTJhODY0ODg2ZjcwZDAxMDkwMzMxMGIwNjA5MmE4NjQ4ODZmNzBkMDEwNzAxMzAyMzA2MDkyYTg2NDg4NmY3MGQwMTA5MDQzMTE2MDQxNDQ3NTg2ZWQ0MTEwNmIxM2M1YzZiZTEyYTQwOGJjODlhNmRjNWZhY2YzMDBkMDYwOTJhODY0ODg2ZjcwZDAxMDEwMTA1MDAwNDgyMDEwMGFlOGZiZDM3OWQ2MzdiYTgwNjY5ZWY3ZmM3MWU3YWJhY2ZiYWE0YzJlY2Y2NDNkMjcyN2ZjYmZjNzAyNjhhNTM5ZDg3ZWVjNDA2ZGNkZGU1OTY5YjExZjA5M2EyMmI4MzYxY2ZjOTVkNWZmMmE5M2MzMjhiMmJkM2YyMGY5Mzc4ZmIzOWZjNmMxZmI0MGRiNzA2NjRjOTg2NTc0ZDhjZDFiMDVjMzRlNjYwNjVjMzA2YTI1ZDY1NGUyOTQwMjIyOGQ5NDM4YTUyMzJhYTZjY2JkOWQ4MzI2YzY2ODYwNjRjY2E4OGE1MDQ1YjU2M2VjMWJiOTM3OGM0ZDIxZWMwNjg0MmU4Y2UxYmViN2QxNjMwNDZiODQ3MTUyNmZkNzMzOTMwZTNkOTcwZjczMGRiNTcyZGM5NThlMzlhZGMxYThhNzE0OTVlNzA3NWUxNDEyZTQzN2ZmNWIzMDI4ZDE0YWFmODFjYjI4ZjQyZTkyZWNlNjE5NmVlZDA1OTYwYmQ1NWQzYzU0Nzc4NmRlNzBmNDJhZmMzZDE1ZWMwODM3MjBjMGQ5ZDg3N2IyNzQ3MzU3MWZiMmI2MmNlYzkzOGFjZTU0NWFmNDA4Mzk0MDUzNTJkYTZiZTU1NDZjODUxNmI5ZjQ0ZGIxMWU2ZmM3ZmQ5NDVhNzJhZjlhYjNmNzdmNTI0MDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMD4+PgplbmRvYmoKMTIgMCBvYmoKPDwvVHlwZS9Gb250L0Jhc2VGb250L0hlbHZldGljYS9FbmNvZGluZy9XaW5BbnNpRW5jb2RpbmcvTmFtZS9IZWx2L1N1YnR5cGUvVHlwZTE+PgplbmRvYmoKMTMgMCBvYmoKPDwvVHlwZS9Gb250L0Jhc2VGb250L1phcGZEaW5nYmF0cy9OYW1lL1phRGIvU3VidHlwZS9UeXBlMT4+CmVuZG9iagoxMCAwIG9iago8PC9UeXBlL1hPYmplY3QvU3VidHlwZS9Gb3JtL1Jlc291cmNlczw8Pj4vQkJveFswIDAgMCAwXS9Gb3JtVHlwZSAxL01hdHJpeCBbMSAwIDAgMSAwIDBdL0xlbmd0aCA4L0ZpbHRlci9GbGF0ZURlY29kZT4+c3RyZWFtCnicAwAAAAABCmVuZHN0cmVhbQplbmRvYmoKMyAwIG9iago8PC9DcmVhdGlvbkRhdGUoRDoyMDIzMDIwMzE1MTQyNS0wNCcwMCcpL01vZERhdGUoRDoyMDIzMDIwMzE1MTQyMy0wNCcwMCcpL1Byb2R1Y2VyKGlUZXh0riA3LjEuMTYgqTIwMDAtMjAyMSBpVGV4dCBHcm91cCBOViBcKEFHUEwtdmVyc2lvblwpOyBtb2RpZmllZCB1c2luZyBpVGV4dFNoYXJwkiA1LjUuMTMgqTIwMDAtMjAxOCBpVGV4dCBHcm91cCBOViBcKEFHUEwtdmVyc2lvblwpKT4+CmVuZG9iago0IDAgb2JqCjw8L0NvbnRlbnRzIDUgMCBSL01lZGlhQm94WzAgMCA1OTUgODQyXS9QYXJlbnQgMiAwIFIvUmVzb3VyY2VzPDwvRm9udDw8L0YxIDYgMCBSL0YyIDcgMCBSL0YzIDggMCBSPj4+Pi9UcmltQm94WzAgMCA1OTUgODQyXS9UeXBlL1BhZ2UvQW5ub3RzWzExIDAgUl0+PgplbmRvYmoKMSAwIG9iago8PC9QYWdlcyAyIDAgUi9UeXBlL0NhdGFsb2cvQWNyb0Zvcm08PC9GaWVsZHNbMTEgMCBSXS9EQSgvSGVsdiAwIFRmIDAgZyApL0RSPDwvRm9udDw8L0hlbHYgMTIgMCBSL1phRGIgMTMgMCBSPj4+Pi9TaWdGbGFncyAzPj4vVmVyc2lvbi8xLjc+PgplbmRvYmoKeHJlZgowIDIKMDAwMDAwMDAwMCA2NTUzNSBmIAowMDAwMDE5MTU4IDAwMDAwIG4gCjMgMgowMDAwMDE4NzU2IDAwMDAwIG4gCjAwMDAwMTg5OTIgMDAwMDAgbiAKOSA1CjAwMDAwMDE3MDEgMDAwMDAgbiAKMDAwMDAxODU5NiAwMDAwMCBuIAowMDAwMDAxNTc0IDAwMDAwIG4gCjAwMDAwMTg0MjAgMDAwMDAgbiAKMDAwMDAxODUxOSAwMDAwMCBuIAp0cmFpbGVyCjw8L1NpemUgMTQvUm9vdCAxIDAgUi9JbmZvIDMgMCBSL0lEIFs8MmVhNzY3N2M5ODdlZjc5NWRiMmVhYjliZjE3MjA2Njk+PGM3YjZiY2RhNTMwOWNjZGQ1MGYzNWZjN2VhMDQ3NGMxPl0vUHJldiAxMjI0Pj4KJWlUZXh0LTUuNS4xMwpzdGFydHhyZWYKMTkzMTQKJSVFT0YK");
        }
    }
}
