namespace Test.Logic.Modules.Service.Processo.AutoInfracao.RelatarJulgamento
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class RelatarEnviandoParaJulgamentoProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(1, RelatoValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_O_Processo_De_Auto_De_Infração_Não_Esteja_Aguardando_Relato_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, RelatoValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_O_Processo_De_Auto_De_Infração_Esteja_Bloqueado_Para_Distribuição_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.UsuarioBloqueioDistribuicaoID = _usuarioLogado.UsuarioID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, RelatoValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, RelatoValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_O_Processo_Administrativo_Não_Tenha_Sido_Atribuído_Ao_Usuário_Logado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.UsuarioAtribuicaoID = null;
            processoAutoInfracao.ProcessoAdministrativo.UsuarioAtribuicao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, RelatoValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Da_Penalidade_E_A_Situação_Do_Relato_Não_Tenham_Sido_Informadas_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoValorID = null;
            relato.SituacaoPenalidadeValorID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Da_Penalidade_Seja_Informada_E_A_Fundamentação_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.Fundamentacao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Da_Penalidade_Seja_Informada_E_O_Voto_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.Voto = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Do_Relato_Seja_Informada_E_A_Justificativa_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoValorID = ESituacaoProcessoAIJulgamentoRelator.DECLARAR___SE_IMPEDIDO;
            relato.Justificativa = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Da_Penalidade_Do_Relato_Seja_Nulidade_E_O_Motivo_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            relato.ProcessoMotivoID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoNulidade());

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Da_Penalidade_Do_Relato_Seja_Nulidade_E_O_Motivo_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            relato.ProcessoMotivoID = MotivoNulidade().ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Da_Penalidade_Do_Relato_Seja_Nulidade_E_O_Motivo_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            var motivo = MotivoNulidade();
            motivo.SituacaoValorID = ESituacao.CANCELADO;
            relato.ProcessoMotivoID = motivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Da_Penalidade_Do_Relato_Seja_Nulidade_E_O_Motivo_Informado_Não_Seja_De_Situações_De_Penalidade_Para_Nulidade_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            var motivo = MotivoNulidade();
            motivo.SituacoesPenalidadeJulgamento.Clear();
            relato.ProcessoMotivoID = motivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Da_Penalidade_Do_Relato_Seja_Arquivamento_E_O_Motivo_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            relato.ProcessoMotivoID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoNulidade());

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Da_Penalidade_Do_Relato_Seja_Arquivamento_E_O_Motivo_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            relato.ProcessoMotivoID = MotivoArquivamento().ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Da_Penalidade_Do_Relato_Seja_Arquivamento_E_O_Motivo_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            var motivo = MotivoArquivamento();
            motivo.SituacaoValorID = ESituacao.CANCELADO;
            relato.ProcessoMotivoID = motivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_A_Situação_Da_Penalidade_Do_Relato_Seja_Arquivamento_E_O_Motivo_Informado_Não_Seja_De_Situações_De_Penalidade_Para_Arquivamento_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            var motivo = MotivoArquivamento();
            motivo.SituacoesPenalidadeJulgamento.Clear();
            relato.ProcessoMotivoID = motivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Em_Que_O_Documento_Do_Relato_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComProcessoAdmDocumentoID(159)
                .Criar();
            processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.ProcessoAdmDocumentoID = documento.ProcessoAdmDocumentoID;
            processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento = documento;
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_O_Campo_SituacaoPenalidadeValorID_Do_Relato_Deve_Corresponder_A_Penalidade_Informada_Pelo_Relator()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relato.SituacaoPenalidadeValorID, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoPenalidadeValorID);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_O_Campo_SituacaoValorID_Do_Relato_Deve_Corresponder_A_Situação_Informada_Pelo_Relator()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relato.SituacaoValorID, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoValorID);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_O_Campo_Fundamentacao_Do_Relato_Deve_Corresponder_A_Fundamentação_Informada_Pelo_Relator()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relato.Fundamentacao, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Fundamentacao);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_O_Campo_SugestaoVoto_Do_Relato_Deve_Corresponder_Ao_Voto_Informado_Pelo_Relator()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relato.Voto, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Voto);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_O_Campo_Justificativa_Do_Relato_Deve_Corresponder_A_Justificativa_Informada_Pelo_Relator()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relato.Justificativa, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Justificativa);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_Em_Que_A_Situação_Da_Penalidade_Do_Relato_Seja_Nulidade_O_Campo_ProcessoMotivoID_Do_Relato_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Relator()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            var motivo = MotivoNulidade();
            relato.ProcessoMotivoID = motivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relato.ProcessoMotivoID, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.ProcessoMotivoID);
            Assert.AreNotEqual(null, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.MotivoPenalidade);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_O_Campo_DataConclusao_Do_Relato_Deve_Estar_Preenchida_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.DataConclusao.HasValue);
            Assert.AreEqual(Today, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.DataConclusao.Value.Date);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_O_Relato_Deve_Possuir_Documento_Ativo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.DataConclusao.HasValue);
            Assert.AreNotEqual(null, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento);
            Assert.AreEqual(ESituacaoProcessoAdmDocumento.ATIVO, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento.SituacaoValorID);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_O_Campo_DataConclusaoRelator_Do_Julgamento_Valido_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Data_De_Conclusão_Do_Relato()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAIJulgamentoValido.DataConclusaoRelator.HasValue);
            Assert.AreEqual(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.DataConclusao, processoAutoInfracao.ProcessoAIJulgamentoValido.DataConclusaoRelator);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_O_Campo_RelatorProcessoID_Do_Julgamento_Valido_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Relator_Do_Relato()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAIJulgamentoValido.RelatorProcessoID.HasValue);
            Assert.AreEqual(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.RelatorPessoaID, processoAutoInfracao.ProcessoAIJulgamentoValido.RelatorProcessoID);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_O_Processo_Deve_Possuir_Histórico_Com_A_Ação_Relatado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.Historicos.Any(h => h.AcaoValorID == EAcaoProcessoAutoInfracao.Relatado));
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_Em_Que_A_Situação_Da_Penalidade_Do_Relato_Seja_Informada_A_Situação_Do_Processo_Deve_Ser_Aguardando_Decisão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_Em_Que_A_Situação_Do_Relato_Seja_Diligência_A_Situação_Do_Processo_Deve_Ser_Aguardando_Decisão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoValorID = ESituacaoProcessoAIJulgamentoRelator.DILIGÊNCIA;
            relato.SituacaoPenalidadeValorID = null;
            relato.Justificativa = "Diligência";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_Em_Que_A_Situação_Do_Relato_Seja_Diligência_O_Processo_Adm_Deve_Ser_Tramitado_Para_A_Área_De_Controle_E_Instrução_De_Processos()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoValorID = ESituacaoProcessoAIJulgamentoRelator.DILIGÊNCIA;
            relato.SituacaoPenalidadeValorID = null;
            relato.Justificativa = "Diligência";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            _tramitarProcessoAdministrativoService.Verify(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>()));
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_Em_Que_A_Situação_Do_Relato_Seja_Declarar_Se_Impedido_A_Situação_Do_Processo_Deve_Ser_Impedimento_Ou_Suspeição()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoValorID = ESituacaoProcessoAIJulgamentoRelator.DECLARAR___SE_IMPEDIDO;
            relato.SituacaoPenalidadeValorID = null;
            relato.Justificativa = "Declarar-se impedido";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Declarar_Se_Impedido_O_Campo_AnalistaRelatorDiligenciaImpedimentoPessoaID_Do_Processo_Deve_Corresponder_Ao_Relator_Do_Julgamento_Valido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoValorID = ESituacaoProcessoAIJulgamentoRelator.DECLARAR___SE_IMPEDIDO;
            relato.SituacaoPenalidadeValorID = null;
            relato.Justificativa = "Declarar-se impedido";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoAIJulgamentoValido.RelatorProcessoID, processoAutoInfracao.AnalistaRelatorDiligenciaImpedimentoPessoaID);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Diligência_O_Campo_AnalistaRelatorDiligenciaImpedimentoPessoaID_Do_Processo_Deve_Corresponder_Ao_Relator_Do_Julgamento_Valido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoValorID = ESituacaoProcessoAIJulgamentoRelator.DILIGÊNCIA;
            relato.SituacaoPenalidadeValorID = null;
            relato.Justificativa = "Diligência";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoAIJulgamentoValido.RelatorProcessoID, processoAutoInfracao.AnalistaRelatorDiligenciaImpedimentoPessoaID);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Declarar_Se_Impedido_O_Campo_TipoDiligenciaImpedimentoValorID_Do_Processo_Deve_Estar_Preenchido_E_Deve_Ser_Do_Tipo_Relato()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoValorID = ESituacaoProcessoAIJulgamentoRelator.DECLARAR___SE_IMPEDIDO;
            relato.SituacaoPenalidadeValorID = null;
            relato.Justificativa = "Declarar-se impedido";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDiligenciaImpedimentoProcessoAutoInfracao.Relato, processoAutoInfracao.TipoDiligenciaImpedimentoValorID);
        }

        [Test]
        public void Dado_Relatar_Enviando_Para_Julgamento_Realizado_Em_Que_A_Situação_Da_Instrução_Seja_Diligência_O_Campo_TipoDiligenciaImpedimentoValorID_Do_Processo_Deve_Estar_Preenchido_E_Deve_Ser_Do_Tipo_Relato()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            relato.SituacaoValorID = ESituacaoProcessoAIJulgamentoRelator.DILIGÊNCIA;
            relato.SituacaoPenalidadeValorID = null;
            relato.Justificativa = "Diligência";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoInserido(relato));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(relato));

            processoAutoInfracao = _service.RelatarEnviandoParaJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDiligenciaImpedimentoProcessoAutoInfracao.Relato, processoAutoInfracao.TipoDiligenciaImpedimentoValorID);
        }

        private ProcessoAIJulgamentoRelator RelatoValido()
        {
            return ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComSituacaoPenalidade(ESituacaoPenalidade.Manter_em_grau_mínimo)
                .ComFundamentacao("Fundamentação")
                .ComVoto("Sugestão")
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var atribuidoAoUsuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAtribuidoAoUsuario(atribuidoAoUsuario)
                .ComUsuarioRecebimentoAtual(atribuidoAoUsuario)
                .Criar();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Relator")
                .Criar();
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelator(relator)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Câmara")
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoRelator(processoAIJulgamentoRelator)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .ComUltimaAcao(EAcaoProcessoAutoInfracao.Distribuído)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();
        }
        private ProcessoAdmDocumento DocumentoInserido(ProcessoAIJulgamentoRelator relato)
        {
            return ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(10)
                .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                .ComTexto(!relato.SituacaoValorID.HasValue ? $"<p><b>Relatório Fundamentado:</b></p>{relato.Fundamentacao} <br> <p><b>Voto:</b></p>{relato.Voto}" : relato.Justificativa)
                .Criar();
        }
        private ProcessoAdmDocumento DocumentoFinalizado(ProcessoAIJulgamentoRelator relato)
        {
            return ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(10)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComTexto(!relato.SituacaoValorID.HasValue ? $"<p><b>Relatório Fundamentado:</b></p>{relato.Fundamentacao} <br> <p><b>Voto:</b></p>{relato.Voto}" : relato.Justificativa)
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