namespace Test.Logic.Modules.Service.Processo.AutoInfracao.AtualizarSituacao
{
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class AtualizarSituacaoProcessoAutoInfracaoTest
    {
        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Diligência_Respondida_E_A_Situação_Do_Processo_Não_Seja_Aguardando_Resposta_Diligência_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA;
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Diligência_Respondida_E_A_Situação_Do_Processo_Seja_Aguardando_Resposta_Diligência_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoJulgadoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA;
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }
    }
}