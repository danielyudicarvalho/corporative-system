namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Fiscalizacao;
    using Builders.Fiscalizacao.Auto;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util.PDF;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Fiscalizacao;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.Entities.Fiscalizacao.Auto;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class GerarProcessoAutoInfracaoTest : BaseProcessoAIServiceTest
    {

        private const string _nomeBancoAtivo = "NomeBancoAtivo";
        private readonly Documento _documentoAutomaticoAutoInfracao;

        public GerarProcessoAutoInfracaoTest()
        {
            _documentoAutomaticoAutoInfracao = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração)
                .ComDescricao("Documento")
                .ComDocumentoID(1)
                .Automatico()
                .Criar();

            ConfigurarMock();
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Em_Que_O_Auto_De_Infração_Informado_Não_Possa_GerarProcesso_Não_Deve_Permitir_Gerar_Processo()
        {
            var autoInfracao = AutoInfracaoValido();
            autoInfracao.EhValido = false;
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(autoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Em_Que_O_Campo_TipoProcessoValorID_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Gerar_Processo()
        {
            var processoAutoInfracaoTela = ProcessoAutoInfracaoTelaValido();
            processoAutoInfracaoTela.TipoProcessoValorID = 0;
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(processoAutoInfracaoTela, new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Em_Que_O_Campo_EmailAutuadoGeracaoProcessoAI_Não_Seja_Um_Email_Válido_Não_Deve_Permitir_Gerar_Processo()
        {
            var processoAutoInfracaoTela = ProcessoAutoInfracaoTelaValido();
            processoAutoInfracaoTela.EmailAutuadoGeracaoProcessoAI = "email_gmail.com";
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(processoAutoInfracaoTela, new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Em_Que_O_Campo_ProcessoAIInstanciaJulgadoraID_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Gerar_Processo()
        //{
        //    var processoAutoInfracaoTela = ProcessoAutoInfracaoTelaValido();
        //    processoAutoInfracaoTela.ProcessoAIInstanciaJulgadoraID = null;
        //    _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
        //    _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
        //    _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

        //    var processoAutoInfracao = _service.GerarProcessoAutoInfracao(processoAutoInfracaoTela, new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

        //    Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Em_Que_O_ProcessoAIInstanciaJulgadora_Informado_Não_Esteja_Ativo_Não_Deve_Permitir_Gerar_Processo()
        //{
        //    var processoAIInstanciaJulgadora = ProcessoAIInstanciaJulgadoraValida();
        //    processoAIInstanciaJulgadora.SituacaoValorID = ESituacao.CANCELADO;
        //    _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
        //    _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIInstanciaJulgadora);
        //    _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

        //    var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

        //    Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Em_Que_O_ProcessoAIInstanciaJulgadora_Informado_Seja_Diferente_De_Câmara_Ou_Plenário_Não_Deve_Permitir_Gerar_Processo()
        //{
        //    var processoAIInstanciaJulgadora = ProcessoAIInstanciaJulgadoraValida();
        //    processoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID = ETipoInstanciaJulgadora.Plenário_do_CONFEA;
        //    _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
        //    _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIInstanciaJulgadora);
        //    _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

        //    var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

        //    Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Em_Que_Não_Tenha_Documento_Automático_Para_O_Serviço_Auto_De_Infração_Não_Deve_Permitir_Gerar_Processo()
        {
            var processoAIInstanciaJulgadora = ProcessoAIInstanciaJulgadoraValida();
            var documentoAutomaticoAutoInfracao = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração)
                .ComDescricao("Documento")
                .ComDocumentoID(1)
                .Automatico()
                .Criar();
            documentoAutomaticoAutoInfracao.EhValido = false;
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIInstanciaJulgadora);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Em_Que_O_Auto_De_Infração_Assinado_Não_Tenha_Sido_Carregado_Não_Deve_Permitir_Gerar_Processo()
        {
            var autoInfracao = AutoInfracaoValido();
            autoInfracao.Anexo = null;
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(autoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Em_Que_Foi_Marcado_Algum_Recurso_Para_Compor_O_Processo_E_A_DefesaRecurso_Não_Seja_Localizada_Não_Deve_Permitir_Gerar_Processo()
        {
            var autoInfracao = AutoInfracaoValido();
            var relatorioRecursos = new List<DocumentoPdf> { new DocumentoPdf { DocumentoID = 1 } };
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(autoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), relatorioRecursos, new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Em_Que_O_Relatório_Da_Ficha_De_Visita_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Gerar_Processo()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = null }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_SituaçãoValorID_Do_Auto_De_Infração_Deve_Ser_Processo_Gerado()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.AutoInfracao.SituacaoValorID, ESituacaoAutoInfracao.PROCESSO_GERADO);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_DataAtualizacao_Do_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.True(processoAutoInfracao.AutoInfracao.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAutoInfracao.AutoInfracao.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_UsuarioAtualizacaoID_Do_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.True(processoAutoInfracao.AutoInfracao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(processoAutoInfracao.AutoInfracao.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_AcaoHistoricoValorID_Do_Último_Histórico_Do_Auto_De_Infração_Deve_Ser_Processo_Gerado()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.AutoInfracao.Historicos.Last().AcaoHistoricoValorID, EAcaoAutoInfracao.PROCESSO_GERADO);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_SituaçãoValorID_Do_Último_Histórico_Do_Auto_De_Infração_Deve_Ser_A_Situação_Do_Auto_De_Infração()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.AutoInfracao.Historicos.Last().SituacaoValorID, ESituacaoAutoInfracao.PROCESSO_GERADO);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_NumeroProtocolo_Do_Processo_Do_Auto_De_Infração_Deve_Ser_O_Mesmo_Do_Auto_De_Infração()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.ProcessoAdministrativo.ProtocoloID, processoAutoInfracao.AutoInfracao.ProtocoloID);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_ProtocoloID_Do_Processo_Do_Auto_De_Infração_Deve_Ser_O_Mesmo_Do_Auto_De_Infração()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.ProcessoAdministrativo.NumeroProtocolo, processoAutoInfracao.AutoInfracao.Protocolo.NumeroProtocolo);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Endereço_Do_Autuado_Do_Processo_Do_Auto_De_Infração_Deve_Ser_O_Mesmo_Do_Auto_De_Infração()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.True(processoAutoInfracao.Endereco.GetHashcode(processoAutoInfracao.AutoInfracao.EnderecoAutuado));
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_DataAutuacao_Deve_Corresponder_À_Data_De_Cadastro_Do_Auto_De_Infração()
        {
            var autoInfracao = AutoInfracaoValido();
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(autoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.DataAutuacao, autoInfracao.DataCadastro);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_FiscalAutuacaoID_Do_Processo_Do_Auto_De_Infração_Deve_Ser_O_Mesmo_Do_Auto_De_Infração()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.FiscalAutuacaoID, processoAutoInfracao.AutoInfracao.FiscalPessoaID);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_IrregularidadeFiscalizadaID_Do_Processo_Do_Auto_De_Infração_Deve_Ser_O_Mesmo_Do_Auto_De_Infração()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.IrregularidadeFiscalizadaID, processoAutoInfracao.AutoInfracao.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizadaID);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_ModalidadeValorID_Do_Processo_Do_Auto_De_Infração_Deve_Ser_O_Mesmo_Do_Auto_De_Infração()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.AutoInfracao.ModalidadeValorID, processoAutoInfracao.ModalidadeValorID);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_ModalidadeValorID_Do_Último_Histórico_Do_Processo_Do_Auto_De_Infração_Deve_Ser_A_Mesma_Do_Processo()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.ModalidadeValorID, processoAutoInfracao.Historicos.Last().ModalidadeValorID);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_DataCadastro_Do_Processo_Do_Auto_De_Infração_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.DataCadastro.Date, Today);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_UsuarioCadastroID_Do_Processo_Do_Auto_De_Infração_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.UsuarioCadastroID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_SituaçãoValorID_Do_Processo_Do_Auto_De_Infração_Deve_Ser_Gerado()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.SituacaoValorID, ESituacaoProcessoAutoInfracao.GERADO);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_AcaoValorID_Do_Último_Histórico_Do_Processo_Do_Auto_De_Infração_Deve_Ser_Novo()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.Historicos.Last().AcaoValorID, EAcaoProcessoAutoInfracao.Novo);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_SituaçãoValorID_Do_Último_Histórico_Do_Processo_Do_Auto_De_Infração_Deve_Ser_A_Mesma_Do_Processo()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.Historicos.Last().SituacaoValorID, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Processo_De_Auto_De_Infração_Deve_Possuir_Documentos_Ativos()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.True(processoAutoInfracao.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Any());
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_A_Quantidade_De_Documentos_Ativos_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_A_Quantidade_De_Documentos_Informados()
        {
            var relatoriosRecursos = new List<DocumentoPdf> {
                new DocumentoPdf
                {
                    Arquivo = new byte[10],
                    DocumentoID = 1
                }
            };
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComProtocoloID(100)
                .ComNumeroProtocolo("2018454654654")
                .ComTipo("R")
                .ComTipoProtocolo(ETipoProtocolo.Defesa_Recurso)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComNomeArquivo("Arquivo.pdf")
                .ComArquivo(new byte[10])
                .Criar();
            var defesaRecurso = DefesaRecursoBuilder
                .CriarUmaNovaDefesaRecurso()
                .ComDefesaRecursoID(1)
                .ComProtocolo(protocolo)
                .AdicionarAnexo(anexo)
                .Criar();
            var autoInfracao = AutoInfracaoValido();
            autoInfracao.Defesas.Add(new DefesaAutoInfracao { DefesaRecurso = defesaRecurso, DefesaRecursoID = defesaRecurso.DefesaRecursoID });
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(autoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), relatoriosRecursos, new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Count, 5);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Interessado_Deve_Ser_O_Autudo_Do_Auto_De_Infração()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.ObterAutuado().CpfCnpj, processoAutoInfracao.AutoInfracao.CpfCnpj);
            Assert.AreEqual(processoAutoInfracao.ObterAutuado().Nome, processoAutoInfracao.AutoInfracao.NomeAutuado);
            Assert.AreEqual(processoAutoInfracao.ObterAutuado().PessoaID, processoAutoInfracao.AutoInfracao.PessoaAutuadoID);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Email_Do_Interessado_Deve_Ser_O_Email_Informado_Pelo_Usuário()
        {
            var processoAutoInfracaoTela = ProcessoAutoInfracaoTelaValido();
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(processoAutoInfracaoTela, new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.ObterAutuado().Email, processoAutoInfracaoTela.EmailAutuadoGeracaoProcessoAI);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Nível_De_Acesso_Do_Processo_Deve_Ser_Públic_Interno()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.ProcessoAdministrativo.NivelAcessoValorID, ENivelAcessoProcessoAdministrativo.Público________Interno);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_A_Área_De_Origem_E_A_Interessada_Do_Processo_Devem_Ser_DAT()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.ProcessoAdministrativo.AreaOrigemID, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA);
            Assert.AreEqual(processoAutoInfracao.ProcessoAdministrativo.AreaInteressadaID, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Serviço_Do_Processo_Deve_Ser_Auto_De_Infração()
        {
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(ProcessoAutoInfracaoTelaValido(), new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.ProcessoAdministrativo.ServicoID, (int)EServico.Auto_de_Infração);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_ProcessoAIInstanciaJulgadoraID_Deve_Ser_A_Mesma_Informada_Pelo_Usuário()
        {
            var processoAutoInfracaoTela = ProcessoAutoInfracaoTelaValido();
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(processoAutoInfracaoTela, new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.ProcessoAIInstanciaJulgadoraID, processoAutoInfracaoTela.ProcessoAIInstanciaJulgadoraID);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_TipoProcessoValorID_Deve_Ser_O_Mesmo_Informado_Pelo_Usuário()
        {
            var processoAutoInfracaoTela = ProcessoAutoInfracaoTelaValido();
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(processoAutoInfracaoTela, new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.TipoProcessoValorID, processoAutoInfracaoTela.TipoProcessoValorID);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_UltimaAcaoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Novo()
        {
            var processoAutoInfracaoTela = ProcessoAutoInfracaoTelaValido();
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(processoAutoInfracaoTela, new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.AreEqual(processoAutoInfracao.UltimaAcaoValorID, EAcaoProcessoAutoInfracao.Novo);
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Por_Auto_De_Infração_Realizada_O_Campo_DataRecebimentoProcesso_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracaoTela = ProcessoAutoInfracaoTelaValido();
            _autoInfracaoService.Setup(_ => _.ObterParaGerarProcesso(It.IsAny<int>())).Returns(AutoInfracaoValido);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadoraValida);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            var processoAutoInfracao = _service.GerarProcessoAutoInfracao(processoAutoInfracaoTela, new DocumentoPdf { Arquivo = new byte[10] }, new List<DocumentoPdf>(), new List<DocumentoPdf>(), new DocumentoPdf { Arquivo = new byte[5] }, _nomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.True(processoAutoInfracao.DataRecebimentoProcesso.HasValue);
            Assert.AreEqual(processoAutoInfracao.DataRecebimentoProcesso.Value.Date, Today);
        }

        private void ConfigurarMock()
        {
            var processoAdministrativo = AutoInfracaoValido().MontarProcessoAdministrativo(ProcessoAutoInfracaoTelaValido().TipoProcessoValorID, ProcessoAutoInfracaoTelaValido().EmailAutuadoGeracaoProcessoAI, _usuarioLogado.UsuarioID);
            processoAdministrativo.Interessados.ToList().ForEach(i => i.SituacaoValorID = ESituacao.ATIVO);
            processoAdministrativo.ProcessoAdministrativoID = 110;
            processoAdministrativo.Protocolo = AutoInfracaoValido().Protocolo;
            processoAdministrativo.ProtocoloID = AutoInfracaoValido().ProtocoloID;
            processoAdministrativo.NumeroProtocolo = AutoInfracaoValido().Protocolo.NumeroProtocolo;
            processoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ATIVO;
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(15)
                .ComAreaCadastroID(processoAdministrativo.AreaAtualID)
                .ComDocumentoID(1)
                .ComTitulo("Titulo")
                .ComAnexo(AutoInfracaoValido().Anexo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            processoAdministrativo.Documentos.Add(processoAdmDocumento);
            _repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _novoProcessoAdministrativoService.Setup(_ => _.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativo);
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoTelaValido()
        {
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComTipoProcessoValorID(ETipoProcessoAutoInfracao.Com_Defesa)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComAutoInfracaoID(1)
                .ComEmailAutuadoGeracaoProcessoAI("email@gmail.com")
                .Criar();
        }
        private AutoInfracao AutoInfracaoValido()
        {
            var enderecoAutuado = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComBairro("Bairro")
                .ComCaixaPostal("123456")
                .ComCep("79072246")
                .ComComplemento("Complemento")
                .ComEnderecoID(10)
                .ComLogradouro("Logradouro")
                .ComMunicipioID(10)
                .ComNumero("123")
                .Criar();
            var anexoAssinado = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Nome.pdf")
                .ComNomeBanco("NomeBanco")
                .ComNomeTabela(typeof(AutoInfracao).FullName)
                .ComSituacao(ESituacao.ATIVO)
                .ComChavePrimariaTabela(100)
                .Criar();
            var fiscal = new PessoaFisica { PessoaID = 50 };
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComProtocoloID(100)
                .ComNumeroProtocolo("201800012455")
                .ComTipo("I")
                .ComTipoProtocolo(ETipoProtocolo.Auto_de_Infração)
                .Criar();
            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComNome("Penalidade")
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobrancaMaximoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMaximoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMinimoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Mínimo)
                .ComTipoCriterioCobrancaMinimoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Mínimo)
                .Criar();
            var irregularidadeFiscalizada = IrregularidadeFiscalizadaBuilder
                .CriarUmaNovaIrregularidadeFiscalizada()
                .ComIrregularidadeFiscalizadaID(1)
                .ComNome("Irregularidade")
                .ComDescricao("Irregularidade")
                .ComPenalidade(penalidade)
                .ComSituacao(ESituacaoIrregularidadeFiscalizada.ATIVO)
                .Criar();
            var irregularidadeAtividadeResponsavelFichaVisita = IrregularidadeAtividadeResponsavelFichaVisitaBuilder
                .CriarUmaIrregularidadeAtividadeResponsavelFichaVisita()
                .ComIrregularidadeAtividadeID(1)
                .ComIrregularidadeFiscalizada(irregularidadeFiscalizada)
                .Criar();
            var autoInfracao = AutoInfracaoBuilder
                .CriarUmNovoAutoInfracao()
                .ComAutoInfracaoID(100)
                .ComCpfCnpj("37692361908")
                .ComEmail("email@gmail.com")
                .ComFiscal(fiscal)
                .ComIrregularidadeAtividadeResponsavelFichaVisita(irregularidadeAtividadeResponsavelFichaVisita)
                .ComProtocolo(protocolo)
                .ComAnexo(anexoAssinado)
                .ComEnderecoAutuado(enderecoAutuado)
                .ComDataAutuacao(Now.AddDays(-10))
                .ComModalidade(EModalidadeCurso.CIVIL)
                .Criar();

            return autoInfracao;
        }
        private ProcessoAIInstanciaJulgadora ProcessoAIInstanciaJulgadoraValida()
        {
            return ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComDescricao("Instância Julgadora")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
        }
    }
}