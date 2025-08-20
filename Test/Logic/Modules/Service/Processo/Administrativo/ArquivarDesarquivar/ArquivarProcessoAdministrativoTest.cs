namespace Test.Logic.Modules.Service.Processo.Administrativo.ArquivarDesarquivar
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ArquivarProcessoAdministrativoTest : BaseArquivarDesarquivarProcessoAdministrativoTest
    {
        [Test]
        public void Dado_Um_ProcessoTela_Que_Não_Informou_A_Justificativa_E_O_ProcessoAdminstrativo_Esteja_Ativo_Não_Deve_Permitir_Arquivar()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);
            var processoTela = ObterProcessoTela();
            processoTela.Descricao = string.Empty;

            processoAdministrativo = Service.Arquivar(processoTela, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoTela_Que_Não_Informou_O_Motivo_E_O_ProcessoAdminstrativo_Esteja_Ativo_Não_Deve_Permitir_Arquivar()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ProcessoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            var processoTela = ObterProcessoTela();
            processoTela.ProcessoMotivoID = null;

            processoAdministrativo = Service.Arquivar(processoTela, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoTela_Que_Informou_Um_Motivo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Arquivar()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.CANCELADO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoTela_Que_Informou_Um_Motivo_Que_Esteja_Ativo_Que_Não_Seja_Da_Ação_Arquivar_E_A_Situação_Do_Processo_Seja_Ativo_Não_Deve_Permitir_Arquivar()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Desarquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_A_Nova_Situação_Do_Processo_Deve_Ser_Arquivado()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.SituacaoValorID, ESituacaoProcessoAdministrativo.ARQUIVADO);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_ProcessoMotivoID_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_ProcessoMotivoID_Deve_Corresponder_Ao_Motivo_Informado()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);
            var processoTela = ObterProcessoTela();

            processoAdministrativo = Service.Arquivar(processoTela, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.ProcessoMotivoID.HasValue);
            Assert.AreEqual(processoAdministrativo.ProcessoMotivoID, processoTela.ProcessoMotivoID);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_DataAtualizacao_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_DataAtualizacao_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAdministrativo.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_UsuarioAtualizacaoID_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_UsuarioAtualizacaoID_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UsuarioAtualizacaoID, UsuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_A_Última_Ação_Do_Processo_Deve_Ser_Arquivado()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UltimaAcaoValorID, EAcaoProcessoAdministrativo.Arquivar);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_A_Ação_Do_Último_Histórico_Deve_Ser_A_Última_Ação_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().AcaoValorID, processoAdministrativo.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_A_Situação_Do_Último_Histórico_Deve_Ser_A_Situação_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().SituacaoValorID, processoAdministrativo.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_A_Descrição_Do_Último_Histórico_Deve_Estar_Preenchida()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(!string.IsNullOrWhiteSpace(processoAdministrativo.Historicos.Last().Descricao));
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_A_Descrição_Do_Último_Histórico_Deve_Corresponder_A_Justificativa_Informada_Pelo_Usuário()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);
            var processoTela = ObterProcessoTela();

            processoAdministrativo = Service.Arquivar(processoTela, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().Descricao, processoTela.Descricao);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Motivo_Do_Último_Histórico_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);

            processoAdministrativo = Service.Arquivar(ObterProcessoTela(), UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.Historicos.Last().ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Motivo_Do_Último_Histórico_Deve_Corresponder_Ao_Motivo_Informado_Pelo_Usuário()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Arquivar, ESituacao.ATIVO);
            var processoTela = ObterProcessoTela();

            processoAdministrativo = Service.Arquivar(processoTela, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().ProcessoMotivoID, processoTela.ProcessoMotivoID);
        }
    }
}