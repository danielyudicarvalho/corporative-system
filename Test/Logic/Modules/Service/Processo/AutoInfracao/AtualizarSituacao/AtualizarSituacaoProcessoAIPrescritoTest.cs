namespace Test.Logic.Modules.Service.Processo.AutoInfracao.AtualizarSituacao
{
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoProcessoAutoInfracaoTest
    {
        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Prescrito_E_A_Natureza_Do_Processo_Não_Seja_Físco_Ou_A_Última_Interação_Não_Tenha_Acontecido_Dentro_De_Três_Anos_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoPrescritoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.PRESCRITO)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.PRESCRITO.Descricao()));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Prescrito_O_Campo_AcaoValorID_Do_Último_Histórico_Do_ProcessoAdm_Deve_Ser_Atualizar_O_Andamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoPrescritoValido();
            processoAutoInfracao.ProcessoAdministrativo.ProtocoloID = null;
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.PRESCRITO)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.PRESCRITO.Descricao()));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.ProcessoAdministrativo.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.AcaoValorID, EAcaoProcessoAdministrativo.Atualizar_o_Andamento);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Prescrito_O_Campo_Descricao_Do_Último_Histórico_Do_ProcessoAdm_Deve_Ser_A_Situação_Do_Processo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.PRESCRITO)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.PRESCRITO.Descricao()));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.ProcessoAdministrativo.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.Descricao, processoAutoInfracao.SituacaoValorID.Descricao());
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoPrescritoValido()
        {
            var historico = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAcao(EAcaoProcessoAdministrativo.Novo)
                .ComDataAcao(Today.AddYears(-2))
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.NumeroProtocolo = "123456";
            processoAutoInfracao.ProcessoAdministrativo.ProtocoloID = 1;
            processoAutoInfracao.ProcessoAdministrativo.Historicos.Add(historico);

            return processoAutoInfracao;
        }
    }
}