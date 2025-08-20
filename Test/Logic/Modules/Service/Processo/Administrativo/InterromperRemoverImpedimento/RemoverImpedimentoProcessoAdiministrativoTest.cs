namespace Test.Logic.Modules.Service.Processo.Administrativo.InterromperRemoverImpedimento
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public class RemoverImpedimentoProcessoAdiministrativoTest : BaseInterromperRemoverImpedimentoProcessoAdmTest
    {
        [Test]
        public void Dado_Um_ProcessoTela_Que_Informou_Um_Motivo_Que_Esteja_Ativo_Que_Não_Seja_Da_Ação_Remover_Impedimento_E_A_Situação_Do_Processo_Seja_Interrompido_Não_Deve_Permitir_Remover_Impedimento()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Interromper, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_A_Nova_Situação_Do_Processo_Deve_Ser_Ativo()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.SituacaoValorID, ESituacaoProcessoAdministrativo.ATIVO);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_O_Campo_ProcessoMotivoID_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_O_Campo_ProcessoMotivoID_Deve_Corresponder_Ao_Motivo_Informado()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);
            var processoTela = ObterProcessoTela();

            processoAdministrativo = Service.InterromperRemoverImpedimento(processoTela, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.ProcessoMotivoID.HasValue);
            Assert.AreEqual(processoAdministrativo.ProcessoMotivoID, processoTela.ProcessoMotivoID);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_O_Campo_DataAtualizacao_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_O_Campo_DataAtualizacao_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAdministrativo.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_O_Campo_UsuarioAtualizacaoID_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_O_Campo_UsuarioAtualizacaoID_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UsuarioAtualizacaoID, UsuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_A_Última_Ação_Do_Processo_Deve_Ser_Remover_Impedimento()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UltimaAcaoValorID, EAcaoProcessoAdministrativo.Remover_Impedimento);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_A_Ação_Do_Último_Histórico_Deve_Ser_A_Última_Ação_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().AcaoValorID, processoAdministrativo.UltimaAcaoValorID);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_A_Situação_Do_Último_Histórico_Deve_Ser_A_Situação_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().SituacaoValorID, processoAdministrativo.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_A_Descrição_Do_Último_Histórico_Deve_Estar_Preenchida()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(!string.IsNullOrWhiteSpace(processoAdministrativo.Historicos.Last().Descricao));
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_A_Descrição_Do_Último_Histórico_Deve_Corresponder_A_Justificativa_Informada_Pelo_Usuário()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);
            var processoTela = ObterProcessoTela();

            processoAdministrativo = Service.InterromperRemoverImpedimento(processoTela, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().Descricao, processoTela.Descricao);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_O_Motivo_Do_Último_Histórico_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.Historicos.Last().ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Remoção_De_Impedimento_Realizada_O_Motivo_Do_Último_Histórico_Deve_Corresponder_Ao_Motivo_Informado_Pelo_Usuário()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Remover_Impedimento, ESituacao.ATIVO);
            var processoTela = ObterProcessoTela();

            processoAdministrativo = Service.InterromperRemoverImpedimento(processoTela, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().ProcessoMotivoID, processoTela.ProcessoMotivoID);
        }
    }
}