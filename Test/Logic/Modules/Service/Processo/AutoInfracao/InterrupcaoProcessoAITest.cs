namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Processo.Administrativo;
    using Test.Logic.Builders.Processo.AutoInfracao;

    [TestFixture]
    public class InterrupcaoProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Ao_Interromper_O_Processo_E_Nao_For_Possivel_Obter_O_Mesmo_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = _service.Interromper(1, _usuarioLogado);

            Assert.False(processo.EhValido,processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Interromper_O_Processo_E_O_Mesmo_Ja_Estiver_Com_A_Situacao_Interrompido_Retornar_Quebra_De_Regra()
        {
            var processoDB = ProcessoAIInterrupcao();
            processoDB.SituacaoValorID = ESituacaoProcessoAutoInfracao.INTERROMPIDO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoDB);

            var processo = _service.Interromper(1, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Interromper_O_Processo_E_O_Processo_ADM_Nao_Estiver_Interrompido_Retornar_Quebra_De_Regra()
        {
            var processoDB = ProcessoAIInterrupcao();
            processoDB.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoDB);

            var processo = _service.Interromper(1, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Interromper_O_Processo_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var processoDB = ProcessoAIInterrupcao();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoDB);

            var processo = _service.Interromper(1, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Interromper_O_Processo_A_Situacao_Do_Mesmo_De_Ser_Interrompido()
        {
            var processoDB = ProcessoAIInterrupcao();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoDB);

            var processo = _service.Interromper(1, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.INTERROMPIDO,processo.SituacaoValorID);
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.INTERROMPIDO, processo.Historicos.Last().SituacaoValorID);

        }

        [Test]
        public void Ao_Interromper_O_Processo_A_Situacao_Atual_Deve_Ser_Armazenada_No_Campo_Situacao_Anterior()
        {
            var processoDB = ProcessoAIInterrupcao();

            var situacao = processoDB.SituacaoValorID;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoDB);

            var processo = _service.Interromper(1, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(situacao, processo.SituacaoAnteriorValorID);
        }

        [Test]
        public void Ao_Interromper_O_Processo_Justifica_E_Motivo_Os_Mesmos_Devem_Ser_Copiados_E_Os_Campos_Originais_Devem_Estar_Limpos()
        {
            var processoDB = ProcessoAIInterrupcao();

            var motivoid = 888;
            var justificativa = "teste teste";

            processoDB.Justificativa = justificativa;
            processoDB.ProcessoMotivoID = motivoid;

            var situacao = processoDB.SituacaoValorID;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoDB);

            var processo = _service.Interromper(1, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(situacao, processo.SituacaoAnteriorValorID);
            Assert.AreEqual(motivoid, processo.ProcessoMotivoAnteriorID);
            Assert.AreEqual(justificativa, processo.JustificativaAnterior);
            Assert.AreEqual(null, processo.ProcessoMotivoID);
            Assert.AreEqual(null, processo.Justificativa);
        }


        [Test]
        public void Ao_Remover_O_Impedimento_Do_O_Processo_E_Nao_For_Possivel_Obter_O_Mesmo_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = _service.RemoverImpedimento(1, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Remover_O_Impedimento_Do_Processo_E_A_Situacao_Nao_For_Interrompido_Retornar_Quebra_De_Regra()
        {
            var processoDB = ProcessoAIInterrompido();
            processoDB.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoDB);

            var processo = _service.RemoverImpedimento(1, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Remover_O_Impedimento_O_Processo_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var processoDB = ProcessoAIInterrompido();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoDB);

            var processo = _service.RemoverImpedimento(1, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Remover_O_Impedimento_O_Processo_A_Situacao_Do_Mesmo_De_Ser_A_Situacao_Aneteriro()
        {
            var processoDB = ProcessoAIInterrompido();

            var situacaoAnterioro = processoDB.SituacaoAnteriorValorID;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoDB);

            var processo = _service.RemoverImpedimento(1, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(situacaoAnterioro, processo.SituacaoValorID);
            Assert.AreEqual(situacaoAnterioro, processo.Historicos.Last().SituacaoValorID);

        }

        [Test]
        public void Ao_Remover_O_Impedimento_Do_Processo_A_Situacao_Anterior_Deve_Ser_Nula()
        {
            var processoDB = ProcessoAIInterrompido();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoDB);

            var processo = _service.RemoverImpedimento(1, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, processo.SituacaoAnteriorValorID);
        }

        [Test]
        public void Ao_Remover_O_Impedimento_Do_Processo_A_Justificativa_E_O_Motivo_Devem_Corresponder_Ao_Anterrior_E_Os_Campos_Anterior_Devem_Ser_Nulos()
        {
            var processoDB = ProcessoAIInterrompido();
            var motivoid = 888;
            var justificativa = "teste teste";

            processoDB.JustificativaAnterior = justificativa;
            processoDB.ProcessoMotivoAnteriorID = motivoid;


            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoDB);

            var processo = _service.RemoverImpedimento(1, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, processo.SituacaoAnteriorValorID);

            Assert.AreEqual(motivoid, processo.ProcessoMotivoID);
            Assert.AreEqual(justificativa, processo.Justificativa);
            Assert.AreEqual(null, processo.ProcessoMotivoAnteriorID);
            Assert.AreEqual(null, processo.JustificativaAnterior);
        }


        private ProcessoAutoInfracao ProcessoAIInterrupcao()
        {
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComSituacao(ESituacaoProcessoAdministrativo.INTERROMPIDO)
                    .Criar())
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAIInterrompido()
        {
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.INTERROMPIDO)
                .ComSituacaoAnteriroValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComSituacao(ESituacaoProcessoAdministrativo.INTERROMPIDO)
                    .Criar())
                .Criar();
        }

    }
}
