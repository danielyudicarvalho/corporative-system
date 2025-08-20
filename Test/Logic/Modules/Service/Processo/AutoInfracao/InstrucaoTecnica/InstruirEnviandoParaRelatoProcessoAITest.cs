namespace Test.Logic.Modules.Service.Processo.AutoInfracao.InstrucaoTecnica
{
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class InstruirProcessoAITest
    {
        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, InstrucaoEnviandoParaRelatoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_O_Processo_De_Auto_De_Infração_Não_Esteja_Aguardando_Instrução_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA;
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_Analista_Técnico_Da_Instrução_Técnica_Do_Processo_De_Auto_De_Infração_Não_Seja_O_Usuário_Logado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID += 1;
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_O_Processo_Administrativo_Não_Esteja_Atribuído_Ao_Usuário_Logado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.UsuarioAtribuicaoID += 1;
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_A_Situação_Da_Penalidade_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_A_Fundamentação_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.Fundamentacao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_A_Sugestão_De_Voto_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SugestaoVoto = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_A_Situação_Seja_Declarar_Se_Impedido_E_A_Justificativa_Da_Penalidade_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO;
            instrucaoTela.JustificativaPenalidade = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_A_Situação_Seja_Diligência_E_A_Justificativa_Da_Penalidade_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA;
            instrucaoTela.JustificativaPenalidade = null;
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_A_Situação_Seja_Nulidade_E_O_Motivo_Da_Penalidade_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.NULIDADE;
            instrucaoTela.MotivoPenalidadeID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_A_Situação_Seja_Nulidade_E_O_Motivo_Da_Penalidade_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.NULIDADE;
            var motivo = MotivoNulidade();
            motivo.SituacaoValorID = ESituacao.CANCELADO;
            instrucaoTela.MotivoPenalidadeID = motivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_A_Situação_Seja_Nulidade_E_O_Motivo_Da_Penalidade_Não_Seja_De_Nulidade_Deve_Retornar_Quebra_De_Regra()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.NULIDADE;
            var motivo = MotivoNulidade();
            motivo.SituacoesPenalidadeJulgamento.Clear();
            instrucaoTela.MotivoPenalidadeID = motivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_A_Situação_Seja_Arquivamento_E_O_Motivo_Da_Penalidade_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO;
            instrucaoTela.MotivoPenalidadeID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_A_Situação_Seja_Arquivamento_E_O_Motivo_Da_Penalidade_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO;
            var motivo = MotivoArquivamento();
            motivo.SituacaoValorID = ESituacao.CANCELADO;
            instrucaoTela.MotivoPenalidadeID = motivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Em_Que_A_Situação_Seja_Arquivamento_E_O_Motivo_Da_Penalidade_Não_Seja_De_Arquivamento_Deve_Retornar_Quebra_De_Regra()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO;
            var motivo = MotivoArquivamento();
            motivo.SituacoesPenalidadeJulgamento.Clear();
            instrucaoTela.MotivoPenalidadeID = motivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Os_Campos_Da_Instrução_Técnica_Devem_Ser_Os_Informados_Pelo_Usuário()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(instrucaoTela.Fundamentacao, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.Fundamentacao);
            Assert.AreEqual(instrucaoTela.SugestaoVoto, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.SugestaoVoto);
            Assert.AreEqual(instrucaoTela.SituacaoPenalidadeValorID, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoPenalidadeValorID);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_A_Data_De_Conclusão_Da_Instrução_Técnica_Deve_Estar_Preenchida_E_Deve_Ser_Valida()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.DataConclusao.HasValue);
            Assert.AreEqual(Today, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.DataConclusao.Value.Date);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_O_Documento_Da_Instrução_Técnica_Deve_Estar_Preenchido()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Seja_Declarar_Se_Impedido_O_Campo_Justificativa_Da_Penalidade_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO;
            instrucaoTela.JustificativaPenalidade = "Justificativa";
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.JustificativaPenalidade));
            Assert.AreEqual(instrucaoTela.JustificativaPenalidade, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.JustificativaPenalidade);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Seja_Diligência_O_Campo_Justificativa_Da_Penalidade_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA;
            instrucaoTela.JustificativaPenalidade = "Justificativa";
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.JustificativaPenalidade));
            Assert.AreEqual(instrucaoTela.JustificativaPenalidade, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.JustificativaPenalidade);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Seja_Declarar_Se_Impedido_A_Situação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Impedimento_Ou_Suspeição()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO;
            instrucaoTela.JustificativaPenalidade = "Justificativa";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Seja_Diligência_A_Situação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Aguardando_Resposta_Diligência()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA;
            instrucaoTela.JustificativaPenalidade = "Justificativa";
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Seja_Diferente_De_Declarar_Se_Impedido_E_Diligência_A_Situação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Aguardando_Assinatura_Da_Instrução()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA_DA_INSTRUÇÃO, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Seja_Diferente_De_Declarar_Se_Impedido_E_Diligência_A_Solicitação_De_Assinatura_Da_Instrução_Técnica_Deve_Ser_Realizada()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            _documentoProcessoAdmService.Verify(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>()));
            Assert.True(processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento.AssinaturasAtivas.Any(a => a.UsuarioDeveAssinarID == _usuarioLogado.UsuarioID && a.TipoAssinaturaValorID == ETipoAssinaturaDocumento.LOGIN__SENHA));
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Diferente_De_Declarar_Se_Impedido_E_Diligência_O_Texto_Do_Documento_Da_Instrução_Técnica_Deve_Ser_A_Combinação_Da_Fundamentação_Com_A_Sugestão_Do_Voto_Da_Instrução_Técnica()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual($"<p><b>Fundamentação Técnica:</b></p>{instrucaoTela.Fundamentacao} <br> <p><b>Conclusão e Sugestão de Voto:</b></p>{instrucaoTela.SugestaoVoto}<br/><br/><br/><br/><br/><br/><br/><p style=\"text-align:center\"><em>Assinado digitalmente</em><br/><strong>{_usuarioLogado.Nome}</strong></p>", processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento.Texto);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Declarar_Se_Impedido_Ou_Diligência_O_Texto_Do_Documento_Da_Instrução_Técnica_Deve_Ser_A_Justificativa_Da_Penalidade_Da_Instrução_Técnica()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO;
            instrucaoTela.JustificativaPenalidade = "Justificativa";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.JustificativaPenalidade, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento.Texto);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Declarar_Se_Impedido_A_Situação_Da_Instrução_Técnica_Deve_Ser_Finalizada()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO;
            instrucaoTela.JustificativaPenalidade = "Justificativa";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoValorID);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Diligência_A_Situação_Da_Instrução_Técnica_Deve_Ser_Finalizada()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA;
            instrucaoTela.JustificativaPenalidade = "Justificativa";
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoValorID);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Declarar_Se_Impedido_O_Campo_AnalistaRelatorDiligenciaImpedimentoPessoaID_Do_Processo_Deve_Corresponder_Ao_Analista_Da_Instrução_Técnica()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO;
            instrucaoTela.JustificativaPenalidade = "Justificativa";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID, processoAutoInfracao.AnalistaRelatorDiligenciaImpedimentoPessoaID);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Diligência_O_Campo_AnalistaRelatorDiligenciaImpedimentoPessoaID_Do_Processo_Deve_Corresponder_Ao_Analista_Da_Instrução_Técnica()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA;
            instrucaoTela.JustificativaPenalidade = "Justificativa";
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID, processoAutoInfracao.AnalistaRelatorDiligenciaImpedimentoPessoaID);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Declarar_Se_Impedido_O_Campo_TipoDiligenciaImpedimentoValorID_Do_Processo_Deve_Estar_Preenchido_E_Deve_Ser_Do_Tipo_Instrução_Técnica()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO;
            instrucaoTela.JustificativaPenalidade = "Justificativa";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDiligenciaImpedimentoProcessoAutoInfracao.Instrução_Técnica, processoAutoInfracao.TipoDiligenciaImpedimentoValorID);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Diligência_O_Campo_TipoDiligenciaImpedimentoValorID_Do_Processo_Deve_Estar_Preenchido_E_Deve_Ser_Do_Tipo_Instrução_Técnica()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            instrucaoTela.SituacaoPenalidadeValorID = ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA;
            instrucaoTela.JustificativaPenalidade = "Justificativa";
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            processoAutoInfracao = _service.InstruirEnviandoParaRelato(processoAutoInfracao.ProcessoAutoInfracaoID, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDiligenciaImpedimentoProcessoAutoInfracao.Instrução_Técnica, processoAutoInfracao.TipoDiligenciaImpedimentoValorID);
        }

        [Test]
        public void Dado_Instruir_Enviando_Para_Relato_Realizado_O_Processo_De_Auto_De_Infração_Deve_Possuir_Histórico_Com_A_Ação_Instrução_Técnica()
        {
            var instrucaoTela = InstrucaoEnviandoParaRelatoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInstrucaoTecnica(instrucaoTela));

            var processoAutoInfracao = _service.InstruirEnviandoParaRelato(1, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Instrução_Técnica, processoAutoInfracao.UltimaAcaoValorID);
            Assert.True(processoAutoInfracao.Historicos.Any(h => h.AcaoValorID == EAcaoProcessoAutoInfracao.Instrução_Técnica && h.SituacaoValorID == processoAutoInfracao.SituacaoValorID));
        }

        private ProcessoAIJulgamentoInstrucaoTecnica InstrucaoEnviandoParaRelatoTela()
        {
            return ProcessoAIJulgamentoInstrucaoTecnicaBuilder
                .CriarUmaNovaInstrucaoTecnica()
                .ComFundamentacao("Fundamentação Técnica")
                .ComSugestaoVoto("Conclusão e Sugestão de Voto")
                .ComSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.GRAU_MÁXIMO)
                .Criar();
        }
        private ProcessoAdmDocumento DocumentoInstrucaoTecnica(ProcessoAIJulgamentoInstrucaoTecnica instrucaoTecnicaTela)
        {
            var situacaoPenalidadeEhDeclararSeImpedidoOuDiligencia = new[] { ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO, ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA }.Contains(instrucaoTecnicaTela.SituacaoPenalidadeValorID ?? 0);
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComUsuarioDeveAssinarID(_usuarioLogado.UsuarioID)
                .ComTipoAssinaturaValorID(ProcessoAIJulgamentoInstrucaoTecnica.TipoAssinatura)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .Criar();
            return ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(10)
                .ComTexto(!situacaoPenalidadeEhDeclararSeImpedidoOuDiligencia ? $"<p><b>Fundamentação Técnica:</b></p>{instrucaoTecnicaTela.Fundamentacao} <br> <p><b>Conclusão e Sugestão de Voto:</b></p>{instrucaoTecnicaTela.SugestaoVoto}<br/><br/><br/><br/><br/><br/><br/><p style=\"text-align:center\"><em>Assinado digitalmente</em><br/><strong>{_usuarioLogado.Nome}</strong></p>" : instrucaoTecnicaTela.JustificativaPenalidade)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
        }
        private ProcessoMotivo MotivoNulidade()
        {
            return ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComDescricao("Motivo")
                .ComSituacao(ESituacao.ATIVO)
                .AdicionarSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.NULIDADE)
                .Criar();
        }
        private ProcessoMotivo MotivoArquivamento()
        {
            return ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComDescricao("Motivo")
                .ComSituacao(ESituacao.ATIVO)
                .AdicionarSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO)
                .Criar();
        }
    }
}