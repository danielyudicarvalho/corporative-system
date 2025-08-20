namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AlterarSituacaoPenalidadeJulgamentoTest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(ProcessoAIJulgamentoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Em_Que_A_Situação_Do_Processo_De_Auto_De_Infração_Não_Seja_Julgado_Ou_Apresentar_Recurso_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(ProcessoAIJulgamentoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Em_Que_O_Processo_Adm_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(ProcessoAIJulgamentoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Em_Que_A_Nova_Situação_Da_Penalidade_Do_Julgamento_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var julgamentoTela = ProcessoAIJulgamentoTela();
            julgamentoTela.SituacaoPenalidadeValorID = null;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());

            var processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Em_Que_A_Nova_Situação_Da_Penalidade_Do_Julgamento_Seja_Nulidade_E_O_Motivo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var julgamentoTela = ProcessoAIJulgamentoTela();
            julgamentoTela.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Em_Que_A_Nova_Situação_Da_Penalidade_Do_Julgamento_Seja_Arquivamento_E_O_Motivo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var julgamentoTela = ProcessoAIJulgamentoTela();
            julgamentoTela.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_O_Motivo_Da_Nova_Situação_Da_Penalidade_Do_Julgamento_Não_Seja_De_Situações_Do_Julgamento_Deve_Retornar_Quebra_De_Regra()
        {
            var julgamentoTela = ProcessoAIJulgamentoTela();
            var motivoSituacao = MotivoNulidade();
            motivoSituacao.SituacoesPenalidadeJulgamento.Clear();
            julgamentoTela.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            julgamentoTela.ProcessoMotivoID = motivoSituacao.ProcessoMotivoID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivoSituacao);

            var processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_O_Motivo_Da_Nova_Situação_Da_Penalidade_Do_Julgamento_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var julgamentoTela = ProcessoAIJulgamentoTela();
            var motivoSituacao = MotivoNulidade();
            motivoSituacao.SituacaoValorID = ESituacao.CANCELADO;
            julgamentoTela.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            julgamentoTela.ProcessoMotivoID = motivoSituacao.ProcessoMotivoID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivoSituacao);

            var processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Em_Que_A_Nova_Situação_Da_Penalidade_Do_Julgamento_Seja_A_Mesma_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var julgamentoTela = ProcessoAIJulgamentoTela();
            julgamentoTela.SituacaoPenalidadeValorID = processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Em_Que_A_Nova_Situação_Da_Penalidade_Do_Julgamento_Seja_Nulidade_E_A_Situação_Anterior_Seja_A_Mesma_Com_O_Mesmo_Motivo_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var julgamentoTela = ProcessoAIJulgamentoTela();
            processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivo = MotivoNulidade();
            processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivoID = processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivo.ProcessoMotivoID;
            julgamentoTela.SituacaoPenalidadeValorID = processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID;
            julgamentoTela.ProcessoMotivoID = processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivoID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivo);

            processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Em_Que_A_Nova_Situação_Da_Penalidade_Do_Julgamento_Seja_Arquivamento_E_A_Situação_Anterior_Seja_A_Mesma_Com_O_Mesmo_Motivo_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var julgamentoTela = ProcessoAIJulgamentoTela();
            processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivo = MotivoArquivamento();
            processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivoID = processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivo.ProcessoMotivoID;
            julgamentoTela.SituacaoPenalidadeValorID = processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID;
            julgamentoTela.ProcessoMotivoID = processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivoID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivo);

            processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Realizado_O_Julgamento_Valido_Deve_Possuir_Histórico_De_Penalidade_Valido()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());

            var processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(ProcessoAIJulgamentoTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAIJulgamentoValido.HistoricoPenalidades.Any(h => h.SituacaoPenalidadeValorID == processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID && h.ProcessoMotivoID == processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivoID));
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Realizado_A_Nova_Situação_Da_Penalidade_Do_Julgamento_Valido_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var julgamentoTela = ProcessoAIJulgamentoTela();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());

            var processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(julgamentoTela.SituacaoPenalidadeValorID, processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID);
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Realizado_Em_Que_A_Nova_Situação_Da_Penalidade_Seja_Nulidade_O_Motivo_Do_Julgamento_Valido_Deve_Ser_O_Informado_Pelo_Usuário()
        {
            var motivo = MotivoNulidade();
            var julgamentoTela = ProcessoAIJulgamentoTela();
            julgamentoTela.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            julgamentoTela.ProcessoMotivoID = motivo.ProcessoMotivoID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(julgamentoTela.ProcessoMotivoID, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivoID);
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Realizado_Em_Que_A_Nova_Situação_Da_Penalidade_Seja_Arquivamento_O_Motivo_Do_Julgamento_Valido_Deve_Ser_O_Informado_Pelo_Usuário()
        {
            var motivo = MotivoArquivamento();
            var julgamentoTela = ProcessoAIJulgamentoTela();
            julgamentoTela.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            julgamentoTela.ProcessoMotivoID = motivo.ProcessoMotivoID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(julgamentoTela.ProcessoMotivoID, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivoID);
        }

        [Test]
        public void Dado_Alterar_Situação_Da_Penalidade_Do_Julgamento_Realizado_A_Data_E_O_Usuário_De_Atualização_Do_Julgamento_Devem_Ser_Validas()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());

            var processoAutoInfracao = _service.AlterarSituacaoPenalidadeJulgamento(ProcessoAIJulgamentoTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAIJulgamentoValido.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, processoAutoInfracao.ProcessoAIJulgamentoValido.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAutoInfracao.ProcessoAIJulgamentoValido.UsuarioAtualizacaoID);
        }

        private ProcessoAIJulgamento ProcessoAIJulgamentoTela()
        {
            return ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAutoInfracaoID(10)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Manter_em_grau_mínimo)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(159)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO)
                .ComProcessoAIJulgamentoValido(julgamento)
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