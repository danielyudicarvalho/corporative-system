namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AlterarSituacaoRelatoTest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, ProcessoAIJulgamentoRelatorTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_A_Situação_Do_Processo_De_Auto_De_Infração_Não_Seja_Aguardando_Decisão_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            processoAutoInfracao = _service.AlterarSituacaoRelato(processoAutoInfracao.ProcessoAutoInfracaoID, ProcessoAIJulgamentoRelatorTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_A_Instância_Julgadora_Seja_O_Plenário_Do_CONFEA_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID = ETipoInstanciaJulgadora.Plenário_do_CONFEA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            processoAutoInfracao = _service.AlterarSituacaoRelato(processoAutoInfracao.ProcessoAutoInfracaoID, ProcessoAIJulgamentoRelatorTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_O_Processo_Adm_Do_Processo_De_Auto_De_Infração_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            processoAutoInfracao = _service.AlterarSituacaoRelato(processoAutoInfracao.ProcessoAutoInfracaoID, ProcessoAIJulgamentoRelatorTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_A_Nova_Situação_Do_Relato_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var julgamentoRelatorTela = ProcessoAIJulgamentoRelatorTela();
            julgamentoRelatorTela.SituacaoValorID = null;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, julgamentoRelatorTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_A_Nova_Situação_Do_Relato_Seja_A_Mesma_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var julgamentoRelatorTela = ProcessoAIJulgamentoRelatorTela();
            julgamentoRelatorTela.SituacaoValorID = processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoValorID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            processoAutoInfracao = _service.AlterarSituacaoRelato(processoAutoInfracao.ProcessoAutoInfracaoID, julgamentoRelatorTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_A_Justificativa_Da_Situação_Do_Relato_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var julgamentoRelatorTela = ProcessoAIJulgamentoRelatorTela();
            julgamentoRelatorTela.JustificativaAlterarSituacao = null;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, julgamentoRelatorTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_O_Motivo_Da_Situação_Do_Relato_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var julgamentoRelatorTela = ProcessoAIJulgamentoRelatorTela();
            julgamentoRelatorTela.ProcessoMotivoAlterarSituacaoID = null;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, julgamentoRelatorTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_O_Motivo_Da_Situação_Do_Relato_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var motivoSituacao = Motivo();
            motivoSituacao.SituacaoValorID = ESituacao.CANCELADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivoSituacao);

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, ProcessoAIJulgamentoRelatorTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Em_Que_O_Motivo_Da_Situação_Do_Relato_Não_Seja_De_Situações_Do_Julgamento_Deve_Retornar_Quebra_De_Regra()
        {
            var motivoSituacao = Motivo();
            motivoSituacao.SituacoesPenalidadeJulgamento.Clear();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivoSituacao);

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, ProcessoAIJulgamentoRelatorTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Realizada_A_Nova_Situação_Do_Relato_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var julgamentoRelatorTela = ProcessoAIJulgamentoRelatorTela();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, julgamentoRelatorTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(julgamentoRelatorTela.SituacaoValorID, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Realizada_A_Justificativa_Da_Situação_Do_Relato_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var julgamentoRelatorTela = ProcessoAIJulgamentoRelatorTela();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, julgamentoRelatorTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(julgamentoRelatorTela.JustificativaAlterarSituacao, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.JustificativaAlterarSituacao);
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Realizada_O_Motivo_Da_Situação_Do_Relato_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var julgamentoRelatorTela = ProcessoAIJulgamentoRelatorTela();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, julgamentoRelatorTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(julgamentoRelatorTela.ProcessoMotivoAlterarSituacaoID, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.ProcessoMotivoAlterarSituacaoID);
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Realizada_O_Usuário_Da_Situação_Do_Relato_Deve_Ser_O_Usuário_Logado()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, ProcessoAIJulgamentoRelatorTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.UsuarioAlterarSituacaoID);
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Realizada_A_Data_Da_Situação_Do_Relato_Deve_Ser_A_Data_Atual()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, ProcessoAIJulgamentoRelatorTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.DataAlterarSituacao.HasValue);
            Assert.AreEqual(Today, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.DataAlterarSituacao.Value.Date);
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Realizada_Em_Que_A_Nova_Situação_Do_Relato_Seja_Diligência_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Aguardando_Resposta_Diligência()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoValorID = ESituacaoProcessoAIJulgamentoRelator.DECLARAR___SE_IMPEDIDO;
            var julgamentoRelatorTela = ProcessoAIJulgamentoRelatorTela();
            julgamentoRelatorTela.SituacaoValorID = ESituacaoProcessoAIJulgamentoRelator.DILIGÊNCIA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);

            processoAutoInfracao = _service.AlterarSituacaoRelato(processoAutoInfracao.ProcessoAutoInfracaoID, julgamentoRelatorTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Realizada_Em_Que_A_Nova_Situação_Do_Relato_Seja_Declarar_Se_Impedido_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Impedimento_Ou_Suspeição()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, ProcessoAIJulgamentoRelatorTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Realizada_A_Última_Ação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Atualizar_Situação()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, ProcessoAIJulgamentoRelatorTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Atualizar_Situação, processoAutoInfracao.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Alterar_Situação_Do_Relato_Realizada_O_Processo_De_Auto_De_Infração_Deve_Possuir_Histórico_De_Ação_Atualizar_Situação()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAutoInfracaoValido());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Motivo());

            var processoAutoInfracao = _service.AlterarSituacaoRelato(1, ProcessoAIJulgamentoRelatorTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.Historicos.Any(h => h.AcaoValorID == EAcaoProcessoAutoInfracao.Atualizar_Situação && h.SituacaoValorID == processoAutoInfracao.SituacaoValorID));
        }

        private ProcessoAIJulgamentoRelator ProcessoAIJulgamentoRelatorTela()
        {
            return ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .MotivoAlterarSituacao(Motivo())
                .ComJustificativaAlterarSituacao("Justificativa")
                .ComSituacao(ESituacaoProcessoAIJulgamentoRelator.DECLARAR___SE_IMPEDIDO)
                .Criar();
        }
        private ProcessoMotivo Motivo()
        {
            return ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComDescricao("Motivo")
                .ComSituacao(ESituacao.ATIVO)
                .AdicionarSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO)
                .AdicionarSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA)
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
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComSituacao(ESituacaoProcessoAIJulgamentoRelator.DILIGÊNCIA)
                .Criar();
            var processoPrimeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoRelator(processoAIJulgamentoRelator)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAIInstanciaJulgadora(processoPrimeiraInstancia)
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();
        }
    }
}