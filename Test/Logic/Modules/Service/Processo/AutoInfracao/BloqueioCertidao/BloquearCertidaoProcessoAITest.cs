namespace Test.Logic.Modules.Service.Processo.AutoInfracao.BloqueioCertidao
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class BloquearDesbloquearCertidaoProcessoAITest
    {
        [Test]
        public void Dado_Um_Bloqueio_De_Emissão_De_Certidão_Em_Que_O_Processo_De_Auto_De_Infração_Não_Esteja_Com_A_Situação_Julgado_Ou_Apresentar_Recurso_Não_Deve_Permitir_Bloquear_Emissão_De_Certidão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido(false);
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Bloqueio_De_Emissão_De_Certidão_Realizado_O_Campo_BloquearEmissaoDeCertidao_Do_Processo_De_Auto_De_Infração_Deve_Ser_Verdadeiro()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido(false));

            var processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.BloquearEmissaoDeCertidao);
        }

        [Test]
        public void Dado_Um_Bloqueio_De_Emissão_De_Certidão_Realizado_O_Campo_UltimaAcaoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Bloquear_Emissão_de_Certidão()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido(false));

            var processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Bloquear_Emissão_de_Certidão, processoAutoInfracao.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Um_Bloqueio_De_Emissão_De_Certidão_Realizado_O_Campo_AcaoValorID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_Bloquear_Emissão_de_Certidão()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido(false));

            var processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Bloquear_Emissão_de_Certidão, processoAutoInfracao.Historicos.Last().AcaoValorID);
        }
    }
}