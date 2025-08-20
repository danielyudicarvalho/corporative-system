namespace Test.Logic.Modules.Service.Processo.AutoInfracao.GerarOficioJulgamento
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Financeiro;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class SalvarEmitindoOficioJulgamentoProcessoAITest : BaseProcessoAIServiceTest
    {
        public SalvarEmitindoOficioJulgamentoProcessoAITest()
        {
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(Protocolo);
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.SalvarEmitindoOficio(1, OficioValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Esteja_Com_A_Situação_Válida_Para_Gerar_Ofício_Não_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_A_Situação_Julgado_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_A_Situação_Recurso_Apresentado_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_A_Situação_Apresentar_Recurso_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_A_Situação_Arquivado_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_A_Situação_Nulidade_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.NULIDADE;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_O_Julgamento_Válido_Esteja_Com_A_Situação_Da_Penalidade_Como_Arquivamento_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            processoAutoInfracao.ProcessoAIJulgamentoValido.TituloID = null;
            processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_O_Julgamento_Válido_Esteja_Com_A_Situação_Da_Penalidade_Como_Nulidade_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            processoAutoInfracao.ProcessoAIJulgamentoValido.TituloID = null;
            processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Processo_Administrativo_Não_Tenha_Sido_Recebido_Não_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.UsuarioRecebimentoAtual = null;
            processoAutoInfracao.ProcessoAdministrativo.UsuarioRecebimentoAtualID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Ofício_Em_Que_O_Texto_Do_Ofício_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            oficio.ProcessoAdmDocumento.Texto = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Ofício_Em_Que_O_Texto_Do_Ofício_Tenha_Sido_Informado_Sem_A_Palavra_NumeroOficio_Não_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            oficio.ProcessoAdmDocumento.Texto = oficio.ProcessoAdmDocumento.Texto.Replace("(NumeroOficio)", string.Empty);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Ofício_Em_Que_O_Texto_Do_Ofício_Tenha_Sido_Informado_Sem_A_Palavra_UsuarioAssinatura_Não_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            oficio.ProcessoAdmDocumento.Texto = oficio.ProcessoAdmDocumento.Texto.Replace("UsuarioAssinatura", string.Empty);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Ofício_Em_Que_O_Texto_Do_Ofício_Tenha_Sido_Informado_Em_Branco_Não_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            oficio.ProcessoAdmDocumento.Texto = " ";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Ofício_Em_Que_O_UsuarioDeveAssinarID_Do_Ofício_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            oficio.UsuarioDeveAssinarID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Ofício_Em_Que_O_TipoAssinaturaValorID_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            oficio.TipoAssinaturaValorID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Ofício_Em_Que_O_Texto_Do_Ofício_Já_Tenha_Sido_Salvo_Anteriormente_E_O_Documento_Tenha_Sido_Ativado_Não_Deve_Permitir_Salvar_Emitindo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Teste texto")
                .ComTitulo("Titulo")
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            var oficio = ProcessoAIJulgamentoOficioBuilder
                .CriarUmNovoProcessoAIJulgamentoOficio()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .Criar();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.Oficios.Add(oficio));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_O_Campo_ProcessoAdmDocumentoID_Do_ProcessoAIJulgamentoOficio_Do_Último_Julgamento_Deve_Possuir_Valor()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumentoID, 0);
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_O_Campo_ProtocoloID_Do_ProcessoAIJulgamentoOficio_Do_Último_Julgamento_Deve_Possuir_Valor()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProtocoloID.HasValue);
            Assert.AreNotEqual(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProtocoloID, 0);
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_O_Campo_Texto_Do_ProcessoAdmDocumento_Do_ProcessoAIJulgamentoOficio_Do_Último_Julgamento_Deve_Ter_A_Palavra_NumeroOficio_Substituída()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumento.Texto.Contains("(NumeroOficio)"));
            Assert.True(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumento.Texto.Contains(Protocolo().ProtocoloFormatado));
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_O_Campo_Titulo_Do_ProcessoAdmDocumento_Do_ProcessoAIJulgamentoOficio_Do_Último_Julgamento_Deve_Ter_A_Palavra_NumeroOficio_Substituída()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumento.Titulo.Contains("(NumeroOficio)"));
            Assert.True(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumento.Titulo.StartsWith($"Ofício Nº {Protocolo().ProtocoloFormatado}"));
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_O_Campo_Texto_Do_ProcessoAdmDocumento_Do_ProcessoAIJulgamentoOficio_Do_Último_Julgamento_Deve_Corresponder_O_Texto_Ofício_Informado_Pelo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            var textoOficio = oficio.ProcessoAdmDocumento.Texto.Replace("(NumeroOficio)", Protocolo().ProtocoloFormatado).Replace("UsuarioAssinatura", UsuarioAssinatura().Nome);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(textoOficio, ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumento.Texto);
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_Em_Que_O_Texto_Do_Ofício_Já_Tenha_Sido_Salvo_Anteriormente_O_Campo_Texto_Do_ProcessoAdmDocumento_Do_ProcessoAIJulgamentoOficio_Do_Último_Julgamento_Deve_Corresponder_O_Voto_Informado_Pelo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Teste (NumeroOficio) UsuarioAssinatura texto")
                .ComTitulo("Titulo")
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                .Criar();
            var oficioPendente = ProcessoAIJulgamentoOficioBuilder
                .CriarUmNovoProcessoAIJulgamentoOficio()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .Criar();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.Oficios.Add(oficioPendente));
            var oficio = OficioValido();
            var textoOficio = oficio.ProcessoAdmDocumento.Texto.Replace("(NumeroOficio)", Protocolo().ProtocoloFormatado).Replace("UsuarioAssinatura", UsuarioAssinatura().Nome);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.AlterarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(oficio.ProcessoAdmDocumento);
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(textoOficio, ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumento.Texto);
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_Em_Que_O_Texto_Do_Ofício_Já_Tenha_Sido_Salvo_Anteriormente_E_O_Documento_Não_Tenha_Sido_Excluído_O_Campo_ProcessoAdmDocumentoID_Do_ProcessoAIJulgamentoOficio_Do_Último_Julgamento_Não_Deve_Sofrer_Alteração()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Teste texto UsuarioAssinatura")
                .ComTitulo("Titulo")
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                .Criar();
            var oficioPendente = ProcessoAIJulgamentoOficioBuilder
                .CriarUmNovoProcessoAIJulgamentoOficio()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .Criar();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.Oficios.Add(oficioPendente));
            var processoAdmDocumentoID = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().ObterUltimoOficioPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumentoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.AlterarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().ObterUltimoOficioPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumento);
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumentoID, processoAdmDocumentoID);
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_Em_Que_O_Texto_Do_Ofício_Já_Tenha_Sido_Salvo_Anteriormente_E_O_Documento_Tenha_Sido_Excluído_O_Campo_ProcessoAdmDocumentoID_Do_ProcessoAIJulgamentoOficio_Do_Último_Julgamento_Deve_Sofrer_Alteração()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Teste texto UsuarioAssinatura")
                .ComTitulo("Titulo")
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.EXCLUÍDO)
                .Criar();
            var oficioExcluido = ProcessoAIJulgamentoOficioBuilder
                .CriarUmNovoProcessoAIJulgamentoOficio()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .Criar();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.Oficios.Add(oficioExcluido));
            var processoAdmDocumentoID = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().ObterUltimoOficioPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumentoID;
            var documentoInserido = DocumentoInserido();
            documentoInserido.ProcessoAdmDocumentoID += 10;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(documentoInserido);
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumentoID, processoAdmDocumentoID);
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_O_Campo_SituaçãoValorID_Do_ProcessoAdmDocumento_Do_ProcessoAIJulgamentoOficio_Do_Último_Julgamento_Deve_Ser_Ativo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, OficioValido(), _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumento.SituacaoValorID, ESituacaoProcessoAdmDocumento.ATIVO);
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_O_Campo_UsuarioDeveAssinarID_Do_ProcessoAIJulgamentoOficio_Do_Último_Julgamento_Deve_Corresponder_Ao_UsuarioDeveAssinarID_Informado_Pelo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).UsuarioDeveAssinarID, oficio.UsuarioDeveAssinarID);
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_O_Campo_TipoAssinaturaValorID_Do_ProcessoAIJulgamentoOficio_Do_Último_Julgamento_Deve_Corresponder_Ao_TipoAssinaturaValorID_Informado_Pelo_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoJulgamento.ObterUltimoOficioEmitidoPorUsuarioCadastro(_usuarioLogado.UsuarioID).TipoAssinaturaValorID, oficio.TipoAssinaturaValorID);
        }

        [Test]
        public void Dado_Um_Salvar_Emitindo_Ofício_Realizado_A_Solicitação_De_Assinatura_Deve_Ser_Chamada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = OficioValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido());
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoSolicitacaoAssinatura());
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            processoAutoInfracao = _service.SalvarEmitindoOficio(processoAutoInfracao.ProcessoAutoInfracaoID, oficio, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAdministrativo.Documentos.Any(d => d.Assinaturas.Any()));
        }

        private ProcessoAIJulgamentoOficio OficioValido()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Teste (NumeroOficio) UsuarioAssinatura")
                .ComTitulo($"Ofício Nº (NumeroOficio) - {ProcessoAutoInfracaoValido().ProcessoAIJulgamentoValido.NivelInstanciaValorID.Descricao()} - {ProcessoAutoInfracaoValido().ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.Descricao}")
                .Criar();
            return ProcessoAIJulgamentoOficioBuilder
                .CriarUmNovoProcessoAIJulgamentoOficio()
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComUsuarioDeveAssinarID(1)
                .ComTipoAssinatura(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var recebidoPeloUsuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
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
            var enderecoCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(1)
                .ComPessoaID(1)
                .ComBairro("Bairro")
                .ComCaixaPostal("123456")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComNumero("123456")
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComMunicipio(municipio)
                .Criar();
            var pessoaFisica = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("06617605292")
                .ComNome("Interessado")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComPessoaID(10)
                .AdicionarEndereco(enderecoCorrespondencia)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComNome("Interessado")
                .ComCpfCnpj("93799289631")
                .ComSituacao(ESituacao.ATIVO)
                .ComPessoa(pessoaFisica)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComUsuarioRecebimentoAtual(recebidoPeloUsuario)
                .AdicionarDocumento(documento)
                .AdicionarInteressado(interessado)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Câmara")
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComValor(100)
                .ComSaldo(100)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComTitulo(titulo)
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.JULGADO)
                .ComUltimaAcao(EAcaoProcessoAutoInfracao.Distribuído)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();
        }
        private ProcessoAdmDocumento DocumentoInserido()
        {
            var documento = OficioValido().ProcessoAdmDocumento;
            documento.Texto = documento.Texto.Replace("(NumeroOficio)", Protocolo().ProtocoloFormatado).Replace("UsuarioAssinatura", UsuarioAssinatura().Nome);
            documento.Titulo = documento.Titulo.Replace("(NumeroOficio)", Protocolo().ProtocoloFormatado);
            documento.ProcessoAdmDocumentoID = 1;
            documento.DataCadastro = Now;
            documento.SituacaoValorID = ESituacaoProcessoAdmDocumento.PENDENTE;
            documento.EhValido = true;
            return documento;
        }
        private ProcessoAdmDocumento DocumentoFinalizado()
        {
            var documento = OficioValido().ProcessoAdmDocumento;
            documento.Texto = documento.Texto.Replace("(NumeroOficio)", Protocolo().ProtocoloFormatado).Replace("UsuarioAssinatura", UsuarioAssinatura().Nome);
            documento.Titulo = documento.Titulo.Replace("(NumeroOficio)", Protocolo().ProtocoloFormatado);
            documento.ProcessoAdmDocumentoID = 1;
            documento.DataCadastro = Now;
            documento.DataAtualizacao = Now;
            documento.SituacaoValorID = ESituacaoProcessoAdmDocumento.ATIVO;
            documento.EhValido = true;
            return documento;
        }
        private ProcessoAdministrativo ProcessoAdministrativoSolicitacaoAssinatura()
        {
            var processoAdm = ProcessoAutoInfracaoValido().ProcessoAdministrativo;
            processoAdm.Documentos.Last().Assinaturas.Add(new ProcessoAdmControleAssinatura());
            return processoAdm;
        }
        private Protocolo Protocolo()
        {
            return ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo("123456")
                .ComTipoProtocolo(ETipoProtocolo.Ofício)
                .ComTipo("O")
                .ComProtocoloID(10)
                .Criar();
        }
        private Usuario UsuarioAssinatura()
        {
            return UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Teste")
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
        }
    }
}