namespace Test.Logic.Modules.Service.Processo.AutoInfracao.AtualizarSituacao
{
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class AtualizarSituacaoProcessoAutoInfracaoTest
    {
        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Apresentar_Recurso_E_A_Situação_Do_Processo_Não_Seja_Devolvido_Pela_Dívida_Artiva_Julgado_Ou_Recurso_Apresentado_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.GERADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Apresentar_Recurso_E_A_Situação_Do_Processo_Seja_Julgado_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Apresentar_Recurso_E_A_Situação_Do_Processo_Seja_Recurso_Apresentado_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Apresentar_Recurso_E_A_Situação_Do_Processo_Seja_Devolvido_Pela_Dívida_Ativa_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Apresentar_Recurso_E_A_Situação_Da_Penalidade_Seja_Cancelamento_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Cancelamento;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Apresentar_Recurso_E_A_Situação_Da_Penalidade_Seja_Arquivamento_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Apresentar_Recurso_E_A_Situação_Da_Penalidade_Seja_Nulidade_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Apresentar_Recurso_E_A_Situação_Da_Penalidade_Seja_Grau_Máximo_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Grau_máximo;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Apresentar_Recurso_E_A_Situação_Da_Penalidade_Seja_Grau_Mínimo_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Manter_em_grau_mínimo;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Apresentar_Recurso_O_Processo_Não_Deve_Possuir_Recursos_Ativos_Para_A_Próxima_Instância_Do_Último_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(processoAutoInfracao.ObterRecursoAtivosPorInstanciaJulgadora(processoAutoInfracao.Julgamentos.Last().ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora.TipoInstanciaJulgadoraValorID).Any());
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoTela()
        {
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoJulgadoValido()
        {
            var proximaInstanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Instância")
                .ComProcessoAIInstanciaJulgadoraID(10)
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(10)
                .ComProximaInstanciaJulgadora(proximaInstanciaJulgadora)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(1)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .Criar();
            var recurso = ProcessoAIRecursoBuilder
                .CriarUmNovoProcessoAIRecurso()
                .ComSituacaoValorID(ESituacaoProcessoAIRecurso.ATIVO)
                .ComInstanciaJulgadora(julgamento.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            processoAutoInfracao.Julgamentos.Clear();
            processoAutoInfracao.ProcessoAIJulgamentoValido = null;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = null;
            processoAutoInfracao.ConfissoesDeDivida.Clear();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            processoAutoInfracao.Recursos.Add(recurso);
            return processoAutoInfracao;
        }
    }
}