namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ProcessoAdmLogGeracaoPdfServiceTest : BaseDocumentoProcessoAdministrativoTest
    {
        private readonly IProcessoAdmLogGeracaoPdfService _service;

        public ProcessoAdmLogGeracaoPdfServiceTest()
        {
            var repository = new Mock<IProcessoAdmLogGeracaoPdfRepository>();
            var anexo = new Anexo
            {
                AnexoID = 1,
                NomeArquivo = "NomeArquivo.pdf",
                Arquivo = new byte[] { 1, 2, 3 }
            };
            repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAdmLogGeracaoPdf>())).Returns(true);
            AnexoService.Setup(_ => _.ObterPorArquivoID(It.IsAny<Guid>())).Returns(anexo);

            _service = new ProcessoAdmLogGeracaoPdfService(repository.Object, ProcessoRepository.Object, UsuarioRepository.Object, Email.Object, AnexoService.Object, NotificacaoService.Object, MensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_Log_Da_Geração_Do_PDF()
        {
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var log = _service.GerarLog(1, new List<int> { 1 }, UsuarioLogado);

            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Que_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Não_Deve_Permitir_Gerar_Log_Da_Geração_Do_PDF()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            var log = _service.GerarLog(1, new List<int> { 1 }, UsuarioLogado);

            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Que_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Como_Ativo_Não_Deve_Permitir_Gerar_Log_Da_Geração_Do_PDF()
        {
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.CANCELADO)
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processoAdministrativo.NivelAcessos.Add(nivelAcesso);
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            var log = _service.GerarLog(1, new List<int> { 1 }, UsuarioLogado);

            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Log_Em_Que_O_Usuário_Não_Informou_Ao_Menos_Um_Documento_Não_Deve_Permitir_Gerar_Log_Da_Geração_Do_PDF()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            var log = _service.GerarLog(1, new List<int>(), UsuarioLogado);

            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Log_Em_Que_O_Usuário_Informou_Documentos_Que_Não_Estejam_Ativos_Não_Deve_Permitir_Gerar_Log_Da_Geração_Do_PDF()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.Documentos.ToList().ForEach(d => d.SituacaoValorID = ESituacaoProcessoAdmDocumento.EXCLUÍDO);
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            var log = _service.GerarLog(1, new List<int> { 1 }, UsuarioLogado);

            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Log_Em_Que_O_Usuário_Informou_Um_Documento_Criado_Que_Esteja_Com_Situação_Pendente_Não_Deve_Permitir_Gerar_Log_Da_Geração_Do_PDF()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.Documentos.Where(d => !d.EhAnexo).ToList().ForEach(d => d.SituacaoValorID = ESituacaoProcessoAdmDocumento.PENDENTE);
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            var log = _service.GerarLog(1, new List<int> { 1 }, UsuarioLogado);

            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Log_Em_Que_O_Usuário_Informou_Um_Documento_Que_Não_Exista_Não_Deve_Permitir_Gerar_Log_Da_Geração_Do_PDF()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            var log = _service.GerarLog(1, new List<int> { 1, 9999 }, UsuarioLogado);

            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Log_Realizada_A_Situação_Do_Log_Deve_Ser_Pendente()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            var log = _service.GerarLog(1, new List<int> { 1 }, UsuarioLogado);

            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(log.SituacaoValorID, ESituacao.ATIVO);
        }

        [Test]
        public void Dada_Uma_Geração_De_Log_Realizada_A_Data_De_Cadastro_Do_Log_Deve_Ser_O_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            var log = _service.GerarLog(1, new List<int> { 1 }, UsuarioLogado);

            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(log.Data.Date, Today);
        }

        [Test]
        public void Dada_Uma_Geração_De_Log_Realizada_O_Usuário_De_Cadastro_Do_Log_Deve_Ser_O_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            var log = _service.GerarLog(1, new List<int> { 1 }, UsuarioLogado);

            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(log.UsuarioID, UsuarioLogado.UsuarioID);
        }

        private ProcessoAdministrativo ObterProcessoAdministrativoValido()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var documentoIncluido = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAreaCadastro(areaAtual)
                .Criar();
            var metadadodocumentoAnexado = ProcessoAdmDocumentoMetadadoBuilder
                .CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                .ComMetadadoID(1)
                .Criar();
            var sumarioAnexo = new SumarioAnexo
            {
                SumarioAnexoID = 1,
                ArquivoID = Guid.NewGuid(),
                SituacaoValorID = ESituacaoSumarioAnexo.ATIVO
            };
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .Automatico()
                .Criar();
            var documentoAnexado = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(2)
                .ComTitulo("Titulo")
                .ComSumarioAnexo(sumarioAnexo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAreaCadastro(areaAtual)
                .AdicionarMetadado(metadadodocumentoAnexado)
                .ComDocumento(documento)
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(UsuarioLogado.UsuarioID)
                .ComUsuarioAtualizacao(usuario)
                .AdicionarDocumento(documentoIncluido)
                .AdicionarDocumento(documentoAnexado)
                .Criar();
        }
    }
}